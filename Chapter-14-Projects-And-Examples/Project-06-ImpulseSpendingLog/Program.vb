Imports System
Imports System.Collections.Generic
Imports System.Drawing
Imports System.IO
Imports System.Windows.Forms

' One thing you were tempted by. Bought is False until you
' actually go through with it.
Public Class Purchase

    Public Property Item As String
    Public Property Cost As Decimal
    Public Property Category As String
    Public Property Bought As Boolean

    Public Sub New(item As String, cost As Decimal, category As String,
                   bought As Boolean)
        Me.Item = item
        Me.Cost = cost
        Me.Category = category
        Me.Bought = bought
    End Sub

    Public Overrides Function ToString() As String
        Dim mark As String = "[ ]"
        If Bought Then
            mark = "[X]"
        End If

        Return mark & " " & Cost.ToString("0.00").PadLeft(8) & "  " &
               Category.PadRight(10) & Item
    End Function

    ' One line of CSV. Commas inside the text would break the
    ' file, so they become semicolons on the way out.
    Public Function ToCsvLine() As String
        Return Safe(Item) & "," & Cost.ToString("0.00") & "," &
               Safe(Category) & "," & Bought.ToString()
    End Function

    Private Function Safe(text As String) As String
        Return text.Replace(",", ";")
    End Function

End Class


