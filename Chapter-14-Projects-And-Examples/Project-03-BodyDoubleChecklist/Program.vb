Imports System
Imports System.Drawing
Imports System.Windows.Forms

Public Class ChecklistForm
    Inherits Form

    Private headingLabel As Label
    Private stepList As CheckedListBox
    Private newStepBox As TextBox
    Private addButton As Button
    Private progressBar As ProgressBar
    Private percentLabel As Label
    Private resetButton As Button
    Private removeButton As Button

    Public Sub New()
        Text = "Body-Double Checklist"
        ClientSize = New Size(460, 430)
        BackColor = Color.FromArgb(250, 250, 252)
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False

        headingLabel = New Label()
        headingLabel.Text = "One step at a time. Tick as you go."
        headingLabel.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        headingLabel.ForeColor = Color.FromArgb(80, 80, 100)
        headingLabel.Location = New Point(20, 14)
        headingLabel.Size = New Size(420, 22)

        stepList = New CheckedListBox()
        stepList.Font = New Font("Segoe UI", 11)
        stepList.Location = New Point(20, 44)
        stepList.Size = New Size(420, 210)
        stepList.CheckOnClick = True
        stepList.Items.Add("Clear the desk surface")
        stepList.Items.Add("Open the one file that matters")
        stepList.Items.Add("Put the phone in another room")
        stepList.Items.Add("Fill a glass of water")
        stepList.Items.Add("Set a timer for 20 minutes")
        stepList.Items.Add("Start badly, on purpose")
        AddHandler stepList.ItemCheck, AddressOf StepList_ItemCheck

        newStepBox = New TextBox()
        newStepBox.Font = New Font("Segoe UI", 10)
        newStepBox.Location = New Point(20, 264)
        newStepBox.Size = New Size(300, 26)

        addButton = New Button()
        addButton.Text = "Add Step"
        addButton.Location = New Point(330, 262)
        addButton.Size = New Size(110, 30)
        AddHandler addButton.Click, AddressOf AddButton_Click

        progressBar = New ProgressBar()
        progressBar.Location = New Point(20, 306)
        progressBar.Size = New Size(420, 24)
        progressBar.Minimum = 0
        progressBar.Maximum = 100

        percentLabel = New Label()
        percentLabel.Font = New Font("Segoe UI", 11, FontStyle.Bold)
        percentLabel.ForeColor = Color.FromArgb(40, 60, 110)
        percentLabel.Location = New Point(20, 338)
        percentLabel.Size = New Size(420, 26)
        percentLabel.TextAlign = ContentAlignment.MiddleCenter

        removeButton = New Button()
        removeButton.Text = "Remove Selected"
        removeButton.Location = New Point(20, 374)
        removeButton.Size = New Size(200, 34)
        AddHandler removeButton.Click, AddressOf RemoveButton_Click

        resetButton = New Button()
        resetButton.Text = "Untick Everything"
        resetButton.Location = New Point(240, 374)
        resetButton.Size = New Size(200, 34)
        AddHandler resetButton.Click, AddressOf ResetButton_Click

        Controls.Add(headingLabel)
        Controls.Add(stepList)
        Controls.Add(newStepBox)
        Controls.Add(addButton)
        Controls.Add(progressBar)
        Controls.Add(percentLabel)
        Controls.Add(removeButton)
        Controls.Add(resetButton)

        UpdateProgress(stepList.CheckedItems.Count)
    End Sub

    ' ItemCheck fires BEFORE the tick is applied, so we work out
    ' what the count is ABOUT to become rather than reading it now.
    Private Sub StepList_ItemCheck(sender As Object, e As ItemCheckEventArgs)
        Dim ticked As Integer = stepList.CheckedItems.Count

        If e.NewValue = CheckState.Checked Then
            ticked = ticked + 1
        Else
            ticked = ticked - 1
        End If

        UpdateProgress(ticked)
    End Sub

    Private Sub AddButton_Click(sender As Object, e As EventArgs)
        Dim newStep As String = newStepBox.Text.Trim()

        If newStep.Length = 0 Then
            percentLabel.Text = "Type a step first."
            Return
        End If

        stepList.Items.Add(newStep)
        newStepBox.Clear()
        newStepBox.Focus()
        UpdateProgress(stepList.CheckedItems.Count)
    End Sub

    Private Sub RemoveButton_Click(sender As Object, e As EventArgs)
        If stepList.SelectedIndex < 0 Then
            percentLabel.Text = "Click a step first."
            Return
        End If

        stepList.Items.RemoveAt(stepList.SelectedIndex)
        UpdateProgress(stepList.CheckedItems.Count)
    End Sub

    Private Sub ResetButton_Click(sender As Object, e As EventArgs)
        For i As Integer = 0 To stepList.Items.Count - 1
            stepList.SetItemChecked(i, False)
        Next

        UpdateProgress(0)
    End Sub

    ' The one place that turns "how many ticked" into a bar and a caption
    Private Sub UpdateProgress(ticked As Integer)
        Dim total As Integer = stepList.Items.Count

        If total = 0 Then
            progressBar.Value = 0
            percentLabel.Text = "Add a step to get going."
            Return
        End If

        Dim percent As Integer = ticked * 100 \ total
        progressBar.Value = percent
        percentLabel.Text = ticked.ToString() & " of " & total.ToString() &
                            " done  -  " & percent.ToString() & "%"

        If ticked = total Then
            percentLabel.Text = "All done. That was the whole list."
        End If
    End Sub

End Class

Friend Module Program

    <STAThread()>
    Friend Sub Main()
        Application.EnableVisualStyles()
        Application.Run(New ChecklistForm())
    End Sub

End Module
