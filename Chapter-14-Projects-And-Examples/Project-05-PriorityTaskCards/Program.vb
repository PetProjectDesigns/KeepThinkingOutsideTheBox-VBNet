Imports System
Imports System.Collections.Generic
Imports System.Drawing
Imports System.Windows.Forms

' The first class in this book that is not a Form.
' One TaskCard object holds everything about one task.
Public Class TaskCard

    Public Property Title As String
    Public Property Priority As Integer      ' 1 = now, 2 = soon, 3 = someday
    Public Property Minutes As Integer

    Public Sub New(title As String, priority As Integer, minutes As Integer)
        Me.Title = title
        Me.Priority = priority
        Me.Minutes = minutes
    End Sub

    ' A read-only property: worked out on demand, never stored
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

    ' Whatever this returns is what a ListBox shows for the object
    Public Overrides Function ToString() As String
        Return PriorityName.PadRight(9) & Title &
               "   (" & Minutes.ToString() & " min)"
    End Function

End Class


Public Class TaskCardsForm
    Inherits Form

    Private headingLabel As Label
    Private cardList As ListBox
    Private titleBox As TextBox
    Private priorityBox As ComboBox
    Private minutesBox As NumericUpDown
    Private addButton As Button
    Private sortButton As Button
    Private doneButton As Button
    Private summaryLabel As Label

    ' One list of objects replaces the parallel lists of earlier projects
    Private cards As New List(Of TaskCard)()

    Public Sub New()
        Text = "Priority Task Cards"
        ClientSize = New Size(560, 430)
        BackColor = Color.FromArgb(250, 250, 252)
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False

        headingLabel = New Label()
        headingLabel.Text = "Everything is not equally urgent. Say so once, here."
        headingLabel.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        headingLabel.ForeColor = Color.FromArgb(80, 80, 100)
        headingLabel.Location = New Point(20, 14)
        headingLabel.Size = New Size(520, 22)

        cardList = New ListBox()
        cardList.Font = New Font("Consolas", 11)
        cardList.Location = New Point(20, 44)
        cardList.Size = New Size(520, 220)

        titleBox = New TextBox()
        titleBox.Font = New Font("Segoe UI", 10)
        titleBox.Location = New Point(20, 280)
        titleBox.Size = New Size(240, 26)

        priorityBox = New ComboBox()
        priorityBox.DropDownStyle = ComboBoxStyle.DropDownList
        priorityBox.Location = New Point(270, 280)
        priorityBox.Size = New Size(110, 26)
        priorityBox.Items.Add("NOW")
        priorityBox.Items.Add("SOON")
        priorityBox.Items.Add("SOMEDAY")
        priorityBox.SelectedIndex = 1

        minutesBox = New NumericUpDown()
        minutesBox.Location = New Point(390, 280)
        minutesBox.Size = New Size(60, 26)
        minutesBox.Minimum = 5
        minutesBox.Maximum = 480
        minutesBox.Increment = 5
        minutesBox.Value = 15

        addButton = New Button()
        addButton.Text = "Add Card"
        addButton.Location = New Point(460, 278)
        addButton.Size = New Size(80, 30)
        AddHandler addButton.Click, AddressOf AddButton_Click

        sortButton = New Button()
        sortButton.Text = "Sort By Priority"
        sortButton.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        sortButton.Location = New Point(20, 322)
        sortButton.Size = New Size(255, 36)
        AddHandler sortButton.Click, AddressOf SortButton_Click

        doneButton = New Button()
        doneButton.Text = "Done - Remove Card"
        doneButton.Location = New Point(285, 322)
        doneButton.Size = New Size(255, 36)
        AddHandler doneButton.Click, AddressOf DoneButton_Click

        summaryLabel = New Label()
        summaryLabel.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        summaryLabel.ForeColor = Color.FromArgb(40, 60, 110)
        summaryLabel.Location = New Point(20, 372)
        summaryLabel.Size = New Size(520, 44)

        Controls.Add(headingLabel)
        Controls.Add(cardList)
        Controls.Add(titleBox)
        Controls.Add(priorityBox)
        Controls.Add(minutesBox)
        Controls.Add(addButton)
        Controls.Add(sortButton)
        Controls.Add(doneButton)
        Controls.Add(summaryLabel)

        cards.Add(New TaskCard("Reply to the landlord", 1, 10))
        cards.Add(New TaskCard("Book the dentist", 2, 15))
        cards.Add(New TaskCard("Sort the photo backlog", 3, 120))
        cards.Add(New TaskCard("Renew the car insurance", 1, 30))

        RefreshList()
    End Sub

    Private Sub AddButton_Click(sender As Object, e As EventArgs)
        Dim title As String = titleBox.Text.Trim()

        If title.Length = 0 Then
            summaryLabel.Text = "Give the card a name first."
            Return
        End If

        ' The dropdown's position happens to be one less than the priority
        Dim priority As Integer = priorityBox.SelectedIndex + 1
        cards.Add(New TaskCard(title, priority, CInt(minutesBox.Value)))

        titleBox.Clear()
        titleBox.Focus()
        RefreshList()
    End Sub

    Private Sub DoneButton_Click(sender As Object, e As EventArgs)
        If cardList.SelectedIndex < 0 Then
            summaryLabel.Text = "Pick a card first."
            Return
        End If

        cards.RemoveAt(cardList.SelectedIndex)
        RefreshList()
    End Sub

    Private Sub SortButton_Click(sender As Object, e As EventArgs)
        cards.Sort(AddressOf ByPriorityThenLength)
        RefreshList()
    End Sub

    ' Sorting rule: urgent first, and within the same urgency,
    ' the quickest job first. Negative means a comes before b.
    Private Function ByPriorityThenLength(a As TaskCard, b As TaskCard) As Integer
        If a.Priority <> b.Priority Then
            Return a.Priority.CompareTo(b.Priority)
        End If

        Return a.Minutes.CompareTo(b.Minutes)
    End Function

    ' Rebuild the visible list from the list of objects
    Private Sub RefreshList()
        cardList.Items.Clear()

        For Each card As TaskCard In cards
            cardList.Items.Add(card)
        Next

        UpdateSummary()
    End Sub

    Private Sub UpdateSummary()
        If cards.Count = 0 Then
            summaryLabel.Text = "No cards. Enjoy it while it lasts."
            Return
        End If

        Dim nowCount As Integer = 0
        Dim nowMinutes As Integer = 0
        Dim allMinutes As Integer = 0

        For Each card As TaskCard In cards
            allMinutes = allMinutes + card.Minutes
            If card.Priority = 1 Then
                nowCount = nowCount + 1
                nowMinutes = nowMinutes + card.Minutes
            End If
        Next

        summaryLabel.Text =
            cards.Count.ToString() & " cards, " &
            allMinutes.ToString() & " minutes in total." &
            ControlChars.CrLf &
            nowCount.ToString() & " marked NOW - that is " &
            nowMinutes.ToString() & " minutes of actually urgent."
    End Sub

End Class

Friend Module Program

    <STAThread()>
    Friend Sub Main()
        Application.EnableVisualStyles()
        Application.Run(New TaskCardsForm())
    End Sub

End Module
