Public Class Form1

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Me.Close()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim nom As String = txtNom.Text
        Dim Email As String = txtEmail.Text
        Dim PwD As String = txtMdp.Text
        Dim Vmdp As String = txtVmdp.Text
        Dim sexe As String = ""
        Dim pays As String = ""
        If cmbNationnaliter.SelectedIndex = -1 Then
            MessageBox.Show("veiller choisir un pays", "erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        Else
            pays = cmbNationnaliter.SelectedItem.ToString()
        End If
        If CheckBox1.Checked AndAlso CheckBox2.Checked Then
            MessageBox.Show("veiller choisir un seul sexe", "erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        ElseIf CheckBox1.Checked Then
            sexe = "Femme"
        ElseIf CheckBox2.Checked Then
            sexe = "Homme"
        End If



        Dim message As String = $"nom : {nom}" & vbCrLf & $"email : {Email}" & vbCrLf & $"sexe : {sexe}" & vbCrLf & $"Nationnalite : {pays}"
        MessageBox.Show(message, "information de l'utilisateur ", MessageBoxButtons.OK, MessageBoxIcon.Error)

        Dim f2 As New Form2
        f2.Show()
        Me.Hide()
    End Sub

    Private Sub CheckBox1_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox1.CheckedChanged

    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cmbNationnaliter.Items.Add("Cameroun")
        cmbNationnaliter.Items.Add("France")
        cmbNationnaliter.Items.Add("Algerie")
        cmbNationnaliter.Items.Add("Congo")
    End Sub

    Private Sub GroupBox1_Enter(sender As Object, e As EventArgs) Handles GroupBox1.Enter

    End Sub
End Class
