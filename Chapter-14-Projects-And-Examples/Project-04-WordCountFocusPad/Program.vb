Imports System
Imports System.Drawing
Imports System.Windows.Forms

Public Class FocusPadForm
    Inherits Form

    Private pad As TextBox
    Private targetLabel As Label
    Private targetWords As NumericUpDown
    Private progressBar As ProgressBar
    Private statsLabel As Label
    Private encourageLabel As Label

    Private ReadOnly separators() As Char = {
        " "c, ControlChars.Cr, ControlChars.Lf, ControlChars.Tab
    }

    Public Sub New()
        Text = "Word-Count Focus Pad"
        ClientSize = New Size(560, 460)
        BackColor = Color.FromArgb(252, 252, 250)
        MinimumSize = New Size(420, 320)

        pad = New TextBox()
        pad.Multiline = True
        pad.ScrollBars = ScrollBars.Vertical
        pad.Font = New Font("Segoe UI", 12)
        pad.BorderStyle = BorderStyle.None
        pad.BackColor = Color.FromArgb(252, 252, 250)
        pad.Location = New Point(24, 20)
        pad.Size = New Size(512, 330)
        pad.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or
                     AnchorStyles.Left Or AnchorStyles.Right
        AddHandler pad.TextChanged, AddressOf Pad_TextChanged

        targetLabel = New Label()
        targetLabel.Text = "Today's target:"
        targetLabel.Location = New Point(24, 370)
        targetLabel.AutoSize = True
        targetLabel.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left

        targetWords = New NumericUpDown()
        targetWords.Location = New Point(130, 368)
        targetWords.Size = New Size(70, 25)
        targetWords.Minimum = 10
        targetWords.Maximum = 5000
        targetWords.Increment = 10
        targetWords.Value = 200
        targetWords.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        AddHandler targetWords.ValueChanged, AddressOf Target_Changed

        progressBar = New ProgressBar()
        progressBar.Location = New Point(24, 400)
        progressBar.Size = New Size(512, 18)
        progressBar.Minimum = 0
        progressBar.Maximum = 100
        progressBar.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left Or
                             AnchorStyles.Right

        statsLabel = New Label()
        statsLabel.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        statsLabel.ForeColor = Color.FromArgb(60, 70, 110)
        statsLabel.Location = New Point(24, 426)
        statsLabel.Size = New Size(330, 22)
        statsLabel.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left

        encourageLabel = New Label()
        encourageLabel.ForeColor = Color.FromArgb(120, 120, 120)
        encourageLabel.Location = New Point(356, 426)
        encourageLabel.Size = New Size(180, 22)
        encourageLabel.TextAlign = ContentAlignment.MiddleRight
        encourageLabel.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right

        Controls.Add(pad)
        Controls.Add(targetLabel)
        Controls.Add(targetWords)
        Controls.Add(progressBar)
        Controls.Add(statsLabel)
        Controls.Add(encourageLabel)

        Refresh_Counts()
    End Sub

    ' Split on every kind of gap, then keep only the real words
    Private Function CountWords(text As String) As Integer
        Dim pieces() As String = text.Split(separators)
        Dim total As Integer = 0

        For Each piece As String In pieces
            If piece.Trim().Length > 0 Then
                total = total + 1
            End If
        Next

        Return total
    End Function

    ' Letters only - spaces and line breaks do not count
    Private Function CountLetters(text As String) As Integer
        Dim stripped As String = text.Replace(" ", "")
        stripped = stripped.Replace(ControlChars.Cr, "")
        stripped = stripped.Replace(ControlChars.Lf, "")
        stripped = stripped.Replace(ControlChars.Tab, "")
        Return stripped.Length
    End Function

    ' Anything ending in . ! or ? counts as one sentence
    Private Function CountSentences(text As String) As Integer
        Dim total As Integer = 0

        For Each c As Char In text
            If c = "."c OrElse c = "!"c OrElse c = "?"c Then
                total = total + 1
            End If
        Next

        Return total
    End Function

    Private Sub Pad_TextChanged(sender As Object, e As EventArgs)
        Refresh_Counts()
    End Sub

    Private Sub Target_Changed(sender As Object, e As EventArgs)
        Refresh_Counts()
    End Sub

    ' One procedure owns every number on the screen
    Private Sub Refresh_Counts()
        Dim words As Integer = CountWords(pad.Text)
        Dim letters As Integer = CountLetters(pad.Text)
        Dim sentences As Integer = CountSentences(pad.Text)
        Dim target As Integer = CInt(targetWords.Value)

        statsLabel.Text = words.ToString() & " words  -  " &
                          letters.ToString() & " letters  -  " &
                          sentences.ToString() & " sentences"

        Dim percent As Integer = words * 100 \ target
        If percent > 100 Then
            percent = 100
        End If
        progressBar.Value = percent

        If words = 0 Then
            encourageLabel.Text = "Start anywhere."
        ElseIf words >= target Then
            encourageLabel.Text = "Target reached."
        Else
            encourageLabel.Text = (target - words).ToString() & " to go"
        End If
    End Sub

End Class

Friend Module Program

    <STAThread()>
    Friend Sub Main()
        Application.EnableVisualStyles()
        Application.Run(New FocusPadForm())
    End Sub

End Module
