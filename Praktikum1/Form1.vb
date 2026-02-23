Public Class Form1
    Dim angka As Integer
    Dim hasil As Integer

    Private Sub ValidateInput()
        If Integer.TryParse(txtAngka.Text, angka) Then
            ' angka berhasil dibaca
        Else
            MessageBox.Show("Input harus angka!")
        End If
    End Sub

    Private Sub txtAngka_Click(sender As Object, e As EventArgs) Handles Button1.Click
        ValidateInput()
        hasil = angka * 2
        lblHasil.Text = hasil.ToString()
    End Sub
End Class
