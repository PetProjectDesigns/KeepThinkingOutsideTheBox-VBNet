Imports System
Imports System.Collections.Generic
Imports System.Drawing
Imports System.IO
Imports Microsoft.VisualBasic.FileIO
Imports System.Windows.Forms

' One saved thing: a title, a tag, and a body that may
' run to many lines.
Public Class Snippet

    Public Property Title As String
    Public Property Tag As String
    Public Property Body As String

    Public Sub New(title As String, tag As String, body As String)
        Me.Title = title
        Me.Tag = tag
        Me.Body = body
    End Sub

    Public Overrides Function ToString() As String
        Return "[" & Tag & "] " & Title
    End Function

    ' True when the search text appears anywhere in this
    ' snippet, ignoring capitals.
    Public Function Matches(search As String) As Boolean
        If search.Length = 0 Then
            Return True
        End If

        Dim needle As String = search.ToLower()

        Return Title.ToLower().Contains(needle) OrElse
               Tag.ToLower().Contains(needle) OrElse
               Body.ToLower().Contains(needle)
    End Function

End Class


Public Class VaultForm
    Inherits Form

    Private searchBox As TextBox
    Private searchLabel As Label
    Private titleList As ListBox
    Private titleBox As TextBox
    Private tagBox As ComboBox
    Private bodyBox As TextBox
    Private saveButton As Button
    Private newButton As Button
    Private deleteButton As Button
    Private exportButton As Button
    Private statusLabel As Label

    Private snippets As New List(Of Snippet)()

    ' The list currently on screen, which is a filtered view of
    ' snippets - not the same thing. NOT named "shown": VB is
    ' case-insensitive, so that clashes with Form's Shown event.
    Private filtered As New List(Of Snippet)()

    Private vaultPath As String = Path.Combine(
        Application.UserAppDataPath, "idea-vault.txt")

    ' A line that can never appear inside a body, used to tell
    ' one record from the next in the file.
    Private Const RecordMark As String = "==== SNIPPET ===="

    Public Sub New()
        Text = "Snippet And Idea Vault"
        ClientSize = New Size(720, 500)
        BackColor = Color.FromArgb(250, 250, 252)
        MinimumSize = New Size(620, 420)

        searchLabel = New Label()
        searchLabel.Text = "Search"
        searchLabel.Location = New Point(20, 18)
        searchLabel.AutoSize = True

        searchBox = New TextBox()
        searchBox.Font = New Font("Segoe UI", 10)
        searchBox.Location = New Point(76, 15)
        searchBox.Size = New Size(220, 26)
        AddHandler searchBox.TextChanged, AddressOf SearchBox_TextChanged

        titleList = New ListBox()
        titleList.Font = New Font("Segoe UI", 10)
        titleList.Location = New Point(20, 50)
        titleList.Size = New Size(276, 360)
        titleList.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or
                           AnchorStyles.Left
        AddHandler titleList.SelectedIndexChanged, AddressOf TitleList_Changed

        Dim titleLabel As New Label()
        titleLabel.Text = "Title"
        titleLabel.Location = New Point(312, 18)
        titleLabel.AutoSize = True

        titleBox = New TextBox()
        titleBox.Font = New Font("Segoe UI", 10)
        titleBox.Location = New Point(312, 38)
        titleBox.Size = New Size(280, 26)
        titleBox.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or
                          AnchorStyles.Right

        Dim tagLabel As New Label()
        tagLabel.Text = "Tag"
        tagLabel.Location = New Point(604, 18)
        tagLabel.AutoSize = True
        tagLabel.Anchor = AnchorStyles.Top Or AnchorStyles.Right

        tagBox = New ComboBox()
        tagBox.DropDownStyle = ComboBoxStyle.DropDownList
        tagBox.Location = New Point(604, 38)
        tagBox.Size = New Size(96, 26)
        tagBox.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        tagBox.Items.Add("Code")
        tagBox.Items.Add("Idea")
        tagBox.Items.Add("Link")
        tagBox.Items.Add("Quote")
        tagBox.SelectedIndex = 0

        bodyBox = New TextBox()
        bodyBox.Multiline = True
        bodyBox.ScrollBars = ScrollBars.Vertical
        bodyBox.Font = New Font("Consolas", 10)
        bodyBox.Location = New Point(312, 76)
        bodyBox.Size = New Size(388, 334)
        bodyBox.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or
                         AnchorStyles.Left Or AnchorStyles.Right

        newButton = New Button()
        newButton.Text = "New"
        newButton.Location = New Point(20, 424)
        newButton.Size = New Size(130, 32)
        newButton.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        AddHandler newButton.Click, AddressOf NewButton_Click

        saveButton = New Button()
        saveButton.Text = "Save Snippet"
        saveButton.Font = New Font("Segoe UI", 9, FontStyle.Bold)
        saveButton.Location = New Point(160, 424)
        saveButton.Size = New Size(136, 32)
        saveButton.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        AddHandler saveButton.Click, AddressOf SaveButton_Click

        deleteButton = New Button()
        deleteButton.Text = "Delete"
        deleteButton.Location = New Point(312, 424)
        deleteButton.Size = New Size(130, 32)
        deleteButton.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        AddHandler deleteButton.Click, AddressOf DeleteButton_Click

        exportButton = New Button()
        exportButton.Text = "Export All..."
        exportButton.Location = New Point(570, 424)
        exportButton.Size = New Size(130, 32)
        exportButton.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        AddHandler exportButton.Click, AddressOf ExportButton_Click

        statusLabel = New Label()
        statusLabel.ForeColor = Color.FromArgb(120, 120, 120)
        statusLabel.Location = New Point(20, 466)
        statusLabel.Size = New Size(680, 24)
        statusLabel.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left Or
                             AnchorStyles.Right

        Controls.Add(searchLabel)
        Controls.Add(searchBox)
        Controls.Add(titleList)
        Controls.Add(titleLabel)
        Controls.Add(titleBox)
        Controls.Add(tagLabel)
        Controls.Add(tagBox)
        Controls.Add(bodyBox)
        Controls.Add(newButton)
        Controls.Add(saveButton)
        Controls.Add(deleteButton)
        Controls.Add(exportButton)
        Controls.Add(statusLabel)

        AddHandler FormClosing, AddressOf Form_Closing

        Load_Vault()
    End Sub

    ' ---- the filtered view ----

    Private Sub SearchBox_TextChanged(sender As Object, e As EventArgs)
        RefreshList()
    End Sub

    Private Sub RefreshList()
        Dim search As String = searchBox.Text.Trim()

        filtered.Clear()
        titleList.Items.Clear()

        For Each item As Snippet In snippets
            If item.Matches(search) Then
                filtered.Add(item)
                titleList.Items.Add(item)
            End If
        Next

        UpdateStatus()
    End Sub

    Private Sub TitleList_Changed(sender As Object, e As EventArgs)
        If titleList.SelectedIndex < 0 Then
            Return
        End If

        Dim chosen As Snippet = filtered(titleList.SelectedIndex)
        titleBox.Text = chosen.Title
        bodyBox.Text = chosen.Body

        If tagBox.Items.Contains(chosen.Tag) Then
            tagBox.SelectedItem = chosen.Tag
        End If
    End Sub

    Private Sub NewButton_Click(sender As Object, e As EventArgs)
        titleList.SelectedIndex = -1
        titleBox.Clear()
        bodyBox.Clear()
        titleBox.Focus()
        statusLabel.Text = "New snippet. Type a title and press Save."
    End Sub

    ' Saving either updates the selected snippet or adds a new one
    Private Sub SaveButton_Click(sender As Object, e As EventArgs)
        Dim title As String = titleBox.Text.Trim()

        If title.Length = 0 Then
            statusLabel.Text = "Give it a title first."
            Return
        End If

        If titleList.SelectedIndex >= 0 Then
            Dim chosen As Snippet = filtered(titleList.SelectedIndex)
            chosen.Title = title
            chosen.Tag = CStr(tagBox.SelectedItem)
            chosen.Body = bodyBox.Text
            statusLabel.Text = "Updated."
        Else
            snippets.Add(New Snippet(title, CStr(tagBox.SelectedItem),
                                     bodyBox.Text))
            statusLabel.Text = "Added."
        End If

        Save_Vault()
        RefreshList()
    End Sub

    Private Sub DeleteButton_Click(sender As Object, e As EventArgs)
        If titleList.SelectedIndex < 0 Then
            statusLabel.Text = "Pick a snippet first."
            Return
        End If

        Dim chosen As Snippet = filtered(titleList.SelectedIndex)
        snippets.Remove(chosen)
        titleBox.Clear()
        bodyBox.Clear()
        Save_Vault()
        RefreshList()
        statusLabel.Text = "Deleted."
    End Sub

    ' ---- the file ----

    ' FileSystem is Visual Basic's own shortcut for the common
    ' file jobs: one call, whole file, no streams. It is the same
    ' class My.Computer.FileSystem wraps - see Step 5.
    Private Sub Save_Vault()
        Try
            FileSystem.WriteAllText(vaultPath, ToFileText(), False)
        Catch ex As IOException
            statusLabel.Text = "Could not save: " & ex.Message
        End Try
    End Sub

    Private Function ToFileText() As String
        Dim out As New Text.StringBuilder()

        For Each item As Snippet In snippets
            out.AppendLine(RecordMark)
            out.AppendLine(item.Title)
            out.AppendLine(item.Tag)
            out.AppendLine(item.Body)
        Next

        Return out.ToString()
    End Function

    Private Sub Load_Vault()
        If Not FileSystem.FileExists(vaultPath) Then
            SeedExamples()
            RefreshList()
            statusLabel.Text = "New vault. It will be saved to " & vaultPath
            Return
        End If

        Try
            FromFileText(FileSystem.ReadAllText(vaultPath))
        Catch ex As IOException
            statusLabel.Text = "Could not read the vault: " & ex.Message
        End Try

        RefreshList()
    End Sub

    ' Rebuild the list from the file. A body can be many lines,
    ' so everything after the tag belongs to the body until the
    ' next record mark.
    Private Sub FromFileText(text As String)
        snippets.Clear()

        Dim lines() As String = text.Replace(ControlChars.CrLf,
                                             ControlChars.Lf).Split(ControlChars.Lf)
        Dim i As Integer = 0

        While i < lines.Length
            If lines(i) = RecordMark AndAlso i + 2 < lines.Length Then
                Dim title As String = lines(i + 1)
                Dim tag As String = lines(i + 2)
                Dim body As New Text.StringBuilder()
                Dim j As Integer = i + 3

                While j < lines.Length AndAlso lines(j) <> RecordMark
                    If body.Length > 0 Then
                        body.AppendLine()
                    End If
                    body.Append(lines(j))
                    j = j + 1
                End While

                snippets.Add(New Snippet(title, tag,
                                         body.ToString().TrimEnd()))
                i = j
            Else
                i = i + 1
            End If
        End While
    End Sub

    Private Sub ExportButton_Click(sender As Object, e As EventArgs)
        Dim dialog As New SaveFileDialog()
        dialog.Filter = "Text file (*.txt)|*.txt|All files (*.*)|*.*"
        dialog.FileName = "my-vault.txt"

        If dialog.ShowDialog() <> DialogResult.OK Then
            Return
        End If

        Try
            FileSystem.WriteAllText(dialog.FileName,
                                                ToFileText(), False)
            statusLabel.Text = "Exported to " & dialog.FileName
        Catch ex As IOException
            statusLabel.Text = "Export failed: " & ex.Message
        End Try
    End Sub

    Private Sub Form_Closing(sender As Object, e As FormClosingEventArgs)
        Save_Vault()
    End Sub

    Private Sub SeedExamples()
        snippets.Add(New Snippet("Guard clause shape", "Code",
            "If thing.Length = 0 Then" & ControlChars.CrLf &
            "    Return" & ControlChars.CrLf &
            "End If"))
        snippets.Add(New Snippet("Why I keep this vault", "Idea",
            "Because the thought arrives once and leaves fast."))
    End Sub

    Private Sub UpdateStatus()
        If snippets.Count = 0 Then
            statusLabel.Text = "Vault is empty. Press New."
            Return
        End If

        If filtered.Count = snippets.Count Then
            statusLabel.Text = snippets.Count.ToString() & " snippets."
        Else
            statusLabel.Text = "Showing " & filtered.Count.ToString() & " of " &
                               snippets.Count.ToString() & " snippets."
        End If
    End Sub

End Class

Friend Module Program

    <STAThread()>
    Friend Sub Main()
        Application.EnableVisualStyles()
        Application.Run(New VaultForm())
    End Sub

End Module
