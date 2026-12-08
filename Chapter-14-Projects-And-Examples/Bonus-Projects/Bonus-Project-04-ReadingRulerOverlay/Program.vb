Imports System
Imports System.Drawing
Imports System.Windows.Forms

Public Class RulerForm
    Inherits Form

    Private hintLabel As Label

    ' Everything the overlay needs to remember
    Private dragging As Boolean
    Private grabX As Integer
    Private grabY As Integer
    Private colourIndex As Integer

    Private ReadOnly bandColours() As Color = {
        Color.FromArgb(255, 235, 120),
        Color.FromArgb(150, 215, 255),
        Color.FromArgb(180, 255, 180),
        Color.FromArgb(255, 180, 210)
    }

    Private Const MinHeight As Integer = 24
    Private Const MaxHeight As Integer = 220

    Public Sub New()
        ' No title bar, no borders, always on top, see-through
        FormBorderStyle = FormBorderStyle.None
        StartPosition = FormStartPosition.Manual
        Location = New Point(200, 300)
        Size = New Size(900, 60)
        TopMost = True
        Opacity = 0.42
        ShowInTaskbar = False
        BackColor = bandColours(0)

        ' KeyPreview lets the form see keys before its controls do
        KeyPreview = True

        hintLabel = New Label()
        hintLabel.Text = "Drag to move  -  Up/Down to resize  -  Space for colour  -  Esc to close"
        hintLabel.Font = New Font("Segoe UI", 9)
        hintLabel.ForeColor = Color.FromArgb(60, 60, 60)
        hintLabel.Location = New Point(12, 6)
        hintLabel.AutoSize = True
        Controls.Add(hintLabel)

        ' The label must pass its mouse events up, or dragging dies
        ' the moment the pointer crosses it.
        AddHandler hintLabel.MouseDown, AddressOf Form_MouseDown
        AddHandler hintLabel.MouseMove, AddressOf Form_MouseMove
        AddHandler hintLabel.MouseUp, AddressOf Form_MouseUp

        AddHandler MouseDown, AddressOf Form_MouseDown
        AddHandler MouseMove, AddressOf Form_MouseMove
        AddHandler MouseUp, AddressOf Form_MouseUp
        AddHandler KeyDown, AddressOf Form_KeyDown
    End Sub

    ' Remember where inside the band the pointer grabbed it
    Private Sub Form_MouseDown(sender As Object, e As MouseEventArgs)
        If e.Button <> MouseButtons.Left Then
            Return
        End If

        dragging = True
        grabX = e.X
        grabY = e.Y
        hintLabel.Visible = False
    End Sub

    ' Move the window by the distance the pointer moved inside it
    Private Sub Form_MouseMove(sender As Object, e As MouseEventArgs)
        If Not dragging Then
            Return
        End If

        Dim offsetX As Integer = e.X - grabX
        Dim offsetY As Integer = e.Y - grabY
        Location = New Point(Location.X + offsetX, Location.Y + offsetY)
    End Sub

    Private Sub Form_MouseUp(sender As Object, e As MouseEventArgs)
        dragging = False
    End Sub

    Private Sub Form_KeyDown(sender As Object, e As KeyEventArgs)
        Select Case e.KeyCode
            Case Keys.Up
                SetBandHeight(Height - 8)
            Case Keys.Down
                SetBandHeight(Height + 8)
            Case Keys.Space
                NextColour()
            Case Keys.Escape
                Close()
        End Select
    End Sub

    ' Keep the band between sensible limits whatever is asked for
    Private Sub SetBandHeight(wanted As Integer)
        If wanted < MinHeight Then
            wanted = MinHeight
        ElseIf wanted > MaxHeight Then
            wanted = MaxHeight
        End If

        Height = wanted
    End Sub

    ' Step to the next colour, wrapping round at the end
    Private Sub NextColour()
        colourIndex = (colourIndex + 1) Mod bandColours.Length
        BackColor = bandColours(colourIndex)
    End Sub

End Class

Friend Module Program

    <STAThread()>
    Friend Sub Main()
        Application.EnableVisualStyles()
        Application.Run(New RulerForm())
    End Sub

End Module
