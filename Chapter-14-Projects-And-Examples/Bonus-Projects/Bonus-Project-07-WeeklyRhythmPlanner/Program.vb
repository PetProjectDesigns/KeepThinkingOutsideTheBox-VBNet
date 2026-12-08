Imports System
Imports System.ComponentModel
Imports System.Drawing
Imports System.Windows.Forms

' One block of time in the week. Every PUBLIC PROPERTY here
' becomes a column in the grid, in this order.
Public Class PlannerEntry

    Public Property Day As String
    Public Property Slot As String
    Public Property Activity As String
    Public Property Energy As String

    Public Sub New(day As String, slot As String, activity As String,
                   energy As String)
        Me.Day = day
        Me.Slot = slot
        Me.Activity = activity
        Me.Energy = energy
    End Sub

End Class


Public Class PlannerForm
    Inherits Form

    Private headingLabel As Label
    Private grid As DataGridView
    Private dayBox As ComboBox
    Private slotBox As ComboBox
    Private activityBox As TextBox
    Private energyBox As ComboBox
    Private addButton As Button
    Private removeButton As Button
    Private todayButton As Button
    Private summaryLabel As Label

    ' A BindingList tells the grid when it changes. A plain
    ' List(Of T) would not, and the grid would never update.
    Private entries As New BindingList(Of PlannerEntry)()

    Private ReadOnly dayNames() As String = {
        "Monday", "Tuesday", "Wednesday", "Thursday",
        "Friday", "Saturday", "Sunday"
    }

    Public Sub New()
        Text = "Weekly Rhythm Planner"
        ClientSize = New Size(720, 480)
        BackColor = Color.FromArgb(250, 250, 252)
        MinimumSize = New Size(600, 400)

        headingLabel = New Label()
        headingLabel.Text = "Plan the shape of the week, not every minute of it."
        headingLabel.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        headingLabel.ForeColor = Color.FromArgb(80, 80, 100)
        headingLabel.Location = New Point(20, 14)
        headingLabel.Size = New Size(680, 22)

        grid = New DataGridView()
        grid.Location = New Point(20, 44)
        grid.Size = New Size(680, 280)
        grid.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or
                      AnchorStyles.Left Or AnchorStyles.Right
        grid.AllowUserToAddRows = False
        grid.AllowUserToDeleteRows = False
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        grid.MultiSelect = False
        grid.RowHeadersVisible = False
        grid.BackgroundColor = Color.White
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        grid.DataSource = entries

        Dim dayLabel As New Label()
        dayLabel.Text = "Day"
        dayLabel.Location = New Point(20, 340)
        dayLabel.AutoSize = True
        dayLabel.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left

        dayBox = New ComboBox()
        dayBox.DropDownStyle = ComboBoxStyle.DropDownList
        dayBox.Location = New Point(20, 360)
        dayBox.Size = New Size(120, 26)
        dayBox.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        For Each d As String In dayNames
            dayBox.Items.Add(d)
        Next

        Dim slotLabel As New Label()
        slotLabel.Text = "When"
        slotLabel.Location = New Point(152, 340)
        slotLabel.AutoSize = True
        slotLabel.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left

        slotBox = New ComboBox()
        slotBox.DropDownStyle = ComboBoxStyle.DropDownList
        slotBox.Location = New Point(152, 360)
        slotBox.Size = New Size(110, 26)
        slotBox.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        slotBox.Items.Add("Morning")
        slotBox.Items.Add("Midday")
        slotBox.Items.Add("Afternoon")
        slotBox.Items.Add("Evening")
        slotBox.SelectedIndex = 0

        Dim activityLabel As New Label()
        activityLabel.Text = "Activity"
        activityLabel.Location = New Point(274, 340)
        activityLabel.AutoSize = True
        activityLabel.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left

        activityBox = New TextBox()
        activityBox.Location = New Point(274, 360)
        activityBox.Size = New Size(230, 26)
        activityBox.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left

        Dim energyLabel As New Label()
        energyLabel.Text = "Energy"
        energyLabel.Location = New Point(516, 340)
        energyLabel.AutoSize = True
        energyLabel.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left

        energyBox = New ComboBox()
        energyBox.DropDownStyle = ComboBoxStyle.DropDownList
        energyBox.Location = New Point(516, 360)
        energyBox.Size = New Size(100, 26)
        energyBox.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        energyBox.Items.Add("High")
        energyBox.Items.Add("Medium")
        energyBox.Items.Add("Low")
        energyBox.SelectedIndex = 1

        addButton = New Button()
        addButton.Text = "Add"
        addButton.Location = New Point(626, 358)
        addButton.Size = New Size(74, 30)
        addButton.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        AddHandler addButton.Click, AddressOf AddButton_Click

        todayButton = New Button()
        todayButton.Text = "Jump To Today"
        todayButton.Location = New Point(20, 400)
        todayButton.Size = New Size(160, 32)
        todayButton.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        AddHandler todayButton.Click, AddressOf TodayButton_Click

        removeButton = New Button()
        removeButton.Text = "Remove Selected Row"
        removeButton.Location = New Point(192, 400)
        removeButton.Size = New Size(180, 32)
        removeButton.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        AddHandler removeButton.Click, AddressOf RemoveButton_Click

        summaryLabel = New Label()
        summaryLabel.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        summaryLabel.ForeColor = Color.FromArgb(40, 60, 110)
        summaryLabel.Location = New Point(20, 442)
        summaryLabel.Size = New Size(680, 24)
        summaryLabel.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left Or
                              AnchorStyles.Right

        Controls.Add(headingLabel)
        Controls.Add(grid)
        Controls.Add(dayLabel)
        Controls.Add(dayBox)
        Controls.Add(slotLabel)
        Controls.Add(slotBox)
        Controls.Add(activityLabel)
        Controls.Add(activityBox)
        Controls.Add(energyLabel)
        Controls.Add(energyBox)
        Controls.Add(addButton)
        Controls.Add(todayButton)
        Controls.Add(removeButton)
        Controls.Add(summaryLabel)

        entries.Add(New PlannerEntry("Monday", "Morning",
                                     "Hardest thing first", "High"))
        entries.Add(New PlannerEntry("Monday", "Afternoon",
                                     "Admin and email", "Low"))
        entries.Add(New PlannerEntry("Wednesday", "Morning",
                                     "Deep work block", "High"))
        entries.Add(New PlannerEntry("Friday", "Afternoon",
                                     "Tidy up and plan next week", "Medium"))

        SelectToday()
        UpdateSummary()
    End Sub

    ' Date.Today.DayOfWeek counts Sunday as 0, but our list starts
    ' on Monday, so the numbers have to be shuffled round.
    Private Function TodayIndex() As Integer
        Dim today As DayOfWeek = Date.Today.DayOfWeek

        If today = DayOfWeek.Sunday Then
            Return 6
        End If

        Return CInt(today) - 1
    End Function

    Private Sub SelectToday()
        dayBox.SelectedIndex = TodayIndex()
    End Sub

    Private Sub TodayButton_Click(sender As Object, e As EventArgs)
        SelectToday()
        summaryLabel.Text = "Jumped to " & dayNames(TodayIndex()) & "."
    End Sub

    Private Sub AddButton_Click(sender As Object, e As EventArgs)
        Dim activity As String = activityBox.Text.Trim()

        If activity.Length = 0 Then
            summaryLabel.Text = "Type an activity first."
            Return
        End If

        entries.Add(New PlannerEntry(CStr(dayBox.SelectedItem),
                                     CStr(slotBox.SelectedItem),
                                     activity,
                                     CStr(energyBox.SelectedItem)))
        activityBox.Clear()
        activityBox.Focus()
        UpdateSummary()
    End Sub

    Private Sub RemoveButton_Click(sender As Object, e As EventArgs)
        If grid.CurrentRow Is Nothing Then
            summaryLabel.Text = "Click a row first."
            Return
        End If

        Dim index As Integer = grid.CurrentRow.Index

        If index < 0 OrElse index >= entries.Count Then
            summaryLabel.Text = "Click a row first."
            Return
        End If

        entries.RemoveAt(index)
        UpdateSummary()
    End Sub

    Private Sub UpdateSummary()
        If entries.Count = 0 Then
            summaryLabel.Text = "Empty week. Add one block to start."
            Return
        End If

        Dim highCount As Integer = 0
        Dim daysUsed As Integer = 0

        For Each name As String In dayNames
            Dim used As Boolean = False

            For Each entry As PlannerEntry In entries
                If entry.Day = name Then
                    used = True
                End If
            Next

            If used Then
                daysUsed = daysUsed + 1
            End If
        Next

        For Each entry As PlannerEntry In entries
            If entry.Energy = "High" Then
                highCount = highCount + 1
            End If
        Next

        summaryLabel.Text = entries.Count.ToString() & " blocks across " &
                            daysUsed.ToString() & " days  -  " &
                            highCount.ToString() & " need high energy."
    End Sub

End Class

Friend Module Program

    <STAThread()>
    Friend Sub Main()
        Application.EnableVisualStyles()
        Application.Run(New PlannerForm())
    End Sub

End Module
