Public Class Form1
    Dim Start_Mambo As Boolean = False
    Dim tiempo_Id As Integer = 0

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If Start_Mambo = False Then
            Start_Mambo = True
            Timer1.Enabled = True
            Button1.Text = "Detener"
        ElseIf Start_Mambo = True Then
            Timer1.Enabled = False
            Start_Mambo = False
            Button1.Text = "Iniciar"
        End If
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click

        tiempo_Id = 0
        Timer1.Enabled = False
        Label2.Text = "00"
        Label3.Text = "00"
        Label4.Text = "00"
        Button1.Text = "Iniciar"
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        tiempo_Id += 1

        Dim milisegundos As Integer = tiempo_Id Mod 100
        Dim segundos As Integer = (tiempo_Id \ 100) Mod 60
        Dim minutos As Integer = (tiempo_Id \ 6000)

        Label2.Text = milisegundos.ToString("00")
        Label3.Text = segundos.ToString("00")
        Label4.Text = minutos.ToString("00")
    End Sub
End Class