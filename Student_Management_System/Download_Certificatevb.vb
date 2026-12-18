Imports MySql.Data.MySqlClient
Public Class Download_Certificatevb
    Private Sub Download_Certificatevb_Load(sender As Object, e As EventArgs) Handles MyBase.Load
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

    Private Sub btnSearch_certificate_Click(sender As Object, e As EventArgs) Handles btnSearch_certificate.Click
        Try
            Dim searchstudent As String = txtsearchstudent.Text.Trim()
            If searchstudent = "" Then
                MsgBox("Please Enter Student ID.", vbExclamation)
                Exit Sub
            End If
            If acsconn.State = ConnectionState.Closed Then
                acsconn.Open()
            End If
            Dim searchbyid As String = "SELECT * FROM st_certificates WHERE student_id=@id"
            Dim cmdshow As New MySqlCommand(searchbyid, acsconn)
            cmdshow.Parameters.AddWithValue("@id", searchstudent)
            Dim dr As MySqlDataReader = cmdshow.ExecuteReader()
            If dr.Read() Then
                dr.Close()
                ' sirf usi student ka data grid me dikhana
                loadstudent(searchstudent)
            Else
                MsgBox("No Certificate records found with this ID.", vbInformation)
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
            Dim showdata As String = "SELECT name, course,issue_date,duration,certificate_status
                                  FROM st_certificates
                                  WHERE  student_id=@id;"
            Dim cmdshow As New MySqlCommand(showdata, acsconn)
            cmdshow.Parameters.AddWithValue("@id", studentId)

            Dim dr As MySqlDataReader = cmdshow.ExecuteReader()

            While dr.Read()
                search_student_show.Rows.Add(dr("name").ToString(),
                                             dr("course").ToString(),
                                        Convert.ToDateTime(dr("issue_date")).ToString("yyyy-MM-dd"),
                                        dr("duration").ToString(),
                                        dr("certificate_status").ToString())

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
    End Sub

    Private Sub btn_download_certificate_Click(sender As Object, e As EventArgs) Handles btn_download_certificate.Click
        Try
            Dim searchstudent As String = txtsearchstudent.Text.Trim()
            If searchstudent = "" Then
                MsgBox("Please Enter Student ID.", vbExclamation)
                Exit Sub
            End If

            If acsconn.State = ConnectionState.Closed Then
                acsconn.Open()
            End If
            ' Certificate ka path select karo
            Dim getCertificate As String = "SELECT certificate FROM st_certificates WHERE student_id=@id"
            Dim cmd As New MySqlCommand(getCertificate, acsconn)
            cmd.Parameters.AddWithValue("@id", searchstudent)

            Dim certPath As Object = cmd.ExecuteScalar()

            If certPath IsNot Nothing AndAlso Not IsDBNull(certPath) Then
                Dim filePath As String = certPath.ToString()

                If System.IO.File.Exists(filePath) Then
                    ' SaveFileDialog ke through user ko location choose karne do
                    Dim sfd As New SaveFileDialog()
                    sfd.FileName = System.IO.Path.GetFileName(filePath)
                    sfd.Filter = "PDF Files|*.pdf"

                    If sfd.ShowDialog() = DialogResult.OK Then
                        System.IO.File.Copy(filePath, sfd.FileName, True)
                        MsgBox("Certificate downloaded successfully!", vbInformation)
                    End If
                Else
                    MsgBox("Certificate file not found on server path: " & filePath, vbCritical)
                End If
            Else
                MsgBox("No certificate found for this student ID.", vbExclamation)
            End If
        Catch ex As Exception
            MsgBox("Error downloading certificate: " & ex.Message, vbCritical)
        Finally
            If acsconn.State = ConnectionState.Open Then
                acsconn.Close()
            End If
        End Try


    End Sub
End Class