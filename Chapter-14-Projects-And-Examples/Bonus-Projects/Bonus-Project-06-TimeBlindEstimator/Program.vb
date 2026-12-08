Imports System
Imports System.Collections.Generic
Imports System.Drawing
Imports System.Windows.Forms

' One finished job: what you guessed, and what it really took.
Public Class Estimate

    Public Property TaskName As String
    Public Property GuessMinutes As Integer
    Public Property ActualMinutes As Integer

    Public Sub New(taskName As String, guessMinutes As Integer,
                   actualMinutes As Integer)
        Me.TaskName = taskName
        Me.GuessMinutes = guessMinutes
        Me.ActualMinutes = actualMinutes
    End Sub

    ' How many times longer it took than you thought.
    ' Double, not Integer - 1.5 is the whole point.
    Public ReadOnly Property Factor As Double
        Get
            If GuessMinutes = 0 Then
                Return 0
            End If
            Return ActualMinutes / GuessMinutes
        End Get
    End Property

    Public Overrides Function ToString() As String
        Return TaskName & "   guessed " & GuessMinutes.ToString() &
               ", took " & ActualMinutes.ToString() &
               "   (x" & Factor.ToString("0.0") & ")"
    End Function

End Class


Public Class EstimatorForm
    Inherits Form

    Private headingLabel As Label
    Private historyList As ListBox
    Private nameBox As TextBox
    Private guessBox As NumericUpDown
    Private actualBox As NumericUpDown
    Private recordButton As Button
    Private removeButton As Button
    Private factorLabel As Label
    Private planLabel As Label
    Private planGuess As NumericUpDown
    Private planResult As Label

    Private history As New List(Of Estimate)()

    Public Sub New()
        Text = "Time-Blind Estimator"
        ClientSize = New Size(580, 470)
        BackColor = Color.FromArgb(250, 250, 252)
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False

        headingLabel = New Label()
        headingLabel.Text = "You are not bad at time. You are consistent about it."
        headingLabel.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        headingLabel.ForeColor = Color.FromArgb(80, 80, 100)
        headingLabel.Location = New Point(20, 14)
        headingLabel.Size = New Size(540, 22)

        historyList = New ListBox()
        historyList.Font = New Font("Consolas", 10)
        historyList.Location = New Point(20, 44)
        historyList.Size = New Size(540, 190)

        Dim nameLabel As New Label()
        nameLabel.Text = "Task"
        nameLabel.Location = New Point(20, 248)
        nameLabel.AutoSize = True

        nameBox = New TextBox()
        nameBox.Location = New Point(20, 268)
        nameBox.Size = New Size(250, 26)

        Dim guessLabel As New Label()
        guessLabel.Text = "You guessed"
        guessLabel.Location = New Point(282, 248)
        guessLabel.AutoSize = True

        guessBox = New NumericUpDown()
        guessBox.Location = New Point(282, 268)
        guessBox.Size = New Size(70, 26)
        guessBox.Minimum = 1
        guessBox.Maximum = 1440
        guessBox.Value = 30

        Dim actualLabel As New Label()
        actualLabel.Text = "It really took"
        actualLabel.Location = New Point(364, 248)
        actualLabel.AutoSize = True

        actualBox = New NumericUpDown()
        actualBox.Location = New Point(364, 268)
        actualBox.Size = New Size(70, 26)
        actualBox.Minimum = 1
        actualBox.Maximum = 1440
        actualBox.Value = 45

        recordButton = New Button()
        recordButton.Text = "Record"
        recordButton.Location = New Point(446, 266)
        recordButton.Size = New Size(114, 30)
        AddHandler recordButton.Click, AddressOf RecordButton_Click

        removeButton = New Button()
        removeButton.Text = "Remove Selected"
        removeButton.Location = New Point(20, 306)
        removeButton.Size = New Size(160, 30)
        AddHandler removeButton.Click, AddressOf RemoveButton_Click

        factorLabel = New Label()
        factorLabel.Font = New Font("Segoe UI", 11, FontStyle.Bold)
        factorLabel.ForeColor = Color.FromArgb(40, 60, 110)
        factorLabel.Location = New Point(20, 350)
        factorLabel.Size = New Size(540, 26)

        planLabel = New Label()
        planLabel.Text = "So if you think the next job is"
        planLabel.Location = New Point(20, 392)
        planLabel.AutoSize = True

        planGuess = New NumericUpDown()
        planGuess.Location = New Point(210, 390)
        planGuess.Size = New Size(70, 26)
        planGuess.Minimum = 1
        planGuess.Maximum = 1440
        planGuess.Value = 60
        AddHandler planGuess.ValueChanged, AddressOf PlanGuess_Changed

        planResult = New Label()
        planResult.Font = New Font("Segoe UI", 12, FontStyle.Bold)
        planResult.ForeColor = Color.FromArgb(150, 70, 40)
        planResult.Location = New Point(20, 424)
        planResult.Size = New Size(540, 30)

        Controls.Add(headingLabel)
        Controls.Add(historyList)
        Controls.Add(nameLabel)
        Controls.Add(nameBox)
        Controls.Add(guessLabel)
        Controls.Add(guessBox)
        Controls.Add(actualLabel)
        Controls.Add(actualBox)
        Controls.Add(recordButton)
        Controls.Add(removeButton)
        Controls.Add(factorLabel)
        Controls.Add(planLabel)
        Controls.Add(planGuess)
        Controls.Add(planResult)

        history.Add(New Estimate("Answer three emails", 15, 40))
        history.Add(New Estimate("Tidy the desk", 10, 25))
        history.Add(New Estimate("Write the report", 60, 105))

        RefreshList()
    End Sub

    ' Your personal multiplier: the average of every job's factor
    Private Function PersonalFactor() As Double
        If history.Count = 0 Then
            Return 1.0
        End If

        Dim total As Double = 0

        For Each item As Estimate In history
            total = total + item.Factor
        Next

        Return total / history.Count
    End Function

    Private Sub RecordButton_Click(sender As Object, e As EventArgs)
        Dim name As String = nameBox.Text.Trim()

        If name.Length = 0 Then
            factorLabel.Text = "Name the task first."
            Return
        End If

        history.Add(New Estimate(name, CInt(guessBox.Value),
                                 CInt(actualBox.Value)))
        nameBox.Clear()
        nameBox.Focus()
        RefreshList()
    End Sub

    Private Sub RemoveButton_Click(sender As Object, e As EventArgs)
        If historyList.SelectedIndex < 0 Then
            factorLabel.Text = "Pick a row first."
            Return
        End If

        history.RemoveAt(historyList.SelectedIndex)
        RefreshList()
    End Sub

    Private Sub PlanGuess_Changed(sender As Object, e As EventArgs)
        UpdatePlan()
    End Sub

    Private Sub RefreshList()
        historyList.Items.Clear()

        For Each item As Estimate In history
            historyList.Items.Add(item)
        Next

        If history.Count = 0 Then
            factorLabel.Text = "No history yet. Record a job you have finished."
        Else
            factorLabel.Text = "Across " & history.Count.ToString() &
                               " jobs, things take you about " &
                               PersonalFactor().ToString("0.00") &
                               " times your guess."
        End If

        UpdatePlan()
    End Sub

    Private Sub UpdatePlan()
        Dim guess As Integer = CInt(planGuess.Value)
        Dim realistic As Double = guess * PersonalFactor()

        planResult.Text = "...budget " & CInt(Math.Round(realistic)).ToString() &
                          " minutes for it."
    End Sub

End Class

Friend Module Program

    <STAThread()>
    Friend Sub Main()
        Application.EnableVisualStyles()
        Application.Run(New EstimatorForm())
    End Sub

End Module
