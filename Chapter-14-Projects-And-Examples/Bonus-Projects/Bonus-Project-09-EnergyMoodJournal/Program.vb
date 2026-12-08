Imports System
Imports System.Collections.Generic
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.IO
Imports System.Windows.Forms

' One day's reading. Energy and Mood are 1 to 5.
Public Class MoodEntry

    Public Property Day As Date
    Public Property Energy As Integer
    Public Property Mood As Integer
    Public Property Note As String

    Public Sub New(day As Date, energy As Integer, mood As Integer,
                   note As String)
        Me.Day = day
        Me.Energy = energy
        Me.Mood = mood
        Me.Note = note
    End Sub

    Public Overrides Function ToString() As String
        Return Day.ToString("yyyy-MM-dd") & "   E" & Energy.ToString() &
               "  M" & Mood.ToString() & "   " & Note
    End Function

    Public Function ToCsvLine() As String
        Return Day.ToString("yyyy-MM-dd") & "," & Energy.ToString() & "," &
               Mood.ToString() & "," & Note.Replace(",", ";")
    End Function

End Class


' A Panel that draws into an off-screen buffer first, so the
' chart does not flicker when the window is resized.
Public Class ChartPanel
    Inherits Panel

    Public Sub New()
        DoubleBuffered = True
        ResizeRedraw = True
    End Sub

End Class


