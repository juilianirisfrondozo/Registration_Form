Public Class Form1
    Private Sub ClearFormFields()
        TextBox1.Clear()
        TextBox2.Clear()
        TextBox3.Clear()
        TextBox4.Clear()
        TextBox5.Clear()
        MaskedTextBox1.Clear()
        MaskedTextBox2.Clear()
        MaskedTextBox3.Clear()
        MaskedTextBox4.Clear()
        ComboBox1.SelectedIndex = -1
        ComboBox2.SelectedIndex = -1
        ListBox1.ClearSelected()
        RadioButton1.Checked = False
        RadioButton2.Checked = False
        CheckBox1.Checked = False
        CheckBox2.Checked = False
        DateTimePicker1.Value = DateTime.Now
    End Sub
    Private Sub Label4_Click(sender As Object, e As EventArgs) Handles Label4.Click

    End Sub

    Private Sub Label8_Click(sender As Object, e As EventArgs) Handles Label8.Click

    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Label10_Click(sender As Object, e As EventArgs) Handles Label10.Click

    End Sub

    Private Sub Label9_Click(sender As Object, e As EventArgs) Handles Label9.Click

    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox1.SelectedIndexChanged

    End Sub

    Private Sub Label13_Click(sender As Object, e As EventArgs) Handles Label13.Click

    End Sub

    Private Sub DateTimePicker1_ValueChanged(sender As Object, e As EventArgs) Handles DateTimePicker1.ValueChanged

    End Sub
    Dim isConfirmed As Boolean = False
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If CheckBox1.Checked = True Then
            MessageBox.Show("✅ Registration Confirmed on " & DateTimePicker1.Value.ToString("MMMM dd, yyyy hh:mm tt"),
                        "Confirmation", MessageBoxButtons.OK, MessageBoxIcon.Information)
            isConfirmed = True
        Else
            MessageBox.Show("⚠ Please check the confirmation box before proceeding.",
                        "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            isConfirmed = False
        End If
    End Sub

    Private Sub Label12_Click(sender As Object, e As EventArgs) Handles Label12.Click

    End Sub

    Private Sub ClearInputs()
        MaskedTextBox1.Clear()
        TextBox1.Clear()
        TextBox2.Clear()
        TextBox3.Clear()
        ComboBox1.SelectedIndex = -1
        ComboBox2.SelectedIndex = -1
        TextBox4.Clear()
        MaskedTextBox2.Clear()
        RadioButton1.Checked = False
        RadioButton2.Checked = False
        TextBox5.Clear()
        ListBox1.ClearSelected()
        MaskedTextBox3.Clear()
        MaskedTextBox4.Clear()
        CheckBox2.Checked = False
        DateTimePicker1.Value = DateTime.Now
    End Sub
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click

        If Not isConfirmed Then
            MessageBox.Show("⚠ Please confirm your Date of Registration first before saving.",
                        "Confirmation Required", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If


        If Not CheckBox2.Checked Then
            MessageBox.Show("⚠ You confirm the details and clear all fields before proceeding.",
                        "Agreement Required", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If


        If DateTimePicker1.Value = Nothing Then
            MessageBox.Show("⚠ Date of Registration is required. Please select a valid date.",
                        "Missing Date", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If


        If String.IsNullOrWhiteSpace(MaskedTextBox1.Text) OrElse
       String.IsNullOrWhiteSpace(TextBox1.Text) OrElse
       String.IsNullOrWhiteSpace(TextBox2.Text) OrElse
       String.IsNullOrWhiteSpace(TextBox3.Text) OrElse
       String.IsNullOrWhiteSpace(ComboBox1.Text) OrElse
       String.IsNullOrWhiteSpace(ComboBox2.Text) OrElse
       String.IsNullOrWhiteSpace(TextBox4.Text) OrElse
       String.IsNullOrWhiteSpace(MaskedTextBox2.Text) OrElse
       String.IsNullOrWhiteSpace(TextBox5.Text) OrElse
       String.IsNullOrWhiteSpace(MaskedTextBox3.Text) OrElse
       String.IsNullOrWhiteSpace(MaskedTextBox4.Text) Then

            MessageBox.Show("⚠ Please complete all required fields before saving.",
                        "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If


        If MaskedTextBox3.Text <> MaskedTextBox4.Text Then
            MessageBox.Show("⚠ Library PIN and Confirm PIN do not match. Please re-enter.",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If


        Dim expectedPin As String = "L-" & MaskedTextBox1.Text
        If MaskedTextBox3.Text <> expectedPin Then
            MessageBox.Show("⚠ Library PIN must match your Student Number format: " & expectedPin,
                        "Invalid PIN", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If


        If Not TextBox3.Text.Contains("@") OrElse Not TextBox3.Text.Contains(".") Then
            MessageBox.Show("⚠ Please enter a valid email address.",
                        "Invalid Email", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If


        If MaskedTextBox2.Text.Length < 10 Then
            MessageBox.Show("⚠ Phone number must be at least 10 digits.",
                        "Invalid Phone", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If


        Dim gender As String = If(RadioButton1.Checked, "Male", If(RadioButton2.Checked, "Female", ""))


        Dim category As String = ""
        If ListBox1.SelectedItem IsNot Nothing Then
            category = ListBox1.SelectedItem.ToString()
        End If


        Dim summary As String =
        "📌 Please confirm your registration details:" & vbCrLf & vbCrLf &
        "Student No.: " & MaskedTextBox1.Text & vbCrLf &
        "First Name: " & TextBox1.Text & vbCrLf &
        "Last Name: " & TextBox2.Text & vbCrLf &
        "Email: " & TextBox3.Text & vbCrLf &
        "Course/Program: " & ComboBox1.Text & vbCrLf &
        "Year Level: " & ComboBox2.Text & vbCrLf &
        "Section: " & TextBox4.Text & vbCrLf &
        "Phone No.: " & MaskedTextBox2.Text & vbCrLf &
        "Gender: " & gender & vbCrLf &
        "Address: " & TextBox5.Text & vbCrLf &
        "Registration Date: " & DateTimePicker1.Value.ToString("MMMM dd, yyyy") & vbCrLf &
        "Library Account Category: " & category & vbCrLf &
        "Library PIN: " & MaskedTextBox3.Text


        Dim result As DialogResult = MessageBox.Show(
        summary & vbCrLf & vbCrLf & "Are you sure you want to save all the information provided?",
        "Confirm Registration",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question
    )

        Dim folderPath As String = "C:\Users\acer\OneDrive - kh8CV\Desktop\Documents\BSIT2D\VB.NET"
        Dim filePath As String = System.IO.Path.Combine(folderPath, "registrations.txt")


        If Not System.IO.Directory.Exists(folderPath) Then
            System.IO.Directory.CreateDirectory(folderPath)
        End If


        System.IO.File.AppendAllText(filePath, summary & Environment.NewLine & "-----------------" & Environment.NewLine)

        MessageBox.Show("✅ Registration saved successfully at: " & filePath,
                "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
        ClearFormFields()

    End Sub

    Private Sub Panel2_Paint(sender As Object, e As PaintEventArgs) Handles Panel2.Paint

    End Sub

    Private Sub Label16_Click(sender As Object, e As EventArgs) Handles Label16.Click

    End Sub

    Private Sub Label11_Click(sender As Object, e As EventArgs) Handles Label11.Click

    End Sub

    Private Sub RadioButton2_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton2.CheckedChanged

    End Sub

    Dim isSaved As Boolean = False
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        If isSaved Then
            Dim result As DialogResult = MessageBox.Show(
            "✅ You have already saved your registration data." & vbCrLf &
            "Exiting now will not affect your saved information." & vbCrLf &
            "Do you still want to exit?",
            "Exit Confirmation",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question)

            If result = DialogResult.Yes Then

                Form2.Show()
                Form2.ResetLoginTimer()
                Me.Hide()
            End If

        ElseIf Not String.IsNullOrWhiteSpace(TextBox1.Text) OrElse
           Not String.IsNullOrWhiteSpace(TextBox2.Text) OrElse
           Not String.IsNullOrWhiteSpace(TextBox3.Text) OrElse
           Not String.IsNullOrWhiteSpace(MaskedTextBox1.Text) OrElse
           Not String.IsNullOrWhiteSpace(MaskedTextBox2.Text) OrElse
           Not String.IsNullOrWhiteSpace(ComboBox1.Text) OrElse
           Not String.IsNullOrWhiteSpace(ComboBox2.Text) OrElse
           Not String.IsNullOrWhiteSpace(TextBox4.Text) OrElse
           Not String.IsNullOrWhiteSpace(TextBox5.Text) Then

            Dim result As DialogResult = MessageBox.Show(
            "⚠ You have entered some information. Exiting now will discard all unsaved data." & vbCrLf &
            "Do you really want to exit?",
            "Exit Confirmation",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning)

            If result = DialogResult.Yes Then
                Form2.Show()
                Form2.ResetLoginTimer()
                Me.Hide()
            End If

        Else
            Dim result As DialogResult = MessageBox.Show(
            "Are you sure you want to exit?",
            "Exit Confirmation",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question)

            If result = DialogResult.Yes Then
                Form2.Show()
                Form2.ResetLoginTimer()
                Me.Hide()
            End If
        End If
    End Sub

    Private Sub ComboBox2_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox2.SelectedIndexChanged

    End Sub

    Private Sub Label18_Click(sender As Object, e As EventArgs) Handles Label18.Click

    End Sub

End Class