Public Class SpendingForm
    Inherits Form

    Private headingLabel As Label
    Private logList As ListBox
    Private itemBox As TextBox
    Private costBox As TextBox
    Private categoryBox As ComboBox
    Private addButton As Button
    Private boughtButton As Button
    Private removeButton As Button
    Private saveButton As Button
    Private summaryLabel As Label
    Private statusLabel As Label

    Private purchases As New List(Of Purchase)()

    ' Where the file lives. A field, so the whole program
    ' agrees on one place.
    Private savePath As String = Path.Combine(
        Application.UserAppDataPath, "impulse-log.csv")

    Public Sub New()
        Text = "Impulse Spending Log"
        ClientSize = New Size(600, 480)
        BackColor = Color.FromArgb(252, 250, 250)
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False

        headingLabel = New Label()
        headingLabel.Text = "Write it down first. Buy it later, if you still want it."
        headingLabel.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        headingLabel.ForeColor = Color.FromArgb(90, 70, 70)
        headingLabel.Location = New Point(20, 14)
        headingLabel.Size = New Size(560, 22)

        logList = New ListBox()
        logList.Font = New Font("Consolas", 10)
        logList.Location = New Point(20, 44)
        logList.Size = New Size(560, 210)

        Dim itemLabel As New Label()
        itemLabel.Text = "Tempted by"
        itemLabel.Location = New Point(20, 266)
        itemLabel.AutoSize = True

        itemBox = New TextBox()
        itemBox.Location = New Point(20, 286)
        itemBox.Size = New Size(250, 26)

        Dim costLabel As New Label()
        costLabel.Text = "Cost"
        costLabel.Location = New Point(282, 266)
        costLabel.AutoSize = True

        costBox = New TextBox()
        costBox.Location = New Point(282, 286)
        costBox.Size = New Size(90, 26)

        Dim catLabel As New Label()
        catLabel.Text = "Category"
        catLabel.Location = New Point(384, 266)
        catLabel.AutoSize = True

        categoryBox = New ComboBox()
        categoryBox.DropDownStyle = ComboBoxStyle.DropDownList
        categoryBox.Location = New Point(384, 286)
        categoryBox.Size = New Size(110, 26)
        categoryBox.Items.Add("Gadget")
        categoryBox.Items.Add("Clothes")
        categoryBox.Items.Add("Food")
        categoryBox.Items.Add("Hobby")
        categoryBox.Items.Add("Other")
        categoryBox.SelectedIndex = 0

        addButton = New Button()
        addButton.Text = "Log It"
        addButton.Location = New Point(504, 284)
        addButton.Size = New Size(76, 30)
        AddHandler addButton.Click, AddressOf AddButton_Click

        boughtButton = New Button()
        boughtButton.Text = "I Bought It"
        boughtButton.Location = New Point(20, 328)
        boughtButton.Size = New Size(180, 34)
        AddHandler boughtButton.Click, AddressOf BoughtButton_Click

        removeButton = New Button()
        removeButton.Text = "Remove"
        removeButton.Location = New Point(210, 328)
        removeButton.Size = New Size(180, 34)
        AddHandler removeButton.Click, AddressOf RemoveButton_Click

        saveButton = New Button()
        saveButton.Text = "Save Now"
        saveButton.Location = New Point(400, 328)
        saveButton.Size = New Size(180, 34)
        AddHandler saveButton.Click, AddressOf SaveButton_Click

        summaryLabel = New Label()
        summaryLabel.Font = New Font("Segoe UI", 11, FontStyle.Bold)
        summaryLabel.ForeColor = Color.FromArgb(40, 60, 110)
        summaryLabel.Location = New Point(20, 376)
        summaryLabel.Size = New Size(560, 48)

        statusLabel = New Label()
        statusLabel.ForeColor = Color.FromArgb(130, 130, 130)
        statusLabel.Location = New Point(20, 430)
        statusLabel.Size = New Size(560, 40)

        Controls.Add(headingLabel)
        Controls.Add(logList)
        Controls.Add(itemLabel)
        Controls.Add(itemBox)
        Controls.Add(costLabel)
        Controls.Add(costBox)
        Controls.Add(catLabel)
        Controls.Add(categoryBox)
        Controls.Add(addButton)
        Controls.Add(boughtButton)
        Controls.Add(removeButton)
        Controls.Add(saveButton)
        Controls.Add(summaryLabel)
        Controls.Add(statusLabel)

        AddHandler FormClosing, AddressOf Form_Closing

        Load_From_Disk()
    End Sub

    Private Sub AddButton_Click(sender As Object, e As EventArgs)
        Dim item As String = itemBox.Text.Trim()

        If item.Length = 0 Then
            statusLabel.Text = "What were you tempted by?"
            Return
        End If

        ' TryParse asks "is this a number?" without ever throwing
        Dim cost As Decimal

        If Not Decimal.TryParse(costBox.Text.Trim(), cost) Then
            statusLabel.Text = "That cost is not a number. Try 12.99"
            costBox.Focus()
            Return
        End If

        If cost < 0 Then
            statusLabel.Text = "A cost cannot be negative."
            Return
        End If

        purchases.Add(New Purchase(item, cost,
                                   CStr(categoryBox.SelectedItem), False))
        itemBox.Clear()
        costBox.Clear()
        itemBox.Focus()
        statusLabel.Text = "Logged. Now leave it for a day."
        RefreshList()
    End Sub

    Private Sub BoughtButton_Click(sender As Object, e As EventArgs)
        If logList.SelectedIndex < 0 Then
            statusLabel.Text = "Pick a line first."
            Return
        End If

        Dim chosen As Purchase = purchases(logList.SelectedIndex)
        chosen.Bought = Not chosen.Bought
        RefreshList()
    End Sub

    Private Sub RemoveButton_Click(sender As Object, e As EventArgs)
        If logList.SelectedIndex < 0 Then
            statusLabel.Text = "Pick a line first."
            Return
        End If

        purchases.RemoveAt(logList.SelectedIndex)
        RefreshList()
    End Sub

    Private Sub SaveButton_Click(sender As Object, e As EventArgs)
        Save_To_Disk()
    End Sub

    Private Sub Form_Closing(sender As Object, e As FormClosingEventArgs)
        Save_To_Disk()
    End Sub

    ' Writing: Try to catch the failure, Finally to guarantee
    ' the file handle is released either way.
    Private Sub Save_To_Disk()
        Dim writer As StreamWriter = Nothing

        Try
            writer = New StreamWriter(savePath, False)

            For Each item As Purchase In purchases
                writer.WriteLine(item.ToCsvLine())
            Next

            statusLabel.Text = "Saved " & purchases.Count.ToString() &
                               " lines to " & savePath
        Catch ex As UnauthorizedAccessException
            statusLabel.Text = "Windows would not let me write there: " & savePath
        Catch ex As IOException
            statusLabel.Text = "Could not write the file: " & ex.Message
        Finally
            If writer IsNot Nothing Then
                writer.Close()
            End If
        End Try
    End Sub

    Private Sub Load_From_Disk()
        If Not File.Exists(savePath) Then
            statusLabel.Text = "No log yet. It will be saved to " & savePath
            RefreshList()
            Return
        End If

        Dim reader As StreamReader = Nothing
        Dim loaded As Integer = 0
        Dim skipped As Integer = 0

        Try
            reader = New StreamReader(savePath)

            While reader.Peek() >= 0
                Dim line As String = reader.ReadLine()

                If ParseLine(line) Then
                    loaded = loaded + 1
                Else
                    skipped = skipped + 1
                End If
            End While

            statusLabel.Text = "Loaded " & loaded.ToString() & " lines." &
                               BadLineNote(skipped)
        Catch ex As IOException
            statusLabel.Text = "Could not read the file: " & ex.Message
        Finally
            If reader IsNot Nothing Then
                reader.Close()
            End If
        End Try

        RefreshList()
    End Sub

    ' Returns False for a line that does not make sense, rather
    ' than throwing. One bad line must not lose the whole file.
    Private Function ParseLine(line As String) As Boolean
        If line Is Nothing OrElse line.Trim().Length = 0 Then
            Return False
        End If

        Dim parts() As String = line.Split(","c)

        If parts.Length <> 4 Then
            Return False
        End If

        Dim cost As Decimal

        If Not Decimal.TryParse(parts(1), cost) Then
            Return False
        End If

        Dim bought As Boolean

        If Not Boolean.TryParse(parts(3), bought) Then
            Return False
        End If

        purchases.Add(New Purchase(parts(0), cost, parts(2), bought))
        Return True
    End Function

    Private Function BadLineNote(skipped As Integer) As String
        If skipped = 0 Then
            Return ""
        End If
        Return "  (" & skipped.ToString() & " unreadable line(s) ignored)"
    End Function

    ' Rebuilding the list resets the selection, so remember it
    ' and put it back - otherwise a second click on the same row
    ' silently does nothing.
    Private Sub RefreshList()
        Dim keep As Integer = logList.SelectedIndex

        logList.Items.Clear()

        For Each item As Purchase In purchases
            logList.Items.Add(item)
        Next

        If keep >= 0 AndAlso keep < logList.Items.Count Then
            logList.SelectedIndex = keep
        End If

        UpdateSummary()
    End Sub

    Private Sub UpdateSummary()
        Dim tempted As Decimal = 0
        Dim spent As Decimal = 0

        For Each item As Purchase In purchases
            tempted = tempted + item.Cost
            If item.Bought Then
                spent = spent + item.Cost
            End If
        Next

        Dim saved As Decimal = tempted - spent

        summaryLabel.Text =
            "Tempted by " & tempted.ToString("0.00") &
            "   -   actually spent " & spent.ToString("0.00") &
            ControlChars.CrLf &
            "Not spent, because you waited: " & saved.ToString("0.00")
    End Sub

End Class

Friend Module Program

    <STAThread()>
    Friend Sub Main()
        Application.EnableVisualStyles()
        Application.Run(New SpendingForm())
    End Sub

End Module
