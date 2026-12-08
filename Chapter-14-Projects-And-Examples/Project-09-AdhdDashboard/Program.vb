Imports System
Imports System.Collections.Generic
Imports System.Drawing
Imports System.IO
Imports Microsoft.VisualBasic.FileIO
Imports System.Windows.Forms

' ---------------------------------------------------------------
'  The data classes. Each one knows how to write itself as a line
'  of text, and how to read itself back. Nothing else does.
' ---------------------------------------------------------------

Public Class TaskCard

    Public Property Title As String
    Public Property Priority As Integer      ' 1 = now, 2 = soon, 3 = someday

    Public Sub New(title As String, priority As Integer)
        Me.Title = title
        Me.Priority = priority
    End Sub

    Public ReadOnly Property PriorityName As String
        Get
            Select Case Priority
                Case 1
                    Return "NOW"
                Case 2
                    Return "SOON"
                Case Else
                    Return "SOMEDAY"
            End Select
        End Get
    End Property

    Public Overrides Function ToString() As String
        Return PriorityName.PadRight(9) & Title
    End Function

    Public Function ToLine() As String
        Return "TASK," & Priority.ToString() & "," & Title.Replace(",", ";")
    End Function

    Public Shared Function FromParts(parts() As String) As TaskCard
        Dim priority As Integer

        If parts.Length < 3 OrElse Not Integer.TryParse(parts(1), priority) Then
            Return Nothing
        End If

        Return New TaskCard(parts(2), priority)
    End Function

End Class


Public Class MoodEntry

    Public Property Day As Date
    Public Property Energy As Integer
    Public Property Mood As Integer

    Public Sub New(day As Date, energy As Integer, mood As Integer)
        Me.Day = day
        Me.Energy = energy
        Me.Mood = mood
    End Sub

    Public Overrides Function ToString() As String
        Return Day.ToString("yyyy-MM-dd") & "   energy " & Energy.ToString() &
               "   mood " & Mood.ToString()
    End Function

    Public Function ToLine() As String
        Return "MOOD," & Day.ToString("yyyy-MM-dd") & "," &
               Energy.ToString() & "," & Mood.ToString()
    End Function

    Public Shared Function FromParts(parts() As String) As MoodEntry
        Dim day As Date
        Dim energy As Integer
        Dim mood As Integer

        If parts.Length < 4 Then
            Return Nothing
        End If
        If Not Date.TryParse(parts(1), day) Then
            Return Nothing
        End If
        If Not Integer.TryParse(parts(2), energy) Then
            Return Nothing
        End If
        If Not Integer.TryParse(parts(3), mood) Then
            Return Nothing
        End If

        Return New MoodEntry(day, energy, mood)
    End Function

End Class


' Everything the dashboard owns, in one object. The form asks
' this to save and load; it never touches the file itself.
Public Class DashboardData

    Public Property OneThing As String = ""
    Public Property Tasks As New List(Of TaskCard)()
    Public Property Moods As New List(Of MoodEntry)()

    Public Function ToFileText() As String
        Dim out As New Text.StringBuilder()

        out.AppendLine("ONETHING," & OneThing.Replace(",", ";"))

        For Each card As TaskCard In Tasks
            out.AppendLine(card.ToLine())
        Next

        For Each entry As MoodEntry In Moods
            out.AppendLine(entry.ToLine())
        Next

        Return out.ToString()
    End Function

    ' The first field of every line says what kind of thing it is,
    ' so one file can hold three different sorts of record.
    Public Sub FromFileText(text As String)
        OneThing = ""
        Tasks.Clear()
        Moods.Clear()

        Dim lines() As String = text.Replace(ControlChars.CrLf,
            ControlChars.Lf).Split(ControlChars.Lf)

        For Each line As String In lines
            If line.Trim().Length = 0 Then
                Continue For
            End If

            Dim parts() As String = line.Split(","c)

            Select Case parts(0)
                Case "ONETHING"
                    If parts.Length >= 2 Then
                        OneThing = parts(1)
                    End If

                Case "TASK"
                    Dim card As TaskCard = TaskCard.FromParts(parts)
                    If card IsNot Nothing Then
                        Tasks.Add(card)
                    End If

                Case "MOOD"
                    Dim entry As MoodEntry = MoodEntry.FromParts(parts)
                    If entry IsNot Nothing Then
                        Moods.Add(entry)
                    End If
            End Select
        Next
    End Sub

