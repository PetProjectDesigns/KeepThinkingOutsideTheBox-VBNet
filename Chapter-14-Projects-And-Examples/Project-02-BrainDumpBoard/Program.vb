Imports System
Imports System.Drawing
Imports System.Windows.Forms

Public Class BrainDumpForm
    Inherits Form

    Private headingLabel As Label
    Private entryBox As TextBox
    Private dumpButton As Button
    Private dumpList As ListBox
    Private removeButton As Button
    Private clearButton As Button
    Private countLabel As Label

    Public Sub New()
        Text = "Brain Dump Board"
        ClientSize = New Size(460, 420)
        BackColor = Color.FromArgb(252, 250, 246)
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False

        headingLabel = New Label()
        headingLabel.Text = "Get it out of your head. Sort it out later."
        headingLabel.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        headingLabel.ForeColor = Color.FromArgb(80, 80, 100)
        headingLabel.Location = New Point(20, 14)
        headingLabel.Size = New Size(420, 22)

        entryBox = New TextBox()
        entryBox.Font = New Font("Segoe UI", 11)
        entryBox.Location = New Point(20, 42)
        entryBox.Size = New Size(420, 70)
        entryBox.Multiline = True
        entryBox.ScrollBars = ScrollBars.Vertical

        dumpButton = New Button()
        dumpButton.Text = "Dump It"
        dumpButton.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        dumpButton.Location = New Point(20, 120)
        dumpButton.Size = New Size(420, 36)
        AddHandler dumpButton.Click, AddressOf DumpButton_Click

        dumpList = New ListBox()
        dumpList.Font = New Font("Segoe UI", 11)
        dumpList.Location = New Point(20, 168)
        dumpList.Size = New Size(420, 180)

        removeButton = New Button()
        removeButton.Text = "Remove Selected"
        removeButton.Location = New Point(20, 358)
        removeButton.Size = New Size(200, 34)
        AddHandler removeButton.Click, AddressOf RemoveButton_Click

        clearButton = New Button()
        clearButton.Text = "Clear The Board"
        clearButton.Location = New Point(240, 358)
        clearButton.Size = New Size(200, 34)
        AddHandler clearButton.Click, AddressOf ClearButton_Click

        countLabel = New Label()
        countLabel.Text = "Nothing dumped yet."
        countLabel.ForeColor = Color.FromArgb(130, 130, 130)
        countLabel.Location = New Point(20, 396)
        countLabel.Size = New Size(420, 20)

        Controls.Add(headingLabel)
        Controls.Add(entryBox)
        Controls.Add(dumpButton)
        Controls.Add(dumpList)
        Controls.Add(removeButton)
        Controls.Add(clearButton)
        Controls.Add(countLabel)
    End Sub

    ' Moves whatever is typed into the list, one line per thought
    Private Sub DumpButton_Click(sender As Object, e As EventArgs)
        Dim typed As String = entryBox.Text.Trim()

        If typed.Length = 0 Then
            countLabel.Text = "Type a thought first, then press Dump It."
            Return
        End If

        Dim lines() As String = typed.Split(ControlChars.Lf)

        For Each line As String In lines
            Dim thought As String = line.Trim()
            If thought.Length > 0 Then
                dumpList.Items.Add(thought)
            End If
        Next

        entryBox.Clear()
        entryBox.Focus()
        UpdateCount()
    End Sub

    Private Sub RemoveButton_Click(sender As Object, e As EventArgs)
        If dumpList.SelectedIndex < 0 Then
            countLabel.Text = "Click a thought in the list first."
            Return
        End If

        dumpList.Items.RemoveAt(dumpList.SelectedIndex)
        UpdateCount()
    End Sub

    Private Sub ClearButton_Click(sender As Object, e As EventArgs)
        dumpList.Items.Clear()
        UpdateCount()
    End Sub

    ' One place that decides what the counter line says
    Private Sub UpdateCount()
        Dim total As Integer = dumpList.Items.Count

        If total = 0 Then
            countLabel.Text = "Board is clear. Nice."
        ElseIf total = 1 Then
            countLabel.Text = "1 thought parked."
        Else
            countLabel.Text = total.ToString() & " thoughts parked."
        End If
    End Sub

End Class

Friend Module Program

    <STAThread()>
    Friend Sub Main()
        Application.EnableVisualStyles()
        Application.Run(New BrainDumpForm())
    End Sub

End Module
