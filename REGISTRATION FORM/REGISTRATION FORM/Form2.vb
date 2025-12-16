Public Class Form2
    Dim countdown As Integer = 20

    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Timer1.Start()
        Label4.Text = countdown.ToString()
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        countdown -= 1
        Label4.Text = countdown.ToString()

        If countdown = 0 Then
            Timer1.Stop()
            MessageBox.Show("Login time expired. The system will now exit.", "Timeout", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Application.Exit()
        End If
    End Sub


    Public Sub ResetLoginTimer()
        countdown = 20
        Label4.Text = countdown.ToString()
        Timer1.Start()
    End Sub
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        If TextBox1.Text = "admin" And TextBox2.Text = "12345" Then
            Timer1.Stop()
            MessageBox.Show("Login Successful!", "Welcome",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)


            Form1.Show()
            Me.Hide()
        Else
            MessageBox.Show("Invalid Username or Password!", "Login Failed",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        If Not String.IsNullOrWhiteSpace(TextBox1.Text) OrElse Not String.IsNullOrWhiteSpace(TextBox2.Text) Then
            Dim result As DialogResult = MessageBox.Show(
                "⚠ You have already entered some information." & vbCrLf &
                "Are you sure you want to exit?",
                "Exit Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning)

            If result = DialogResult.Yes Then
                Application.Exit()
            End If
        Else

            Dim result As DialogResult = MessageBox.Show(
                "Are you sure you want to exit?",
                "Exit Program",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question)

            If result = DialogResult.Yes Then
                Application.Exit()
            End If
        End If
    End Sub

    Private Sub Label4_Click(sender As Object, e As EventArgs) Handles Label4.Click

    End Sub

    Private Sub CheckBox1_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox1.CheckedChanged
        If CheckBox1.Checked Then
            TextBox2.UseSystemPasswordChar = False
        Else
            TextBox2.UseSystemPasswordChar = True
        End If
    End Sub

    Private Sub TextBox2_TextChanged(sender As Object, e As EventArgs) Handles TextBox2.TextChanged

    End Sub
End Class