End Class


' ---------------------------------------------------------------
'  The window
' ---------------------------------------------------------------

Public Class DashboardForm
    Inherits Form

    Private tabs As TabControl
    Private statusLabel As Label

    ' Today tab
    Private oneThingBox As TextBox
    Private oneThingLabel As Label
    Private setThingButton As Button

    ' Tasks tab
    Private taskList As ListBox
    Private taskBox As TextBox
    Private taskPriority As ComboBox
    Private addTaskButton As Button
    Private doneTaskButton As Button

    ' Mood tab
    Private moodList As ListBox
    Private energyBox As NumericUpDown
    Private moodBox As NumericUpDown
    Private logMoodButton As Button
    Private moodSummary As Label

    Private data As New DashboardData()

    Private savePath As String = Path.Combine(
        Application.UserAppDataPath, "adhd-dashboard.txt")

    Public Sub New()
        Text = "My ADHD Dashboard"
        ClientSize = New Size(620, 480)
        BackColor = Color.FromArgb(250, 250, 252)
        MinimumSize = New Size(540, 420)

        tabs = New TabControl()
        tabs.Location = New Point(14, 14)
        tabs.Size = New Size(592, 410)
        tabs.Font = New Font("Segoe UI", 10)
        tabs.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or
                      AnchorStyles.Left Or AnchorStyles.Right

        tabs.TabPages.Add(BuildTodayTab())
        tabs.TabPages.Add(BuildTasksTab())
        tabs.TabPages.Add(BuildMoodTab())

        statusLabel = New Label()
        statusLabel.ForeColor = Color.FromArgb(130, 130, 130)
        statusLabel.Location = New Point(16, 434)
        statusLabel.Size = New Size(590, 36)
        statusLabel.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left Or
                             AnchorStyles.Right

        Controls.Add(tabs)
        Controls.Add(statusLabel)

        AddHandler FormClosing, AddressOf Form_Closing

        Load_All()
    End Sub

    ' ---- tab builders ----

    Private Function BuildTodayTab() As TabPage
        Dim page As New TabPage("Today")
        page.BackColor = Color.FromArgb(252, 252, 250)

        Dim prompt As New Label()
        prompt.Text = "What is the ONE thing that would make today a win?"
        prompt.Font = New Font("Segoe UI", 10)
        prompt.Location = New Point(20, 24)
        prompt.Size = New Size(520, 24)

        oneThingBox = New TextBox()
        oneThingBox.Font = New Font("Segoe UI", 11)
        oneThingBox.Location = New Point(20, 54)
        oneThingBox.Size = New Size(400, 28)

        setThingButton = New Button()
        setThingButton.Text = "Set"
        setThingButton.Location = New Point(432, 52)
        setThingButton.Size = New Size(100, 32)
        AddHandler setThingButton.Click, AddressOf SetThing_Click

        oneThingLabel = New Label()
        oneThingLabel.Font = New Font("Segoe UI", 18, FontStyle.Bold)
        oneThingLabel.ForeColor = Color.FromArgb(40, 60, 110)
        oneThingLabel.Location = New Point(20, 110)
        oneThingLabel.Size = New Size(512, 90)
        oneThingLabel.TextAlign = ContentAlignment.MiddleCenter

        page.Controls.Add(prompt)
        page.Controls.Add(oneThingBox)
        page.Controls.Add(setThingButton)
        page.Controls.Add(oneThingLabel)
        Return page
    End Function

    Private Function BuildTasksTab() As TabPage
        Dim page As New TabPage("Tasks")
        page.BackColor = Color.FromArgb(252, 252, 250)

        taskList = New ListBox()
        taskList.Font = New Font("Consolas", 10)
        taskList.Location = New Point(20, 20)
        taskList.Size = New Size(512, 240)

        taskBox = New TextBox()
        taskBox.Location = New Point(20, 274)
        taskBox.Size = New Size(280, 26)

        taskPriority = New ComboBox()
        taskPriority.DropDownStyle = ComboBoxStyle.DropDownList
        taskPriority.Location = New Point(310, 274)
        taskPriority.Size = New Size(110, 26)
        taskPriority.Items.Add("NOW")
        taskPriority.Items.Add("SOON")
        taskPriority.Items.Add("SOMEDAY")
        taskPriority.SelectedIndex = 1

        addTaskButton = New Button()
        addTaskButton.Text = "Add"
        addTaskButton.Location = New Point(432, 272)
        addTaskButton.Size = New Size(100, 30)
        AddHandler addTaskButton.Click, AddressOf AddTask_Click

        doneTaskButton = New Button()
        doneTaskButton.Text = "Done - Remove"
        doneTaskButton.Location = New Point(20, 314)
        doneTaskButton.Size = New Size(180, 32)
        AddHandler doneTaskButton.Click, AddressOf DoneTask_Click

        page.Controls.Add(taskList)
        page.Controls.Add(taskBox)
        page.Controls.Add(taskPriority)
        page.Controls.Add(addTaskButton)
        page.Controls.Add(doneTaskButton)
        Return page
    End Function

    Private Function BuildMoodTab() As TabPage
        Dim page As New TabPage("Energy")
        page.BackColor = Color.FromArgb(252, 252, 250)

        moodList = New ListBox()
        moodList.Font = New Font("Consolas", 10)
        moodList.Location = New Point(20, 20)
        moodList.Size = New Size(512, 220)

        Dim energyLabel As New Label()
        energyLabel.Text = "Energy 1-5"
        energyLabel.Location = New Point(20, 256)
        energyLabel.AutoSize = True

        energyBox = New NumericUpDown()
        energyBox.Location = New Point(20, 276)
        energyBox.Size = New Size(60, 26)
        energyBox.Minimum = 1
        energyBox.Maximum = 5
        energyBox.Value = 3

        Dim moodLabel As New Label()
        moodLabel.Text = "Mood 1-5"
        moodLabel.Location = New Point(96, 256)
        moodLabel.AutoSize = True

        moodBox = New NumericUpDown()
        moodBox.Location = New Point(96, 276)
        moodBox.Size = New Size(60, 26)
        moodBox.Minimum = 1
        moodBox.Maximum = 5
        moodBox.Value = 3

        logMoodButton = New Button()
        logMoodButton.Text = "Log Today"
        logMoodButton.Location = New Point(176, 274)
        logMoodButton.Size = New Size(130, 30)
        AddHandler logMoodButton.Click, AddressOf LogMood_Click

        moodSummary = New Label()
        moodSummary.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        moodSummary.ForeColor = Color.FromArgb(40, 60, 110)
        moodSummary.Location = New Point(20, 318)
        moodSummary.Size = New Size(512, 24)

        page.Controls.Add(moodList)
        page.Controls.Add(energyLabel)
        page.Controls.Add(energyBox)
        page.Controls.Add(moodLabel)
        page.Controls.Add(moodBox)
        page.Controls.Add(logMoodButton)
        page.Controls.Add(moodSummary)
        return page
    End Function

    ' ---- handlers ----

    Private Sub SetThing_Click(sender As Object, e As EventArgs)
        Dim wish As String = oneThingBox.Text.Trim()

        If wish.Length = 0 Then
            statusLabel.Text = "Type something first - anything counts."
            Return
        End If

        data.OneThing = wish
        RefreshToday()
        Save_All()
    End Sub

    Private Sub AddTask_Click(sender As Object, e As EventArgs)
        Dim title As String = taskBox.Text.Trim()

        If title.Length = 0 Then
            statusLabel.Text = "Give the task a name first."
            Return
        End If

        data.Tasks.Add(New TaskCard(title, taskPriority.SelectedIndex + 1))
        taskBox.Clear()
        taskBox.Focus()
        RefreshTasks()
        Save_All()
    End Sub

    Private Sub DoneTask_Click(sender As Object, e As EventArgs)
        If taskList.SelectedIndex < 0 Then
            statusLabel.Text = "Pick a task first."
            Return
        End If

        data.Tasks.RemoveAt(taskList.SelectedIndex)
        RefreshTasks()
        Save_All()
    End Sub

    Private Sub LogMood_Click(sender As Object, e As EventArgs)
        data.Moods.Add(New MoodEntry(Date.Today, CInt(energyBox.Value),
                                     CInt(moodBox.Value)))
        RefreshMood()
        Save_All()
    End Sub

    ' ---- display ----

    Private Sub RefreshAll()
        RefreshToday()
        RefreshTasks()
        RefreshMood()
    End Sub

    Private Sub RefreshToday()
        oneThingLabel.Text = data.OneThing
        oneThingBox.Text = data.OneThing
    End Sub

    Private Sub RefreshTasks()
        taskList.Items.Clear()

        SortTasks()

        For Each card As TaskCard In data.Tasks
            taskList.Items.Add(card)
        Next

        tabs.TabPages(1).Text = "Tasks (" & data.Tasks.Count.ToString() & ")"
    End Sub

    Private Sub SortTasks()
        data.Tasks.Sort(AddressOf ByPriority)
    End Sub

    Private Function ByPriority(a As TaskCard, b As TaskCard) As Integer
        Return a.Priority.CompareTo(b.Priority)
    End Function

    Private Sub RefreshMood()
        moodList.Items.Clear()

        For Each entry As MoodEntry In data.Moods
            moodList.Items.Add(entry)
        Next

        If data.Moods.Count = 0 Then
            moodSummary.Text = "No readings yet."
            Return
        End If

        Dim energyTotal As Double = 0
        Dim moodTotal As Double = 0

        For Each entry As MoodEntry In data.Moods
            energyTotal = energyTotal + entry.Energy
            moodTotal = moodTotal + entry.Mood
        Next

        moodSummary.Text = data.Moods.Count.ToString() &
            " readings  -  average energy " &
            (energyTotal / data.Moods.Count).ToString("0.0") &
            ", average mood " &
            (moodTotal / data.Moods.Count).ToString("0.0")
    End Sub

    ' ---- one file for everything ----

    Private Sub Save_All()
        Try
            FileSystem.WriteAllText(savePath, data.ToFileText(), False)
            statusLabel.Text = "Saved to " & savePath
        Catch ex As IOException
            statusLabel.Text = "Could not save: " & ex.Message
        End Try
    End Sub

    Private Sub Load_All()
        If Not FileSystem.FileExists(savePath) Then
            statusLabel.Text = "New dashboard. It will be saved to " & savePath
            RefreshAll()
            Return
        End If

        Try
            data.FromFileText(FileSystem.ReadAllText(savePath))
            statusLabel.Text = "Loaded " & data.Tasks.Count.ToString() &
                               " tasks and " & data.Moods.Count.ToString() &
                               " readings."
        Catch ex As IOException
            statusLabel.Text = "Could not read the file: " & ex.Message
        End Try

        RefreshAll()
    End Sub

    Private Sub Form_Closing(sender As Object, e As FormClosingEventArgs)
        Save_All()
    End Sub

End Class

Friend Module Program

    <STAThread()>
    Friend Sub Main()
        Application.EnableVisualStyles()
        Application.Run(New DashboardForm())
    End Sub

End Module
