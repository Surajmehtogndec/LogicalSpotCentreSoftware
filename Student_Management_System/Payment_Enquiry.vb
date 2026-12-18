
Imports MySql.Data.MySqlClient
Public Class Payment_Enquiry
    Private Sub Payment_Enquiry_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dbconn()
        txtsearchstudent.Focus()
        txtsearchstudent.TabIndex = 1
    End Sub

    Private Sub btnSearch_payment_Click(sender As Object, e As EventArgs) Handles btnSearch_payment.Click
        Try
            Dim searchstudent As String = txtsearchstudent.Text.Trim()
            If searchstudent = "" Then
                MsgBox("Please Enter Student ID.", vbExclamation)
                Exit Sub
            End If
            If acsconn.State = ConnectionState.Closed Then
                acsconn.Open()
            End If
            Dim searchbyid As String = "SELECT * FROM st_payments WHERE student_id=@id"
            Dim cmdshow As New MySqlCommand(searchbyid, acsconn)
            cmdshow.Parameters.AddWithValue("@id", searchstudent)
            Dim dr As MySqlDataReader = cmdshow.ExecuteReader()
            If dr.Read() Then
                dr.Close()
                ' sirf usi student ka data grid me dikhana
                loadstudent(searchstudent)
            Else
                MsgBox("No payment records found with this ID.", vbInformation)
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
            Dim showdata As String = "SELECT student_id, st_name, st_course,payment_date,payment_fees,payment_status
                                  FROM st_payments
                                  WHERE  student_id=@id;"
            Dim cmdshow As New MySqlCommand(showdata, acsconn)
            cmdshow.Parameters.AddWithValue("@id", studentId)

            Dim dr As MySqlDataReader = cmdshow.ExecuteReader()

            While dr.Read()
                search_student_show.Rows.Add(dr("student_id").ToString(),
                                             dr("st_name").ToString(),
                                            dr("st_course").ToString(),
                                        Convert.ToDateTime(dr("payment_date")).ToString("yyyy-MM-dd"),
                                        dr("payment_fees").ToString(),
                                        dr("payment_status").ToString())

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
    Private Sub btn_back_Click(sender As Object, e As EventArgs) Handles btn_back.Click
        Me.Hide()
        FeeEntry.Show()
    End Sub

    Private Sub btn_back_MouseHover(sender As Object, e As EventArgs) Handles btn_back.MouseHover
        btn_back.Cursor = Cursors.Hand
    End Sub

    Private Sub btn_back_MouseLeave(sender As Object, e As EventArgs) Handles btn_back.MouseLeave
        btn_back.Cursor = Cursors.Default
    End Sub
End Class