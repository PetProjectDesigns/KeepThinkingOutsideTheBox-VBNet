Imports System
Imports System.Drawing
Imports System.Media
Imports System.Windows.Forms

Public Class FocusTimerForm
    Inherits Form

    Private modeLabel As Label
    Private countdownLabel As Label
    Private progressBar As ProgressBar
    Private focusLabel As Label
    Private focusMinutes As NumericUpDown
    Private breakLabel As Label
    Private breakMinutes As NumericUpDown
    Private startButton As Button
    Private resetButton As Button
    Private ticker As Timer

    ' The whole state of the timer lives in these four fields
    Private secondsLeft As Integer
    Private secondsTotal As Integer
    Private running As Boolean
    Private onBreak As Boolean

    Public Sub New()
        Text = "Focus Session Timer"
        ClientSize = New Size(420, 275)
        BackColor = Color.FromArgb(248, 248, 252)
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False

        modeLabel = New Label()
        modeLabel.Text = "READY"
        modeLabel.Font = New Font("Segoe UI", 11, FontStyle.Bold)
        modeLabel.ForeColor = Color.FromArgb(90, 90, 120)
        modeLabel.Location = New Point(20, 14)
        modeLabel.Size = New Size(380, 24)
        modeLabel.TextAlign = ContentAlignment.MiddleCenter

        countdownLabel = New Label()
        countdownLabel.Text = "25:00"
        countdownLabel.Font = New Font("Segoe UI", 40, FontStyle.Bold)
        countdownLabel.ForeColor = Color.FromArgb(40, 60, 110)
        countdownLabel.Location = New Point(20, 40)
        countdownLabel.Size = New Size(380, 70)
        countdownLabel.TextAlign = ContentAlignment.MiddleCenter

        progressBar = New ProgressBar()
        progressBar.Location = New Point(20, 118)
        progressBar.Size = New Size(380, 22)
        progressBar.Minimum = 0
        progressBar.Maximum = 100
        progressBar.Value = 0

        focusLabel = New Label()
        focusLabel.Text = "Focus minutes:"
        focusLabel.Location = New Point(20, 160)
        focusLabel.AutoSize = True

        focusMinutes = New NumericUpDown()
        focusMinutes.Location = New Point(125, 158)
        focusMinutes.Size = New Size(55, 25)
        focusMinutes.Minimum = 1
        focusMinutes.Maximum = 120
        focusMinutes.Value = 25

        breakLabel = New Label()
        breakLabel.Text = "Break minutes:"
        breakLabel.Location = New Point(210, 160)
        breakLabel.AutoSize = True

        breakMinutes = New NumericUpDown()
        breakMinutes.Location = New Point(315, 158)
        breakMinutes.Size = New Size(55, 25)
        breakMinutes.Minimum = 1
        breakMinutes.Maximum = 60
        breakMinutes.Value = 5

        startButton = New Button()
        startButton.Text = "Start Focus"
        startButton.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        startButton.Location = New Point(20, 200)
        startButton.Size = New Size(180, 40)
        AddHandler startButton.Click, AddressOf StartButton_Click

        resetButton = New Button()
        resetButton.Text = "Reset"
        resetButton.Location = New Point(220, 200)
        resetButton.Size = New Size(180, 40)
        AddHandler resetButton.Click, AddressOf ResetButton_Click

        ' The heartbeat: Tick fires once every 1000 milliseconds
        ticker = New Timer()
        ticker.Interval = 1000
        AddHandler ticker.Tick, AddressOf Ticker_Tick

        Controls.Add(modeLabel)
        Controls.Add(countdownLabel)
        Controls.Add(progressBar)
        Controls.Add(focusLabel)
        Controls.Add(focusMinutes)
        Controls.Add(breakLabel)
        Controls.Add(breakMinutes)
        Controls.Add(startButton)
        Controls.Add(resetButton)

        countdownLabel.Text = FormatTime(CInt(focusMinutes.Value) * 60)
    End Sub

    ' Returns the name of the session type we are currently on
    Private Function ModeName() As String
        If onBreak Then
            Return "BREAK"
        End If
        Return "FOCUS"
    End Function

    ' Start, pause and resume all live on this one button
    Private Sub StartButton_Click(sender As Object, e As EventArgs)
        If running Then
            ticker.Stop()
            running = False
            modeLabel.Text = "PAUSED"
            startButton.Text = "Resume"
            Return
        End If

        If secondsLeft = 0 Then
            BeginSession()
        End If

        ticker.Start()
        running = True
        modeLabel.Text = ModeName()
        startButton.Text = "Pause"
    End Sub

    Private Sub ResetButton_Click(sender As Object, e As EventArgs)
        ticker.Stop()
        running = False
        onBreak = False
        secondsLeft = 0
        secondsTotal = 0
        progressBar.Value = 0
        modeLabel.Text = "READY"
        startButton.Text = "Start Focus"
        countdownLabel.Text = FormatTime(CInt(focusMinutes.Value) * 60)
    End Sub

    ' Load the length for whichever session type is next
    Private Sub BeginSession()
        Dim minutes As Integer

        If onBreak Then
            minutes = CInt(breakMinutes.Value)
        Else
            minutes = CInt(focusMinutes.Value)
        End If

        secondsTotal = minutes * 60
        secondsLeft = secondsTotal
        progressBar.Value = 0
        UpdateDisplay()
    End Sub

    ' Runs once per second while the timer is going
    Private Sub Ticker_Tick(sender As Object, e As EventArgs)
        secondsLeft = secondsLeft - 1
        UpdateDisplay()

        If secondsLeft <= 0 Then
            ticker.Stop()
            running = False
            secondsLeft = 0
            progressBar.Value = 100

            Dim finished As String = ModeName()
            onBreak = Not onBreak
            modeLabel.Text = finished & " COMPLETE"
            startButton.Text = "Start " & ModeName()
            SystemSounds.Exclamation.Play()
        End If
    End Sub

    Private Sub UpdateDisplay()
        countdownLabel.Text = FormatTime(secondsLeft)

        If secondsTotal > 0 Then
            Dim done As Integer = secondsTotal - secondsLeft
            progressBar.Value = done * 100 \ secondsTotal
        End If
    End Sub

    ' 1505 seconds becomes "25:05"
    Private Function FormatTime(totalSeconds As Integer) As String
        Dim minutes As Integer = totalSeconds \ 60
        Dim seconds As Integer = totalSeconds Mod 60
        Return minutes.ToString("00") & ":" & seconds.ToString("00")
    End Function

End Class

Friend Module Program

    <STAThread()>
    Friend Sub Main()
        Application.EnableVisualStyles()
        Application.Run(New FocusTimerForm())
    End Sub

End Module
