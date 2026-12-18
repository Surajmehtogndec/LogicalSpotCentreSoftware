Imports MySql.Data.MySqlClient
Public Class Upload_Certificates
    Private Sub Upload_Certificates_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dbconn()
    End Sub
    Private Sub btn_back_Click(sender As Object, e As EventArgs) Handles btn_back.Click
        Me.Hide()
        Main_Menuvb.Show()
    End Sub

    Private Sub btn_back_MouseHover(sender As Object, e As EventArgs) Handles btn_back.MouseHover
        btn_back.Cursor = Cursors.Hand
    End Sub

    Private Sub btn_back_MouseLeave(sender As Object, e As EventArgs) Handles btn_back.MouseLeave
        btn_back.Cursor = Cursors.Default
    End Sub
    Private Sub btn_view_attendance_Click(sender As Object, e As EventArgs) Handles btn_view_attendance.Click
        Me.Hide()
        Download_Certificatevb.Show()
    End Sub

    Private Sub btn_view_attendance_MouseHover(sender As Object, e As EventArgs) Handles btn_view_attendance.MouseHover
        btn_view_attendance.Cursor = Cursors.Hand

    End Sub

    Private Sub btn_view_attendance_MouseLeave(sender As Object, e As EventArgs) Handles btn_view_attendance.MouseLeave
        btn_view_attendance.Cursor = Cursors.Default
    End Sub

    Private Sub certificate_path_MouseHover(sender As Object, e As EventArgs) Handles certificate_path.MouseHover
        certificate_path.Cursor = Cursors.Hand
    End Sub
    Private Sub certificate_path_MouseLeave(sender As Object, e As EventArgs) Handles certificate_path.MouseLeave
        certificate_path.Cursor = Cursors.Default
    End Sub

    Private Sub btnSearch_MouseHover(sender As Object, e As EventArgs) Handles btnSearch.MouseHover
        btnSearch.Cursor = Cursors.Hand
    End Sub
    Private Sub btnSearch_MouseLeave(sender As Object, e As EventArgs) Handles btnSearch.MouseLeave
        btnSearch.Cursor = Cursors.Default
    End Sub

    Private Sub btn_upload_certificate_MouseHover(sender As Object, e As EventArgs) Handles btn_upload_certificate.MouseHover
        btn_upload_certificate.Cursor = Cursors.Hand
    End Sub
    Private Sub btn_upload_certificate_MouseLeave(sender As Object, e As EventArgs) Handles btn_upload_certificate.MouseLeave
        btn_upload_certificate.Cursor = Cursors.Default
    End Sub

    Private Sub certificate_path_Click(sender As Object, e As EventArgs) Handles certificate_path.Click
        certificate_path.TabStop = False
        certificate_path.ReadOnly = True
        Using ofd As New OpenFileDialog()
            ofd.Title = "Select Certificate File"
            ofd.Filter = "PDF Files|*.pdf|Image Files|*.jpg;*.jpeg;*.png|All Files|*.*"
            If ofd.ShowDialog() = DialogResult.OK Then
                certificate_path.Text = ofd.FileName
            End If
        End Using
    End Sub

    Private Sub btn_upload_certificate_Click(sender As Object, e As EventArgs) Handles btn_upload_certificate.Click
        Try
            If acsconn.State = ConnectionState.Closed Then
                acsconn.Open()
            End If
            If txtsearchstudent.Text = "" Then
                MsgBox("Please Enter Student ID.", vbExclamation)
            ElseIf certificate_path.Text = "" Then
                MsgBox("Please Select Certificate File.", vbExclamation)
            ElseIf certificate_number.Text = "" Then
                MsgBox("Please Enter Certificate Number.", vbExclamation)
            ElseIf certificate_status.Text = "" Then
                MsgBox("Please Select Certificate Status.", vbExclamation)
            End If

            Dim add_atd As String = "INSERT INTO st_certificates (student_id,name, course, duration, issue_date, certificate,certificate_number,certificate_status)
                                 SELECT student_id, name, course, duration, @issue_date, @certificate,@certificate_number,@certificate_status
                                 FROM students_records
                                 WHERE student_id = @id;"
            Using cmd2 As New MySqlCommand(add_atd, acsconn)
                cmd2.Parameters.AddWithValue("@id", txtsearchstudent.Text.Trim())
                cmd2.Parameters.AddWithValue("@issue_date", certificate_date.Value.ToString("yyyy-MM-dd"))
                cmd2.Parameters.AddWithValue("@certificate", certificate_path.Text)
                cmd2.Parameters.AddWithValue("@certificate_number", certificate_number.Text.Trim())
                cmd2.Parameters.AddWithValue("@certificate_status", certificate_status.Text.Trim())

                Dim dbcount As Integer = cmd2.ExecuteNonQuery()
                If dbcount > 0 Then
                    txtsearchstudent.Text = ""
                    search_student_show.Rows.Clear()
                    certificate_path.Text = ""
                    certificate_date.Value = DateTime.Now
                    certificate_number.Text = ""
                    certificate_status.Text = ""
                    MsgBox("Upload Certificate Successfully!", vbExclamation)
                Else
                    MsgBox("Failed to Upload Certificate.", vbExclamation)

                End If
            End Using
        Catch ex As Exception
            MsgBox("Error: " & ex.Message, vbCritical)
            If acsconn.State = ConnectionState.Open Then
                acsconn.Close()
            End If
        End Try
    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        Try
            Dim searchstudent As String = txtsearchstudent.Text.Trim()
            If searchstudent = "" Then
                MsgBox("Please Enter Student ID.", vbExclamation)
                Exit Sub
            End If
            If acsconn.State = ConnectionState.Closed Then
                acsconn.Open()
            End If
            Dim searchbyid As String = "SELECT * FROM students_records WHERE student_id=@id"
            Dim cmdshow As New MySqlCommand(searchbyid, acsconn)
            cmdshow.Parameters.AddWithValue("@id", searchstudent)
            Dim dr As MySqlDataReader = cmdshow.ExecuteReader()
            If dr.Read() Then
                dr.Close()
                ' sirf usi student ka data grid me dikhana
                loadstudent(searchstudent)
            Else
                MsgBox("No student found with this ID.", vbInformation)
            End If
        Catch ex As Exception
            MsgBox("Error: " & ex.Message, vbCritical)
        Finally
            If acsconn.State = ConnectionState.Open Then
                acsconn.Close()
            End If
        End Try
    End Sub
    Private Sub loadstudent(ByVal studentId As String)
        Try
            search_student_show.Rows.Clear()

            If acsconn.State = ConnectionState.Closed Then
                acsconn.Open()
            End If

            ' Sirf wahi student jiska ID match ho
            Dim showdata As String = "SELECT student_id, name, course, duration
                                  FROM students_records 
                                  WHERE student_id=@id"
            Dim cmdshow As New MySqlCommand(showdata, acsconn)
            cmdshow.Parameters.AddWithValue("@id", studentId)
            Dim dr As MySqlDataReader = cmdshow.ExecuteReader()

            While dr.Read()
                search_student_show.Rows.Add(dr("student_id").ToString(),
                                         dr("name").ToString(),
                                         dr("course").ToString(),
                                         dr("duration").ToString())
            End While

        Catch ex As Exception
            MsgBox("Error loading data: " & ex.Message, vbCritical)
        Finally
            If acsconn.State = ConnectionState.Open Then
                acsconn.Close()
            End If
        End Try
    End Sub

    Private Sub txtsearchstudent_Click(sender As Object, e As EventArgs) Handles txtsearchstudent.Click
        txtsearchstudent.Text = ""
        search_student_show.Rows.Clear()
        certificate_path.Text = ""
        certificate_date.Value = DateTime.Now
        certificate_number.Text = ""
        certificate_status.Text = ""
    End Sub
End Class