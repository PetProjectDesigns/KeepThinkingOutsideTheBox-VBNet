Imports System
Imports System.Collections.Generic
Imports System.Drawing
Imports System.IO
Imports System.Threading.Tasks
Imports System.Windows.Forms

' What the background work reports back as it goes
Public Class ScanProgress

    Public Property Looked As Integer
    Public Property Found As Integer
    Public Property Current As String

    Public Sub New(looked As Integer, found As Integer, current As String)
        Me.Looked = looked
        Me.Found = found
        Me.Current = current
    End Sub

End Class


Public Class DeclutterForm
    Inherits Form

    Private headingLabel As Label
    Private folderBox As TextBox
    Private browseButton As Button
    Private daysLabel As Label
    Private daysBox As NumericUpDown
    Private scanButton As Button
    Private fileList As ListBox
    Private progressBar As ProgressBar
    Private statusLabel As Label
    Private archiveButton As Button

    Private found As New List(Of String)()
    Private scanning As Boolean

    Public Sub New()
        Text = "Downloads Declutterer"
        ClientSize = New Size(640, 470)
        BackColor = Color.FromArgb(250, 250, 252)
        MinimumSize = New Size(560, 400)

        headingLabel = New Label()
        headingLabel.Text = "Nothing is deleted. Old files just move into a dated folder."
        headingLabel.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        headingLabel.ForeColor = Color.FromArgb(80, 80, 100)
        headingLabel.Location = New Point(20, 14)
        headingLabel.Size = New Size(600, 22)

        folderBox = New TextBox()
        folderBox.Font = New Font("Segoe UI", 10)
        folderBox.Location = New Point(20, 44)
        folderBox.Size = New Size(490, 26)
        folderBox.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or
                           AnchorStyles.Right
        folderBox.Text = Environment.GetFolderPath(
            Environment.SpecialFolder.UserProfile) & "\Downloads"

        browseButton = New Button()
        browseButton.Text = "Browse..."
        browseButton.Location = New Point(520, 42)
        browseButton.Size = New Size(100, 30)
        browseButton.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        AddHandler browseButton.Click, AddressOf BrowseButton_Click

        daysLabel = New Label()
        daysLabel.Text = "Older than"
        daysLabel.Location = New Point(20, 86)
        daysLabel.AutoSize = True

        daysBox = New NumericUpDown()
        daysBox.Location = New Point(100, 84)
        daysBox.Size = New Size(70, 26)
        daysBox.Minimum = 1
        daysBox.Maximum = 3650
        daysBox.Value = 30

        Dim daysSuffix As New Label()
        daysSuffix.Text = "days"
        daysSuffix.Location = New Point(178, 86)
        daysSuffix.AutoSize = True

        scanButton = New Button()
        scanButton.Text = "Scan"
        scanButton.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        scanButton.Location = New Point(240, 82)
        scanButton.Size = New Size(140, 32)
        AddHandler scanButton.Click, AddressOf ScanButton_Click

        fileList = New ListBox()
        fileList.Font = New Font("Consolas", 9)
        fileList.Location = New Point(20, 128)
        fileList.Size = New Size(600, 250)
        fileList.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or
                          AnchorStyles.Left Or AnchorStyles.Right

        progressBar = New ProgressBar()
        progressBar.Location = New Point(20, 388)
        progressBar.Size = New Size(600, 16)
        progressBar.Style = ProgressBarStyle.Marquee
        progressBar.MarqueeAnimationSpeed = 0
        progressBar.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left Or
                             AnchorStyles.Right

        statusLabel = New Label()
        statusLabel.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        statusLabel.ForeColor = Color.FromArgb(40, 60, 110)
        statusLabel.Location = New Point(20, 412)
        statusLabel.Size = New Size(400, 24)
        statusLabel.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left

        archiveButton = New Button()
        archiveButton.Text = "Move Them To Archive"
        archiveButton.Location = New Point(390, 408)
        archiveButton.Size = New Size(230, 34)
        archiveButton.Enabled = False
        archiveButton.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        AddHandler archiveButton.Click, AddressOf ArchiveButton_Click

        Controls.Add(headingLabel)
        Controls.Add(folderBox)
        Controls.Add(browseButton)
        Controls.Add(daysLabel)
        Controls.Add(daysBox)
        Controls.Add(daysSuffix)
        Controls.Add(scanButton)
        Controls.Add(fileList)
        Controls.Add(progressBar)
        Controls.Add(statusLabel)
        Controls.Add(archiveButton)

        statusLabel.Text = "Pick a folder and press Scan."
    End Sub

    Private Sub BrowseButton_Click(sender As Object, e As EventArgs)
        Dim dialog As New FolderBrowserDialog()
        dialog.Description = "Which folder needs decluttering?"

        If dialog.ShowDialog() = DialogResult.OK Then
            folderBox.Text = dialog.SelectedPath
        End If
    End Sub

    ' Async Sub, not Async Function, because it is an event handler.
    ' This is the one place Async Sub is correct.
    Private Async Sub ScanButton_Click(sender As Object, e As EventArgs)
        If scanning Then
            Return
        End If

        Dim folder As String = folderBox.Text.Trim()

        If Not Directory.Exists(folder) Then
            statusLabel.Text = "That folder does not exist."
            Return
        End If

        scanning = True
        scanButton.Enabled = False
        archiveButton.Enabled = False
        progressBar.MarqueeAnimationSpeed = 30
        fileList.Items.Clear()
        found.Clear()

        Dim cutoff As Date = Date.Now.AddDays(-CInt(daysBox.Value))

        ' IProgress hands updates back to the UI thread for us
        Dim reporter As New Progress(Of ScanProgress)(AddressOf Report)

        Try
            Dim matches As List(Of String) =
                Await ScanAsync(folder, cutoff, reporter)

            found = matches
            ShowResults()
        Catch ex As UnauthorizedAccessException
            statusLabel.Text = "Windows would not let me read that folder."
        Catch ex As IOException
            statusLabel.Text = "Could not read the folder: " & ex.Message
        Finally
            scanning = False
            scanButton.Enabled = True
            progressBar.MarqueeAnimationSpeed = 0
        End Try
    End Sub

    ' The slow part, moved off the UI thread by Task.Run so the
    ' window keeps repainting while it works.
    Private Async Function ScanAsync(folder As String, cutoff As Date,
                                     reporter As IProgress(Of ScanProgress)) _
                                     As Task(Of List(Of String))
        Return Await Task.Run(
            Function()
                Dim hits As New List(Of String)()
                Dim looked As Integer = 0

                For Each filePath As String In Directory.EnumerateFiles(folder)
                    looked = looked + 1

                    Try
                        Dim info As New FileInfo(filePath)

                        If info.LastWriteTime < cutoff Then
                            hits.Add(filePath)
                        End If
                    Catch ex As IOException
                        ' A file that vanished or is locked is not a
                        ' reason to abandon the whole scan
                    End Try

                    If looked Mod 25 = 0 Then
                        reporter.Report(New ScanProgress(
                            looked, hits.Count, Path.GetFileName(filePath)))
                    End If
                Next

                reporter.Report(New ScanProgress(looked, hits.Count, ""))
                Return hits
            End Function)
    End Function

    ' Called on the UI thread, so touching controls here is safe
    Private Sub Report(value As ScanProgress)
        statusLabel.Text = "Looked at " & value.Looked.ToString() &
                           ", found " & value.Found.ToString()
    End Sub

    Private Sub ShowResults()
        fileList.Items.Clear()

        For Each filePath As String In found
            Dim info As New FileInfo(filePath)
            fileList.Items.Add(info.LastWriteTime.ToString("yyyy-MM-dd") &
                               "  " & FormatSize(info.Length).PadLeft(9) &
                               "  " & info.Name)
        Next

        If found.Count = 0 Then
            statusLabel.Text = "Nothing old enough. Folder is fine."
            archiveButton.Enabled = False
        Else
            statusLabel.Text = found.Count.ToString() & " files ready to archive."
            archiveButton.Enabled = True
        End If
    End Sub

    Private Function FormatSize(bytes As Long) As String
        If bytes < 1024 Then
            Return bytes.ToString() & " B"
        ElseIf bytes < 1024 * 1024 Then
            Return (bytes \ 1024).ToString() & " KB"
        End If
        Return (bytes \ (1024 * 1024)).ToString() & " MB"
    End Function

    ' Moves, never deletes. Everything lands in one dated folder
    ' so a mistake is one drag away from being undone.
    Private Sub ArchiveButton_Click(sender As Object, e As EventArgs)
        If found.Count = 0 Then
            Return
        End If

        Dim folder As String = folderBox.Text.Trim()
        Dim archive As String = Path.Combine(
            folder, "Archive-" & Date.Today.ToString("yyyy-MM"))

        Dim moved As Integer = 0
        Dim failed As Integer = 0

        Try
            Directory.CreateDirectory(archive)
        Catch ex As IOException
            statusLabel.Text = "Could not create the archive folder."
            Return
        End Try

        For Each filePath As String In found
            Try
                File.Move(filePath, UniqueName(archive, Path.GetFileName(filePath)))
                moved = moved + 1
            Catch ex As IOException
                failed = failed + 1
            Catch ex As UnauthorizedAccessException
                failed = failed + 1
            End Try
        Next

        found.Clear()
        fileList.Items.Clear()
        archiveButton.Enabled = False
        statusLabel.Text = "Moved " & moved.ToString() & " files." &
                           FailNote(failed)
    End Sub

    ' Never overwrite: report.pdf becomes report (2).pdf
    Private Function UniqueName(folder As String, name As String) As String
        Dim candidate As String = Path.Combine(folder, name)
        Dim stem As String = Path.GetFileNameWithoutExtension(name)
        Dim ext As String = Path.GetExtension(name)
        Dim n As Integer = 2

        While File.Exists(candidate)
            candidate = Path.Combine(folder,
                stem & " (" & n.ToString() & ")" & ext)
            n = n + 1
        End While

        Return candidate
    End Function

    Private Function FailNote(failed As Integer) As String
        If failed = 0 Then
            Return ""
        End If
        Return "  (" & failed.ToString() & " could not be moved)"
    End Function

End Class

Friend Module Program

    <STAThread()>
    Friend Sub Main()
        Application.EnableVisualStyles()
        Application.Run(New DeclutterForm())
    End Sub

End Module
