Public Class Form1
    Private Sub btnValidate_Click(sender As Object, e As EventArgs) Handles btnValidate.Click
        Try
            Dim age As Integer = Convert.ToInt32(txtAge.Text)

            If age < 0 Then
                Throw New Exception("Age cannot be negative.")
            End If

            MessageBox.Show("Valid Age: " & age.ToString())

        Catch ex As Exception
            MessageBox.Show("Please enter a number.", "Error")

        End Try
    End Sub
End Class
