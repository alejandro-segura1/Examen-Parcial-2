Public Class Form1
    Dim Contador As Integer = 0
    Dim SegundosTranscurridos As Integer = 0

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Timer1.Start()
        ComboBox1.SelectedIndex = 0
        Label2.Text = "0"
        Label4.Text = "00:00"
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If ComboBox1.Text = "Normal" Then
            Contador += 1
        ElseIf ComboBox1.Text = "Bonus x2" Then
            Contador += 2
        ElseIf ComboBox1.Text = "Bonus x3" Then
            Contador += 3
        End If
        Label2.Text = Contador
    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox1.SelectedIndexChanged
        If ComboBox1.Text = "Normal" Then
            PictureBox1.Visible = False
            PictureBox2.Visible = False
        ElseIf ComboBox1.Text = "Bonus x2" Then
            PictureBox1.Visible = True
            PictureBox2.Visible = False
        ElseIf ComboBox1.Text = "Bonus x3" Then
            PictureBox1.Visible = False
            PictureBox2.Visible = True
        End If
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        SegundosTranscurridos += 1
        Dim tiempo As TimeSpan = TimeSpan.FromSeconds(SegundosTranscurridos)
        Label4.Text = tiempo.ToString("mm\:ss")
    End Sub
End Class
