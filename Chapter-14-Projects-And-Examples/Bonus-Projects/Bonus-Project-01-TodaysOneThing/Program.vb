Imports System
Imports System.Drawing
Imports System.Windows.Forms

Public Class OneThingForm
    Inherits Form

    Private dateLabel As Label
    Private promptLabel As Label
    Private entryBox As TextBox
    Private lockButton As Button
    Private theThingLabel As Label
    Private changeButton As Button

    Public Sub New()
        Text = "Today's One Thing"
        ClientSize = New Size(440, 300)
        BackColor = Color.FromArgb(250, 250, 245)
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False

        dateLabel = New Label()
        dateLabel.Text = Date.Today.ToString("dddd, MMMM d, yyyy")
        dateLabel.Font = New Font("Segoe UI", 9)
        dateLabel.ForeColor = Color.FromArgb(130, 130, 130)
        dateLabel.Location = New Point(20, 14)
        dateLabel.Size = New Size(400, 20)
        dateLabel.TextAlign = ContentAlignment.MiddleCenter

        promptLabel = New Label()
        promptLabel.Text = "What is the ONE thing that would make today a win?"
        promptLabel.Font = New Font("Segoe UI", 10)
        promptLabel.ForeColor = Color.FromArgb(70, 70, 90)
        promptLabel.Location = New Point(20, 48)
        promptLabel.Size = New Size(400, 24)
        promptLabel.TextAlign = ContentAlignment.MiddleCenter

        entryBox = New TextBox()
        entryBox.Font = New Font("Segoe UI", 12)
        entryBox.Location = New Point(20, 80)
        entryBox.Size = New Size(400, 30)

        lockButton = New Button()
        lockButton.Text = "Lock It In"
        lockButton.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        lockButton.Location = New Point(140, 122)
        lockButton.Size = New Size(160, 38)
        AddHandler lockButton.Click, AddressOf LockButton_Click

        theThingLabel = New Label()
        theThingLabel.Text = ""
        theThingLabel.Font = New Font("Segoe UI", 20, FontStyle.Bold)
        theThingLabel.ForeColor = Color.FromArgb(40, 60, 110)
        theThingLabel.Location = New Point(20, 175)
        theThingLabel.Size = New Size(400, 75)
        theThingLabel.TextAlign = ContentAlignment.MiddleCenter

        changeButton = New Button()
        changeButton.Text = "Change It"
        changeButton.Location = New Point(160, 255)
        changeButton.Size = New Size(120, 30)
        changeButton.Visible = False
        AddHandler changeButton.Click, AddressOf ChangeButton_Click

        Controls.Add(dateLabel)
        Controls.Add(promptLabel)
        Controls.Add(entryBox)
        Controls.Add(lockButton)
        Controls.Add(theThingLabel)
        Controls.Add(changeButton)
    End Sub

    ' Takes whatever is typed and puts it on display
    Private Sub LockButton_Click(sender As Object, e As EventArgs)
        Dim wish As String = entryBox.Text.Trim()

        If wish.Length = 0 Then
            promptLabel.Text = "Type something first - anything counts."
            promptLabel.ForeColor = Color.FromArgb(170, 60, 60)
            entryBox.Focus()
            Return
        End If

        theThingLabel.Text = wish
        promptLabel.Text = "Today, this is the win:"
        promptLabel.ForeColor = Color.FromArgb(70, 70, 90)
        entryBox.Visible = False
        lockButton.Visible = False
        changeButton.Visible = True
    End Sub

    ' Puts the form back the way it started, keeping the old text
    Private Sub ChangeButton_Click(sender As Object, e As EventArgs)
        promptLabel.Text = "What is the ONE thing that would make today a win?"
        promptLabel.ForeColor = Color.FromArgb(70, 70, 90)
        entryBox.Text = theThingLabel.Text
        theThingLabel.Text = ""
        entryBox.Visible = True
        lockButton.Visible = True
        changeButton.Visible = False
        entryBox.Focus()
    End Sub

End Class

Friend Module Program

    <STAThread()>
    Friend Sub Main()
        Application.EnableVisualStyles()
        Application.Run(New OneThingForm())
    End Sub

End Module
