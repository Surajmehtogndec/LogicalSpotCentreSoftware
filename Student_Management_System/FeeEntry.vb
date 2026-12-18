Imports MySql.Data.MySqlClient
Public Class FeeEntry
    Private Sub FeeEntry_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dbconn()

    End Sub

    Private Sub btnSearch_payment_Click(sender As Object, e As EventArgs) Handles btnSearch_payment.Click
        Try
            Dim searchstudent As String = txtsearchstudent_payment.Text.Trim()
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
            search_student_show_payment.Rows.Clear()

            If acsconn.State = ConnectionState.Closed Then
                acsconn.Open()
            End If

            ' Sirf wahi student jiska ID match ho
            Dim showdata As String = "SELECT student_id, name, course, batch 
                                  FROM students_records 
                                  WHERE student_id=@id"
            Dim cmdshow As New MySqlCommand(showdata, acsconn)
            cmdshow.Parameters.AddWithValue("@id", studentId)
            Dim dr As MySqlDataReader = cmdshow.ExecuteReader()

            While dr.Read()
                search_student_show_payment.Rows.Add(dr("student_id").ToString(),
                                         dr("name").ToString(),
                                         dr("course").ToString(),
                                         dr("batch").ToString())
            End While

        Catch ex As Exception
            MsgBox("Error loading data: " & ex.Message, vbCritical)
        Finally
            If acsconn.State = ConnectionState.Open Then
                acsconn.Close()
            End If
        End Try
    End Sub

    Private Sub txtsearchstudent_payment_Click(sender As Object, e As EventArgs) Handles txtsearchstudent_payment.Click
        txtsearchstudent_payment.Text = ""
        search_student_show_payment.Rows.Clear()
        payment_add.Text = ""
        payment_date.Value = DateTime.Now

    End Sub

    Private Sub btn_save_attendence_Click(sender As Object, e As EventArgs) Handles btn_save_attendence.Click
        Try
            If acsconn.State = ConnectionState.Closed Then
                acsconn.Open()
            End If
            If txtsearchstudent_payment.Text = "" Then
                MsgBox("Please Enter Student ID.", vbExclamation)
                Exit Sub
            End If
            Dim add_payment As String = "INSERT INTO st_payments (student_id,st_name,st_course,payment_date,payment_fees,payment_status)
                                 SELECT student_id, name, course,@payment_date, @payment_fees,@payment_status
                                 FROM students_records
                                 WHERE student_id = @id;"
            Using cmdpay As New MySqlCommand(add_payment, acsconn)
                cmdpay.Parameters.AddWithValue("@id", txtsearchstudent_payment.Text.Trim())
                cmdpay.Parameters.AddWithValue("@payment_date", payment_date.Value.ToString("yyyy-MM-dd"))
                cmdpay.Parameters.AddWithValue("@payment_fees", txt_fees.Text.Trim())
                cmdpay.Parameters.AddWithValue("@payment_status", payment_add.Text.Trim())
                Dim dbcount As Integer = cmdpay.ExecuteNonQuery()
                If dbcount > 0 Then
                    txtsearchstudent_payment.Text = ""
                    search_student_show_payment.Rows.Clear()
                    txt_fees.Text = ""
                    payment_add.Text = ""
                    MsgBox("Payment added Successfully!", vbExclamation)
                Else
                    MsgBox("Failed to add Payment.", vbExclamation)

                End If
            End Using
        Catch ex As Exception
            MsgBox("Error: " & ex.Message, vbCritical)
        Finally
            If acsconn.State = ConnectionState.Open Then
                acsconn.Close()
            End If
        End Try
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
        Payment_Enquiry.Show()
    End Sub

    Private Sub btn_view_attendance_MouseHover(sender As Object, e As EventArgs) Handles btn_view_attendance.MouseHover
        btn_view_attendance.Cursor = Cursors.Hand

    End Sub

    Private Sub btn_view_attendance_MouseLeave(sender As Object, e As EventArgs) Handles btn_view_attendance.MouseLeave
        btn_view_attendance.Cursor = Cursors.Default
    End Sub
End Class