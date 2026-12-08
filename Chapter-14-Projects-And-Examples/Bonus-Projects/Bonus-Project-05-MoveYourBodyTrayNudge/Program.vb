Imports System
Imports System.Drawing
Imports System.Windows.Forms

Public Class TrayNudgeForm
    Inherits Form

    Private headingLabel As Label
    Private everyLabel As Label
    Private everyMinutes As NumericUpDown
    Private startButton As Button
    Private nextLabel As Label
    Private lastLabel As Label
    Private hintLabel As Label

    Private tray As NotifyIcon
    Private trayMenu As ContextMenuStrip
    Private ticker As Timer

    ' State: when the next nudge is due, and how many have fired
    Private nextNudge As Date
    Private nudgeCount As Integer
    Private watching As Boolean

    Private ReadOnly nudges() As String = {
        "Stand up. Just stand. That is the whole task.",
        "Roll your shoulders back five times.",
        "Look at something 20 feet away for 20 seconds.",
        "Walk to the furthest window and come back.",
        "Drink some water while you are up."
    }

    Public Sub New()
        Text = "Move-Your-Body Nudge"
        ClientSize = New Size(420, 260)
        BackColor = Color.FromArgb(248, 250, 248)
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False

        headingLabel = New Label()
        headingLabel.Text = "A tap on the shoulder, not a telling off."
        headingLabel.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        headingLabel.ForeColor = Color.FromArgb(70, 90, 70)
        headingLabel.Location = New Point(20, 16)
        headingLabel.Size = New Size(380, 22)

        everyLabel = New Label()
        everyLabel.Text = "Nudge me every"
        everyLabel.Location = New Point(20, 56)
        everyLabel.AutoSize = True

        everyMinutes = New NumericUpDown()
        everyMinutes.Location = New Point(125, 54)
        everyMinutes.Size = New Size(60, 25)
        everyMinutes.Minimum = 1
        everyMinutes.Maximum = 180
        everyMinutes.Value = 30

        hintLabel = New Label()
        hintLabel.Text = "minutes"
        hintLabel.Location = New Point(192, 56)
        hintLabel.AutoSize = True

        startButton = New Button()
        startButton.Text = "Start Watching"
        startButton.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        startButton.Location = New Point(20, 96)
        startButton.Size = New Size(380, 40)
        AddHandler startButton.Click, AddressOf StartButton_Click

        nextLabel = New Label()
        nextLabel.Text = "Not watching."
        nextLabel.Font = New Font("Segoe UI", 11, FontStyle.Bold)
        nextLabel.ForeColor = Color.FromArgb(50, 90, 60)
        nextLabel.Location = New Point(20, 152)
        nextLabel.Size = New Size(380, 26)

        lastLabel = New Label()
        lastLabel.Text = "No nudges yet."
        lastLabel.ForeColor = Color.FromArgb(120, 120, 120)
        lastLabel.Location = New Point(20, 182)
        lastLabel.Size = New Size(380, 40)

        Dim closeHint As New Label()
        closeHint.Text = "Closing this window hides it in the tray - it keeps watching."
        closeHint.ForeColor = Color.FromArgb(140, 140, 140)
        closeHint.Location = New Point(20, 228)
        closeHint.Size = New Size(380, 20)

        ' The tray menu, so the program can be reached with no window
        trayMenu = New ContextMenuStrip()
        trayMenu.Items.Add("Show window", Nothing, AddressOf ShowWindow_Click)
        trayMenu.Items.Add("Nudge me now", Nothing, AddressOf NudgeNow_Click)
        trayMenu.Items.Add("-")
        trayMenu.Items.Add("Exit", Nothing, AddressOf Exit_Click)

        tray = New NotifyIcon()
        tray.Icon = SystemIcons.Information
        tray.Text = "Move-Your-Body Nudge"
        tray.ContextMenuStrip = trayMenu
        tray.Visible = True
        AddHandler tray.DoubleClick, AddressOf ShowWindow_Click

        ticker = New Timer()
        ticker.Interval = 1000
        AddHandler ticker.Tick, AddressOf Ticker_Tick

        AddHandler FormClosing, AddressOf Form_Closing

        Controls.Add(headingLabel)
        Controls.Add(everyLabel)
        Controls.Add(everyMinutes)
        Controls.Add(hintLabel)
        Controls.Add(startButton)
        Controls.Add(nextLabel)
        Controls.Add(lastLabel)
        Controls.Add(closeHint)
    End Sub

    Private Sub StartButton_Click(sender As Object, e As EventArgs)
        If watching Then
            StopWatching()
        Else
            StartWatching(Date.Now)
        End If
    End Sub

    ' Times are passed in rather than read from the clock, so this
    ' can be driven with a known "now" when testing.
    Private Sub StartWatching(from As Date)
        watching = True
        ScheduleNext(from)
        ticker.Start()
        startButton.Text = "Stop Watching"
    End Sub

    Private Sub StopWatching()
        watching = False
        ticker.Stop()
        startButton.Text = "Start Watching"
        nextLabel.Text = "Not watching."
    End Sub

    Private Sub ScheduleNext(from As Date)
        nextNudge = from.AddMinutes(CInt(everyMinutes.Value))
        nextLabel.Text = "Next nudge at " & nextNudge.ToString("HH:mm:ss")
    End Sub

    ' True when the moment has arrived. Split out so it can be tested.
    Private Function IsDue(now As Date) As Boolean
        If Not watching Then
            Return False
        End If
        Return now >= nextNudge
    End Function

    Private Sub Ticker_Tick(sender As Object, e As EventArgs)
        CheckClock(Date.Now)
    End Sub

    Private Sub CheckClock(now As Date)
        If Not IsDue(now) Then
            Return
        End If

        Nudge()
        ScheduleNext(now)
    End Sub

    ' Show a balloon over the tray icon, cycling through the messages
    Private Sub Nudge()
        Dim message As String = nudges(nudgeCount Mod nudges.Length)
        nudgeCount = nudgeCount + 1

        tray.BalloonTipTitle = "Time to move"
        tray.BalloonTipText = message
        tray.ShowBalloonTip(6000)

        lastLabel.Text = "Nudge " & nudgeCount.ToString() & ": " & message
    End Sub

    Private Sub NudgeNow_Click(sender As Object, e As EventArgs)
        Nudge()
    End Sub

    Private Sub ShowWindow_Click(sender As Object, e As EventArgs)
        Show()
        WindowState = FormWindowState.Normal
        BringToFront()
    End Sub

    ' Closing the window hides it instead, so the watching continues
    Private Sub Form_Closing(sender As Object, e As FormClosingEventArgs)
        If e.CloseReason <> CloseReason.UserClosing Then
            Return
        End If

        e.Cancel = True
        Hide()
        tray.BalloonTipTitle = "Still here"
        tray.BalloonTipText = "Right-click the tray icon to exit properly."
        tray.ShowBalloonTip(3000)
    End Sub

    ' The only real way out - and it must clean up the tray icon
    Private Sub Exit_Click(sender As Object, e As EventArgs)
        ticker.Stop()
        tray.Visible = False
        tray.Dispose()
        Application.Exit()
    End Sub

End Class

Friend Module Program

    <STAThread()>
    Friend Sub Main()
        Application.EnableVisualStyles()
        Application.Run(New TrayNudgeForm())
    End Sub

End Module
