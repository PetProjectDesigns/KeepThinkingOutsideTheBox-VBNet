Imports System
Imports System.Drawing
Imports System.Windows.Forms

Public Class SpinnerForm
    Inherits Form

    Private headingLabel As Label
    Private categoryBox As ComboBox
    Private resultLabel As Label
    Private spinButton As Button
    Private hintLabel As Label
    Private spinTimer As Timer

    ' Three fixed option sets - one per category
    Private tinyStarts() As String = {
        "Set a 5 minute timer and just open the file",
        "Write one bad sentence on purpose",
        "Tidy only the thing directly in front of you",
        "Say the next step out loud, then do that",
        "Do the boring half first, badly",
        "Put on one song and start when it starts"
    }

    Private bodyResets() As String = {
        "Drink a full glass of water",
        "Stand up and stretch your arms overhead",
        "Walk to the furthest window and look out",
        "Ten slow breaths, counting each one",
        "Wash your face with cold water",
        "Step outside for two minutes"
    }

    Private brainBreaks() As String = {
        "Put everything on paper, no order needed",
        "Text one person a single sentence",
        "Pick the smallest task and finish it fully",
        "Set a timer for 10 minutes of nothing",
        "Change rooms and take only one task",
        "Do the thing you have rescheduled twice"
    }

    Private picker As New Random()
    Private spinsLeft As Integer

    Public Sub New()
        Text = "Stuck-Point Spinner"
        ClientSize = New Size(460, 300)
        BackColor = Color.FromArgb(246, 248, 252)
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False

        headingLabel = New Label()
        headingLabel.Text = "Stuck? Do not decide. Let the spinner decide."
        headingLabel.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        headingLabel.ForeColor = Color.FromArgb(80, 80, 100)
        headingLabel.Location = New Point(20, 16)
        headingLabel.Size = New Size(420, 22)

        categoryBox = New ComboBox()
        categoryBox.Font = New Font("Segoe UI", 11)
        categoryBox.Location = New Point(20, 48)
        categoryBox.Size = New Size(420, 28)
        categoryBox.DropDownStyle = ComboBoxStyle.DropDownList
        categoryBox.Items.Add("Tiny Start")
        categoryBox.Items.Add("Body Reset")
        categoryBox.Items.Add("Brain Break")
        categoryBox.SelectedIndex = 0

        resultLabel = New Label()
        resultLabel.Text = "Press Spin"
        resultLabel.Font = New Font("Segoe UI", 14, FontStyle.Bold)
        resultLabel.ForeColor = Color.FromArgb(40, 60, 110)
        resultLabel.Location = New Point(20, 92)
        resultLabel.Size = New Size(420, 110)
        resultLabel.TextAlign = ContentAlignment.MiddleCenter
        resultLabel.BorderStyle = BorderStyle.FixedSingle
        resultLabel.BackColor = Color.White

        spinButton = New Button()
        spinButton.Text = "Spin"
        spinButton.Font = New Font("Segoe UI", 11, FontStyle.Bold)
        spinButton.Location = New Point(20, 216)
        spinButton.Size = New Size(420, 44)
        AddHandler spinButton.Click, AddressOf SpinButton_Click

        hintLabel = New Label()
        hintLabel.Text = "Whatever it lands on, that is the one. No re-spinning."
        hintLabel.ForeColor = Color.FromArgb(130, 130, 130)
        hintLabel.Location = New Point(20, 268)
        hintLabel.Size = New Size(420, 20)
        hintLabel.TextAlign = ContentAlignment.MiddleCenter

        spinTimer = New Timer()
        spinTimer.Interval = 80
        AddHandler spinTimer.Tick, AddressOf SpinTimer_Tick

        Controls.Add(headingLabel)
        Controls.Add(categoryBox)
        Controls.Add(resultLabel)
        Controls.Add(spinButton)
        Controls.Add(hintLabel)
    End Sub

    ' Select Case turns the chosen category into the matching array
    Private Function CurrentOptions() As String()
        Select Case categoryBox.SelectedIndex
            Case 0
                Return tinyStarts
            Case 1
                Return bodyResets
            Case Else
                Return brainBreaks
        End Select
    End Function

    Private Sub SpinButton_Click(sender As Object, e As EventArgs)
        If spinTimer.Enabled Then
            Return
        End If

        spinsLeft = 14
        spinButton.Enabled = False
        categoryBox.Enabled = False
        spinTimer.Start()
    End Sub

    ' Each tick shows a different option, so the choice looks like it spins
    Private Sub SpinTimer_Tick(sender As Object, e As EventArgs)
        Dim options() As String = CurrentOptions()
        resultLabel.Text = options(picker.Next(0, options.Length))
        spinsLeft = spinsLeft - 1

        If spinsLeft <= 0 Then
            spinTimer.Stop()
            spinButton.Enabled = True
            categoryBox.Enabled = True
        End If
    End Sub

End Class

Friend Module Program

    <STAThread()>
    Friend Sub Main()
        Application.EnableVisualStyles()
        Application.Run(New SpinnerForm())
    End Sub

End Module
