Module Module1
    Public Sub ClearInputs(frm As Form1)
        frm.MaskedTextBox1.Clear()
        frm.TextBox1.Clear()
        frm.TextBox2.Clear()
        frm.TextBox3.Clear()
        frm.ComboBox1.SelectedIndex = -1
        frm.ComboBox2.SelectedIndex = -1
        frm.TextBox4.Clear()
        frm.MaskedTextBox2.Clear()
        frm.RadioButton1.Checked = False
        frm.RadioButton2.Checked = False
        frm.TextBox5.Clear()
        frm.ListBox1.ClearSelected()
        frm.MaskedTextBox3.Clear()
        frm.MaskedTextBox4.Clear()
        frm.CheckBox2.Checked = False
        frm.DateTimePicker1.Value = DateTime.Now
    End Sub


    Public Function ValidateEmail(email As String) As Boolean
        If String.IsNullOrWhiteSpace(email) Then Return False
        If Not email.Contains("@") OrElse Not email.Contains(".") Then
            Return False
        End If
        Return True
    End Function


    Public Function ValidatePhone(phone As String) As Boolean
        If String.IsNullOrWhiteSpace(phone) Then Return False
        If phone.Length < 10 Then Return False
        Return True
    End Function


    Public Function ConfirmExit() As Boolean
        Dim result As DialogResult = MessageBox.Show(
            "⚠ Some information may not be saved." & vbCrLf &
            "Are you sure you want to exit?",
            "Exit Confirmation",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning)

        If result = DialogResult.Yes Then
            Return True
        Else
            Return False
        End If
    End Function
End Module
