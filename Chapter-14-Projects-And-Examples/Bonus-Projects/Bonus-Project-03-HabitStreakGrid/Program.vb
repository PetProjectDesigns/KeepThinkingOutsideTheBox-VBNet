Imports System
Imports System.Drawing
Imports System.Windows.Forms

Public Class StreakGridForm
    Inherits Form

    Private Const HabitCount As Integer = 4
    Private Const DayCount As Integer = 7

    Private habitNames() As String = {
        "Water", "Move", "Meds", "Sleep by 11"
    }

    Private dayNames() As String = {
        "Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun"
    }

    ' The grid of buttons, and the grid of true/false behind it
    Private cells(HabitCount - 1, DayCount - 1) As Button
    Private done(HabitCount - 1, DayCount - 1) As Boolean

    Private headingLabel As Label
    Private streakLabel As Label
    Private clearButton As Button

    Private ReadOnly doneColour As Color = Color.FromArgb(96, 170, 110)
    Private ReadOnly emptyColour As Color = Color.FromArgb(232, 232, 236)

    Public Sub New()
        Text = "Habit Streak Grid"
        ClientSize = New Size(560, 330)
        BackColor = Color.FromArgb(250, 250, 250)
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False

        headingLabel = New Label()
        headingLabel.Text = "Click a square when you do the thing. That is all."
        headingLabel.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        headingLabel.ForeColor = Color.FromArgb(80, 80, 100)
        headingLabel.Location = New Point(20, 14)
        headingLabel.Size = New Size(520, 22)
        Controls.Add(headingLabel)

        ' Column headings: one per day
        For d As Integer = 0 To DayCount - 1
            Dim dayLabel As New Label()
            dayLabel.Text = dayNames(d)
            dayLabel.Font = New Font("Segoe UI", 9, FontStyle.Bold)
            dayLabel.ForeColor = Color.FromArgb(110, 110, 130)
            dayLabel.Location = New Point(150 + d * 56, 46)
            dayLabel.Size = New Size(50, 18)
            dayLabel.TextAlign = ContentAlignment.MiddleCenter
            Controls.Add(dayLabel)
        Next

        ' One row per habit: a name, then seven clickable squares
        For h As Integer = 0 To HabitCount - 1
            Dim nameLabel As New Label()
            nameLabel.Text = habitNames(h)
            nameLabel.Font = New Font("Segoe UI", 10)
            nameLabel.Location = New Point(20, 72 + h * 50)
            nameLabel.Size = New Size(124, 44)
            nameLabel.TextAlign = ContentAlignment.MiddleLeft
            Controls.Add(nameLabel)

            For d As Integer = 0 To DayCount - 1
                Dim cell As New Button()
                cell.Location = New Point(150 + d * 56, 70 + h * 50)
                cell.Size = New Size(50, 44)
                cell.BackColor = emptyColour
                cell.FlatStyle = FlatStyle.Flat
                cell.Tag = h.ToString() & "," & d.ToString()
                AddHandler cell.Click, AddressOf Cell_Click
                Controls.Add(cell)
                cells(h, d) = cell
            Next
        Next

        streakLabel = New Label()
        streakLabel.Font = New Font("Segoe UI", 11, FontStyle.Bold)
        streakLabel.ForeColor = Color.FromArgb(40, 60, 110)
        streakLabel.Location = New Point(20, 278)
        streakLabel.Size = New Size(360, 26)
        Controls.Add(streakLabel)

        clearButton = New Button()
        clearButton.Text = "Clear Week"
        clearButton.Location = New Point(410, 274)
        clearButton.Size = New Size(130, 32)
        AddHandler clearButton.Click, AddressOf ClearButton_Click
        Controls.Add(clearButton)

        UpdateStreak()
    End Sub

    ' Every square shares this one handler. Tag says which square it is.
    Private Sub Cell_Click(sender As Object, e As EventArgs)
        Dim cell As Button = CType(sender, Button)
        Dim parts() As String = CStr(cell.Tag).Split(","c)
        Dim h As Integer = Integer.Parse(parts(0))
        Dim d As Integer = Integer.Parse(parts(1))

        done(h, d) = Not done(h, d)
        PaintCell(h, d)
        UpdateStreak()
    End Sub

    Private Sub ClearButton_Click(sender As Object, e As EventArgs)
        For h As Integer = 0 To HabitCount - 1
            For d As Integer = 0 To DayCount - 1
                done(h, d) = False
                PaintCell(h, d)
            Next
        Next

        UpdateStreak()
    End Sub

    ' Colour is the only thing that shows state, so it lives in one place
    Private Sub PaintCell(h As Integer, d As Integer)
        If done(h, d) Then
            cells(h, d).BackColor = doneColour
        Else
            cells(h, d).BackColor = emptyColour
        End If
    End Sub

    ' The longest run of days where EVERY habit was done
    Private Function LongestFullStreak() As Integer
        Dim best As Integer = 0
        Dim run As Integer = 0

        For d As Integer = 0 To DayCount - 1
            Dim allDone As Boolean = True

            For h As Integer = 0 To HabitCount - 1
                If Not done(h, d) Then
                    allDone = False
                End If
            Next

            If allDone Then
                run = run + 1
                If run > best Then
                    best = run
                End If
            Else
                run = 0
            End If
        Next

        Return best
    End Function

    Private Sub UpdateStreak()
        Dim ticks As Integer = 0

        For h As Integer = 0 To HabitCount - 1
            For d As Integer = 0 To DayCount - 1
                If done(h, d) Then
                    ticks = ticks + 1
                End If
            Next
        Next

        Dim streak As Integer = LongestFullStreak()
        streakLabel.Text = ticks.ToString() & " squares filled  -  best full day run: " &
                           streak.ToString()
    End Sub

End Class

Friend Module Program

    <STAThread()>
    Friend Sub Main()
        Application.EnableVisualStyles()
        Application.Run(New StreakGridForm())
    End Sub

End Module
