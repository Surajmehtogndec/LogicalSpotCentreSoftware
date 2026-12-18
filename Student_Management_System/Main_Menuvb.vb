Public Class Main_Menuvb
    Private Sub Main_Menuvb_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub




    Private Sub btn_add_Click(sender As Object, e As EventArgs) Handles btn_add.Click
        Me.Hide()
        Dim studentinfo As New Student_Information()
        studentinfo.Show()
    End Sub

    Private Sub btn_add_MouseHover(sender As Object, e As EventArgs) Handles btn_add.MouseHover
        btn_add.Cursor = Cursors.Hand
    End Sub
    Private Sub btn_add_MouseLeave(sender As Object, e As EventArgs) Handles btn_add.MouseLeave
        btn_add.Cursor = Cursors.Default
    End Sub
    Private Sub btn_attendance_MouseHover(sender As Object, e As EventArgs) Handles btn_attendance.MouseHover
        btn_attendance.Cursor = Cursors.Hand
    End Sub
    Private Sub btn_view_MouseLeave(sender As Object, e As EventArgs) Handles btn_attendance.MouseLeave
        btn_attendance.Cursor = Cursors.Default
    End Sub

    Private Sub btn_exit_Click(sender As Object, e As EventArgs) Handles btn_exit.Click

        Dim result As DialogResult = MessageBox.Show("Are you sure you want to logout?", "Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If result = DialogResult.Yes Then
            ' Close current Main Menu form
            Me.Hide()
            Dim loginform As New Login()
            ' Show Login Form again

            loginform.Show()
        End If

    End Sub

    Private Sub btn_exit_MouseHover(sender As Object, e As EventArgs) Handles btn_exit.MouseHover
        btn_exit.Cursor = Cursors.Hand
    End Sub
    Private Sub btn_exit_MouseLeave(sender As Object, e As EventArgs) Handles btn_exit.MouseLeave
        btn_exit.Cursor = Cursors.Default
    End Sub

    Private Sub btn_attendance_Click(sender As Object, e As EventArgs) Handles btn_attendance.Click
        Me.Hide()
        Add_Attendence.Show()
    End Sub

    Private Sub btn_payment_Click(sender As Object, e As EventArgs) Handles btn_payment.Click
        Me.Hide()
        FeeEntry.Show()

    End Sub

    Private Sub _MouseHover(sender As Object, e As EventArgs) Handles btn_payment.MouseHover
        btn_payment.Cursor = Cursors.Hand

    End Sub
    Private Sub btn_payment_MouseLeave(sender As Object, e As EventArgs) Handles btn_payment.MouseLeave
        btn_payment.Cursor = Cursors.Default
    End Sub

    Private Sub btn_certificate_Click(sender As Object, e As EventArgs) Handles btn_certificate.Click
        Me.Hide()
        Dim upload_Certificates As New Upload_Certificates()
        upload_Certificates.Show()
    End Sub
    Private Sub btn_certificate_MouseHover(sender As Object, e As EventArgs) Handles btn_certificate.MouseHover
        btn_certificate.Cursor = Cursors.Hand
    End Sub
    Private Sub btn_certificate_MouseLeave(sender As Object, e As EventArgs) Handles btn_certificate.MouseLeave
        btn_certificate.Cursor = Cursors.Default
    End Sub




End Class