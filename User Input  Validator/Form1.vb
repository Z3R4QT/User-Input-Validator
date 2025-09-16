Public Class Form1
    Private Sub btnCheckAge_Click(sender As Object, e As EventArgs) Handles btnCheckAge.Click
        Try

            Dim input As String = txtAge.Text.Trim()


            If String.IsNullOrWhiteSpace(input) Then
                lblResult.Text = "Please enter your age."
                Exit Sub
            End If

            Dim age As Integer = Integer.Parse(input)

            If age < 0 Then
                Throw New ArgumentException("Age cannot be negative.")
            End If

            lblResult.Text = "Your age is " & age
        Catch ex As FormatException
            lblResult.Text = "Invalid input. Please enter a number."
        Catch ex As ArgumentException
            lblResult.Text = ex.Message
        End Try
    End Sub
End Class
