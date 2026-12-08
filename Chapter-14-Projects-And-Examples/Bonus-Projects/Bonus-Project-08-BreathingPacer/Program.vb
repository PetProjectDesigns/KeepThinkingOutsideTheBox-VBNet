Imports System
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms

' A Panel that draws into an off-screen buffer first.
' DoubleBuffered is Protected, so the only way to switch it on
' is from inside a class that inherits from Panel.
Public Class BufferedPanel
    Inherits Panel

    Public Sub New()
        DoubleBuffered = True
    End Sub

End Class


Public Class BreathingForm
    Inherits Form

    Private canvas As BufferedPanel
    Private phaseLabel As Label
    Private countLabel As Label
    Private startButton As Button
    Private cycleLabel As Label
    Private ticker As Timer

    ' The 4-4-6 pattern, in tenths of a second
    Private ReadOnly phaseNames() As String = {
        "Breathe in", "Hold", "Breathe out"
    }
    Private ReadOnly phaseLengths() As Integer = {40, 40, 60}

    Private phase As Integer
    Private stepsDone As Integer
    Private cycles As Integer
    Private running As Boolean

    Private ReadOnly inColour As Color = Color.FromArgb(90, 150, 210)
    Private ReadOnly holdColour As Color = Color.FromArgb(150, 140, 200)
    Private ReadOnly outColour As Color = Color.FromArgb(110, 180, 150)

    Private Const MinRadius As Integer = 34
    Private Const MaxRadius As Integer = 116

    Public Sub New()
        Text = "Breathing Pacer"
        ClientSize = New Size(360, 440)
        BackColor = Color.FromArgb(28, 32, 44)
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False

        phaseLabel = New Label()
        phaseLabel.Text = "Ready"
        phaseLabel.Font = New Font("Segoe UI", 16, FontStyle.Bold)
        phaseLabel.ForeColor = Color.FromArgb(235, 235, 240)
        phaseLabel.Location = New Point(20, 20)
        phaseLabel.Size = New Size(320, 34)
        phaseLabel.TextAlign = ContentAlignment.MiddleCenter

        ' A BufferedPanel, not a plain Panel, so the circle
        ' does not flicker as it is redrawn ten times a second
        canvas = New BufferedPanel()
        canvas.Location = New Point(30, 64)
        canvas.Size = New Size(300, 260)
        canvas.BackColor = Color.FromArgb(28, 32, 44)
        AddHandler canvas.Paint, AddressOf Canvas_Paint

        countLabel = New Label()
        countLabel.Text = ""
        countLabel.Font = New Font("Segoe UI", 12)
        countLabel.ForeColor = Color.FromArgb(170, 175, 190)
        countLabel.Location = New Point(20, 330)
        countLabel.Size = New Size(320, 26)
        countLabel.TextAlign = ContentAlignment.MiddleCenter

        cycleLabel = New Label()
        cycleLabel.Text = "0 full breaths"
        cycleLabel.ForeColor = Color.FromArgb(130, 135, 150)
        cycleLabel.Location = New Point(20, 356)
        cycleLabel.Size = New Size(320, 22)
        cycleLabel.TextAlign = ContentAlignment.MiddleCenter

        startButton = New Button()
        startButton.Text = "Start"
        startButton.Font = New Font("Segoe UI", 11, FontStyle.Bold)
        startButton.FlatStyle = FlatStyle.Flat
        startButton.BackColor = Color.FromArgb(60, 68, 88)
        startButton.ForeColor = Color.FromArgb(235, 235, 240)
        startButton.Location = New Point(90, 388)
        startButton.Size = New Size(180, 38)
        AddHandler startButton.Click, AddressOf StartButton_Click

        ticker = New Timer()
        ticker.Interval = 100
        AddHandler ticker.Tick, AddressOf Ticker_Tick

        Controls.Add(phaseLabel)
        Controls.Add(canvas)
        Controls.Add(countLabel)
        Controls.Add(cycleLabel)
        Controls.Add(startButton)
    End Sub

    Private Sub StartButton_Click(sender As Object, e As EventArgs)
        If running Then
            ticker.Stop()
            running = False
            startButton.Text = "Start"
            phaseLabel.Text = "Paused"
            Return
        End If

        running = True
        ticker.Start()
        startButton.Text = "Stop"
        UpdateLabels()
    End Sub

    Private Sub Ticker_Tick(sender As Object, e As EventArgs)
        stepsDone = stepsDone + 1

        If stepsDone >= phaseLengths(phase) Then
            stepsDone = 0
            phase = phase + 1

            If phase >= phaseNames.Length Then
                phase = 0
                cycles = cycles + 1
            End If
        End If

        UpdateLabels()
        ' Asking for a repaint, rather than painting here
        canvas.Invalidate()
    End Sub

    ' How far through the current phase we are, 0.0 to 1.0
    Private Function PhaseProgress() As Double
        Return stepsDone / phaseLengths(phase)
    End Function

    ' The circle grows on the in-breath, holds, then shrinks
    Private Function CircleRadius() As Integer
        Dim span As Integer = MaxRadius - MinRadius
        Dim p As Double = PhaseProgress()

        Select Case phase
            Case 0
                Return MinRadius + CInt(span * p)
            Case 1
                Return MaxRadius
            Case Else
                Return MaxRadius - CInt(span * p)
        End Select
    End Function

    Private Function PhaseColour() As Color
        Select Case phase
            Case 0
                Return inColour
            Case 1
                Return holdColour
            Case Else
                Return outColour
        End Select
    End Function

    Private Function SecondsLeft() As Integer
        Dim tenths As Integer = phaseLengths(phase) - stepsDone
        Return CInt(Math.Ceiling(tenths / 10.0))
    End Function

    Private Sub UpdateLabels()
        phaseLabel.Text = phaseNames(phase)
        countLabel.Text = SecondsLeft().ToString()
        cycleLabel.Text = cycles.ToString() & " full breaths"
    End Sub

    ' Everything drawn by hand. e.Graphics is the surface.
    Private Sub Canvas_Paint(sender As Object, e As PaintEventArgs)
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias

        Dim midX As Integer = canvas.Width \ 2
        Dim midY As Integer = canvas.Height \ 2
        Dim r As Integer = CircleRadius()

        ' A faint ring showing the size the circle will reach
        Using guide As New Pen(Color.FromArgb(52, 58, 74), 2)
            g.DrawEllipse(guide, midX - MaxRadius, midY - MaxRadius,
                          MaxRadius * 2, MaxRadius * 2)
        End Using

        Using fill As New SolidBrush(PhaseColour())
            g.FillEllipse(fill, midX - r, midY - r, r * 2, r * 2)
        End Using

        Using edge As New Pen(Color.FromArgb(225, 230, 240), 2)
            g.DrawEllipse(edge, midX - r, midY - r, r * 2, r * 2)
        End Using
    End Sub

End Class

Friend Module Program

    <STAThread()>
    Friend Sub Main()
        Application.EnableVisualStyles()
        Application.Run(New BreathingForm())
    End Sub

End Module