Public Class JournalForm
    Inherits Form

    Private headingLabel As Label
    Private entryList As ListBox
    Private energyBox As NumericUpDown
    Private moodBox As NumericUpDown
    Private noteBox As TextBox
    Private addButton As Button
    Private removeButton As Button
    Private chart As ChartPanel
    Private summaryLabel As Label
    Private statusLabel As Label

    Private entries As New List(Of MoodEntry)()

    Private savePath As String = Path.Combine(
        Application.UserAppDataPath, "mood-journal.csv")

    Private ReadOnly energyColour As Color = Color.FromArgb(220, 140, 60)
    Private ReadOnly moodColour As Color = Color.FromArgb(70, 130, 200)

    Public Sub New()
        Text = "Energy And Mood Journal"
        ClientSize = New Size(660, 620)
        BackColor = Color.FromArgb(251, 251, 253)
        MinimumSize = New Size(560, 540)

        headingLabel = New Label()
        headingLabel.Text = "Two numbers a day. The pattern shows up in a fortnight."
        headingLabel.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        headingLabel.ForeColor = Color.FromArgb(80, 80, 100)
        headingLabel.Location = New Point(20, 14)
        headingLabel.Size = New Size(620, 22)

        chart = New ChartPanel()
        chart.Location = New Point(20, 44)
        chart.Size = New Size(620, 210)
        chart.BackColor = Color.White
        chart.BorderStyle = BorderStyle.FixedSingle
        chart.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or
                       AnchorStyles.Right
        AddHandler chart.Paint, AddressOf Chart_Paint

        entryList = New ListBox()
        entryList.Font = New Font("Consolas", 10)
        entryList.Location = New Point(20, 268)
        entryList.Size = New Size(620, 190)
        entryList.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or
                           AnchorStyles.Left Or AnchorStyles.Right

        Dim energyLabel As New Label()
        energyLabel.Text = "Energy 1-5"
        energyLabel.Location = New Point(20, 472)
        energyLabel.AutoSize = True
        energyLabel.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left

        energyBox = New NumericUpDown()
        energyBox.Location = New Point(20, 492)
        energyBox.Size = New Size(60, 26)
        energyBox.Minimum = 1
        energyBox.Maximum = 5
        energyBox.Value = 3
        energyBox.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left

        Dim moodLabel As New Label()
        moodLabel.Text = "Mood 1-5"
        moodLabel.Location = New Point(92, 472)
        moodLabel.AutoSize = True
        moodLabel.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left

        moodBox = New NumericUpDown()
        moodBox.Location = New Point(92, 492)
        moodBox.Size = New Size(60, 26)
        moodBox.Minimum = 1
        moodBox.Maximum = 5
        moodBox.Value = 3
        moodBox.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left

        Dim noteLabel As New Label()
        noteLabel.Text = "One line about today"
        noteLabel.Location = New Point(164, 472)
        noteLabel.AutoSize = True
        noteLabel.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left

        noteBox = New TextBox()
        noteBox.Location = New Point(164, 492)
        noteBox.Size = New Size(340, 26)
        noteBox.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left Or
                         AnchorStyles.Right

        addButton = New Button()
        addButton.Text = "Log Today"
        addButton.Font = New Font("Segoe UI", 9, FontStyle.Bold)
        addButton.Location = New Point(516, 490)
        addButton.Size = New Size(124, 30)
        addButton.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        AddHandler addButton.Click, AddressOf AddButton_Click

        removeButton = New Button()
        removeButton.Text = "Remove Selected"
        removeButton.Location = New Point(20, 532)
        removeButton.Size = New Size(170, 30)
        removeButton.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        AddHandler removeButton.Click, AddressOf RemoveButton_Click

        summaryLabel = New Label()
        summaryLabel.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        summaryLabel.ForeColor = Color.FromArgb(40, 60, 110)
        summaryLabel.Location = New Point(204, 536)
        summaryLabel.Size = New Size(436, 24)
        summaryLabel.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left Or
                              AnchorStyles.Right

        statusLabel = New Label()
        statusLabel.ForeColor = Color.FromArgb(130, 130, 130)
        statusLabel.Location = New Point(20, 574)
        statusLabel.Size = New Size(620, 36)
        statusLabel.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left Or
                             AnchorStyles.Right

        Controls.Add(headingLabel)
        Controls.Add(chart)
        Controls.Add(entryList)
        Controls.Add(energyLabel)
        Controls.Add(energyBox)
        Controls.Add(moodLabel)
        Controls.Add(moodBox)
        Controls.Add(noteLabel)
        Controls.Add(noteBox)
        Controls.Add(addButton)
        Controls.Add(removeButton)
        Controls.Add(summaryLabel)
        Controls.Add(statusLabel)

        AddHandler FormClosing, AddressOf Form_Closing

        Load_Journal()
    End Sub

    Private Sub AddButton_Click(sender As Object, e As EventArgs)
        entries.Add(New MoodEntry(Date.Today, CInt(energyBox.Value),
                                  CInt(moodBox.Value), noteBox.Text.Trim()))
        noteBox.Clear()
        Save_Journal()
        RefreshAll()
    End Sub

    Private Sub RemoveButton_Click(sender As Object, e As EventArgs)
        If entryList.SelectedIndex < 0 Then
            statusLabel.Text = "Pick a row first."
            Return
        End If

        entries.RemoveAt(entryList.SelectedIndex)
        Save_Journal()
        RefreshAll()
    End Sub

    Private Sub RefreshAll()
        entryList.Items.Clear()

        For Each item As MoodEntry In entries
            entryList.Items.Add(item)
        Next

        UpdateSummary()
        ' The chart is drawn from entries, so it must be told to redraw
        chart.Invalidate()
    End Sub

    Private Function AverageEnergy() As Double
        If entries.Count = 0 Then
            Return 0
        End If

        Dim total As Double = 0
        For Each item As MoodEntry In entries
            total = total + item.Energy
        Next
        Return total / entries.Count
    End Function

    Private Function AverageMood() As Double
        If entries.Count = 0 Then
            Return 0
        End If

        Dim total As Double = 0
        For Each item As MoodEntry In entries
            total = total + item.Mood
        Next
        Return total / entries.Count
    End Function

    Private Sub UpdateSummary()
        If entries.Count = 0 Then
            summaryLabel.Text = "No entries yet."
            Return
        End If

        summaryLabel.Text = entries.Count.ToString() & " days  -  average energy " &
                            AverageEnergy().ToString("0.0") &
                            ", average mood " & AverageMood().ToString("0.0")
    End Sub

    ' ---- the chart, drawn entirely by hand ----

    Private Sub Chart_Paint(sender As Object, e As PaintEventArgs)
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias

        Dim left As Integer = 34
        Dim top As Integer = 14
        Dim right As Integer = chart.Width - 14
        Dim bottom As Integer = chart.Height - 24

        ' The five horizontal guide lines, one per score
        Using grid As New Pen(Color.FromArgb(232, 232, 238), 1)
            Using text As New SolidBrush(Color.FromArgb(150, 150, 160))
                Using font As New Font("Segoe UI", 8)
                    For score As Integer = 1 To 5
                        Dim y As Integer = ScoreToY(score, top, bottom)
                        g.DrawLine(grid, left, y, right, y)
                        g.DrawString(score.ToString(), font, text, 14, y - 7)
                    Next
                End Using
            End Using
        End Using

        If entries.Count = 0 Then
            Using font As New Font("Segoe UI", 10)
                Using text As New SolidBrush(Color.FromArgb(160, 160, 170))
                    g.DrawString("Log a day to start the chart.", font, text,
                                 left + 12, (top + bottom) \ 2 - 10)
                End Using
            End Using
            Return
        End If

        DrawSeries(g, left, top, right, bottom, True, energyColour)
        DrawSeries(g, left, top, right, bottom, False, moodColour)
        DrawKey(g, left, bottom)
    End Sub

    ' Score 1 sits at the bottom, 5 at the top - so the maths
    ' has to be flipped, because y grows downward on screen.
    Private Function ScoreToY(score As Integer, top As Integer,
                              bottom As Integer) As Integer
        Dim span As Integer = bottom - top
        Return bottom - CInt(span * (score - 1) / 4.0)
    End Function

    Private Function IndexToX(index As Integer, left As Integer,
                              right As Integer) As Integer
        If entries.Count = 1 Then
            Return (left + right) \ 2
        End If

        Dim span As Integer = right - left
        Return left + CInt(span * index / (entries.Count - 1.0))
    End Function

    Private Sub DrawSeries(g As Graphics, left As Integer, top As Integer,
                           right As Integer, bottom As Integer,
                           useEnergy As Boolean, colour As Color)
        Using linePen As New Pen(colour, 2)
            Using dot As New SolidBrush(colour)
                Dim lastX As Integer = 0
                Dim lastY As Integer = 0

                For i As Integer = 0 To entries.Count - 1
                    Dim score As Integer

                    If useEnergy Then
                        score = entries(i).Energy
                    Else
                        score = entries(i).Mood
                    End If

                    Dim x As Integer = IndexToX(i, left, right)
                    Dim y As Integer = ScoreToY(score, top, bottom)

                    If i > 0 Then
                        g.DrawLine(linePen, lastX, lastY, x, y)
                    End If

                    g.FillEllipse(dot, x - 4, y - 4, 8, 8)
                    lastX = x
                    lastY = y
                Next
            End Using
        End Using
    End Sub

    Private Sub DrawKey(g As Graphics, left As Integer, bottom As Integer)
        Using font As New Font("Segoe UI", 8)
            Using energyBrush As New SolidBrush(energyColour)
                g.FillRectangle(energyBrush, left, bottom + 8, 10, 10)
                g.DrawString("Energy", font, energyBrush, left + 14, bottom + 6)
            End Using
            Using moodBrush As New SolidBrush(moodColour)
                g.FillRectangle(moodBrush, left + 76, bottom + 8, 10, 10)
                g.DrawString("Mood", font, moodBrush, left + 90, bottom + 6)
            End Using
        End Using
    End Sub

    ' ---- the file ----

    Private Sub Save_Journal()
        Dim writer As StreamWriter = Nothing

        Try
            writer = New StreamWriter(savePath, False)

            For Each item As MoodEntry In entries
                writer.WriteLine(item.ToCsvLine())
            Next

            statusLabel.Text = "Saved to " & savePath
        Catch ex As IOException
            statusLabel.Text = "Could not save: " & ex.Message
        Finally
            If writer IsNot Nothing Then
                writer.Close()
            End If
        End Try
    End Sub

    Private Sub Load_Journal()
        If Not File.Exists(savePath) Then
            statusLabel.Text = "New journal. It will be saved to " & savePath
            RefreshAll()
            Return
        End If

        Dim reader As StreamReader = Nothing

        Try
            reader = New StreamReader(savePath)

            While reader.Peek() >= 0
                ParseLine(reader.ReadLine())
            End While

            statusLabel.Text = "Loaded " & entries.Count.ToString() & " days."
        Catch ex As IOException
            statusLabel.Text = "Could not read the journal: " & ex.Message
        Finally
            If reader IsNot Nothing Then
                reader.Close()
            End If
        End Try

        RefreshAll()
    End Sub

    Private Function ParseLine(line As String) As Boolean
        If line Is Nothing OrElse line.Trim().Length = 0 Then
            Return False
        End If

        Dim parts() As String = line.Split(","c)

        If parts.Length < 3 Then
            Return False
        End If

        Dim day As Date
        Dim energy As Integer
        Dim mood As Integer

        If Not Date.TryParse(parts(0), day) Then
            Return False
        End If
        If Not Integer.TryParse(parts(1), energy) Then
            Return False
        End If
        If Not Integer.TryParse(parts(2), mood) Then
            Return False
        End If

        Dim note As String = ""
        If parts.Length >= 4 Then
            note = parts(3)
        End If

        entries.Add(New MoodEntry(day, energy, mood, note))
        Return True
    End Function

    Private Sub Form_Closing(sender As Object, e As FormClosingEventArgs)
        Save_Journal()
    End Sub

End Class

Friend Module Program

    <STAThread()>
    Friend Sub Main()
        Application.EnableVisualStyles()
        Application.Run(New JournalForm())
    End Sub

End Module
