<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FeeEntry
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FeeEntry))
        Me.Label1 = New System.Windows.Forms.Label()
        Me.btnSearch_payment = New System.Windows.Forms.Button()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.txtsearchstudent_payment = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.search_student_show_payment = New System.Windows.Forms.DataGridView()
        Me.Column1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.payment_add = New System.Windows.Forms.ComboBox()
        Me.btn_save_attendence = New System.Windows.Forms.Button()
        Me.payment_date = New System.Windows.Forms.DateTimePicker()
        Me.txt_fees = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.btn_back = New System.Windows.Forms.PictureBox()
        Me.btn_view_attendance = New System.Windows.Forms.PictureBox()
        CType(Me.search_student_show_payment, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btn_back, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btn_view_attendance, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 19.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(13, 88)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(248, 45)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "Payment Entry"
        '
        'btnSearch_payment
        '
        Me.btnSearch_payment.BackColor = System.Drawing.Color.Red
        Me.btnSearch_payment.FlatAppearance.BorderSize = 0
        Me.btnSearch_payment.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSearch_payment.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btnSearch_payment.ForeColor = System.Drawing.Color.White
        Me.btnSearch_payment.Location = New System.Drawing.Point(517, 138)
        Me.btnSearch_payment.Name = "btnSearch_payment"
        Me.btnSearch_payment.Size = New System.Drawing.Size(253, 60)
        Me.btnSearch_payment.TabIndex = 3
        Me.btnSearch_payment.Text = "Search"
        Me.btnSearch_payment.UseVisualStyleBackColor = False
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.BlueViolet
        Me.Panel1.Location = New System.Drawing.Point(21, 198)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(431, 3)
        Me.Panel1.TabIndex = 4
        '
        'txtsearchstudent_payment
        '
        Me.txtsearchstudent_payment.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtsearchstudent_payment.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.txtsearchstudent_payment.Location = New System.Drawing.Point(20, 158)
        Me.txtsearchstudent_payment.Multiline = True
        Me.txtsearchstudent_payment.Name = "txtsearchstudent_payment"
        Me.txtsearchstudent_payment.Size = New System.Drawing.Size(431, 40)
        Me.txtsearchstudent_payment.TabIndex = 1
        Me.txtsearchstudent_payment.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Segoe UI", 19.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.Black
        Me.Label2.Location = New System.Drawing.Point(13, 239)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(255, 45)
        Me.Label2.TabIndex = 6
        Me.Label2.Text = "Search Student"
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.Color.Green
        Me.Panel2.Location = New System.Drawing.Point(20, 297)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(330, 3)
        Me.Panel2.TabIndex = 7
        '
        'search_student_show_payment
        '
        Me.search_student_show_payment.AllowUserToAddRows = False
        Me.search_student_show_payment.AllowUserToDeleteRows = False
        Me.search_student_show_payment.BackgroundColor = System.Drawing.Color.White
        Me.search_student_show_payment.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.search_student_show_payment.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.DimGray
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.Color.White
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.DarkOrange
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.search_student_show_payment.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.search_student_show_payment.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.search_student_show_payment.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.Column1, Me.Column2, Me.Column3, Me.Column4})
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.Color.DimGray
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.Color.White
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.Red
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.search_student_show_payment.DefaultCellStyle = DataGridViewCellStyle2
        Me.search_student_show_payment.GridColor = System.Drawing.Color.Red
        Me.search_student_show_payment.Location = New System.Drawing.Point(21, 334)
        Me.search_student_show_payment.Name = "search_student_show_payment"
        Me.search_student_show_payment.ReadOnly = True
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.Color.DimGray
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.Color.White
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.Orange
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.search_student_show_payment.RowHeadersDefaultCellStyle = DataGridViewCellStyle3
        Me.search_student_show_payment.RowHeadersWidth = 51
        DataGridViewCellStyle4.BackColor = System.Drawing.Color.DodgerBlue
        DataGridViewCellStyle4.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle4.ForeColor = System.Drawing.Color.White
        DataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.RoyalBlue
        Me.search_student_show_payment.RowsDefaultCellStyle = DataGridViewCellStyle4
        Me.search_student_show_payment.RowTemplate.Height = 24
        Me.search_student_show_payment.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.search_student_show_payment.Size = New System.Drawing.Size(740, 164)
        Me.search_student_show_payment.TabIndex = 11
        '
        'Column1
        '
        Me.Column1.HeaderText = "ID"
        Me.Column1.MinimumWidth = 6
        Me.Column1.Name = "Column1"
        Me.Column1.ReadOnly = True
        Me.Column1.Width = 125
        '
        'Column2
        '
        Me.Column2.HeaderText = "Name"
        Me.Column2.MinimumWidth = 6
        Me.Column2.Name = "Column2"
        Me.Column2.ReadOnly = True
        Me.Column2.Width = 125
        '
        'Column3
        '
        Me.Column3.HeaderText = "Course"
        Me.Column3.MinimumWidth = 6
        Me.Column3.Name = "Column3"
        Me.Column3.ReadOnly = True
        Me.Column3.Width = 125
        '
        'Column4
        '
        Me.Column4.HeaderText = "Batch"
        Me.Column4.MinimumWidth = 6
        Me.Column4.Name = "Column4"
        Me.Column4.ReadOnly = True
        Me.Column4.Width = 125
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(16, 564)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(189, 29)
        Me.Label3.TabIndex = 12
        Me.Label3.Text = "Choose Month"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(512, 628)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(91, 29)
        Me.Label4.TabIndex = 14
        Me.Label4.Text = "Status"
        '
        'payment_add
        '
        Me.payment_add.BackColor = System.Drawing.Color.WhiteSmoke
        Me.payment_add.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.payment_add.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.payment_add.FormattingEnabled = True
        Me.payment_add.Items.AddRange(New Object() {"Yes", "No"})
        Me.payment_add.Location = New System.Drawing.Point(517, 660)
        Me.payment_add.Name = "payment_add"
        Me.payment_add.Size = New System.Drawing.Size(253, 28)
        Me.payment_add.TabIndex = 15
        '
        'btn_save_attendence
        '
        Me.btn_save_attendence.BackColor = System.Drawing.Color.LightSlateGray
        Me.btn_save_attendence.FlatAppearance.BorderSize = 0
        Me.btn_save_attendence.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btn_save_attendence.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btn_save_attendence.ForeColor = System.Drawing.Color.White
        Me.btn_save_attendence.Location = New System.Drawing.Point(508, 739)
        Me.btn_save_attendence.Name = "btn_save_attendence"
        Me.btn_save_attendence.Size = New System.Drawing.Size(253, 60)
        Me.btn_save_attendence.TabIndex = 16
        Me.btn_save_attendence.Text = "OK"
        Me.btn_save_attendence.UseVisualStyleBackColor = False
        '
        'payment_date
        '
        Me.payment_date.CustomFormat = """dd/MM/yyyy"""
        Me.payment_date.Location = New System.Drawing.Point(21, 596)
        Me.payment_date.Name = "payment_date"
        Me.payment_date.Size = New System.Drawing.Size(249, 22)
        Me.payment_date.TabIndex = 17
        '
        'txt_fees
        '
        Me.txt_fees.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_fees.Location = New System.Drawing.Point(20, 684)
        Me.txt_fees.Multiline = True
        Me.txt_fees.Name = "txt_fees"
        Me.txt_fees.Size = New System.Drawing.Size(250, 48)
        Me.txt_fees.TabIndex = 18
        Me.txt_fees.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(16, 652)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(121, 29)
        Me.Label5.TabIndex = 19
        Me.Label5.Text = "Payment"
        '
        'btn_back
        '
        Me.btn_back.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.btn_back.Image = CType(resources.GetObject("btn_back.Image"), System.Drawing.Image)
        Me.btn_back.Location = New System.Drawing.Point(21, 12)
        Me.btn_back.Name = "btn_back"
        Me.btn_back.Size = New System.Drawing.Size(100, 63)
        Me.btn_back.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.btn_back.TabIndex = 21
        Me.btn_back.TabStop = False
        '
        'btn_view_attendance
        '
        Me.btn_view_attendance.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.btn_view_attendance.Image = CType(resources.GetObject("btn_view_attendance.Image"), System.Drawing.Image)
        Me.btn_view_attendance.Location = New System.Drawing.Point(647, 12)
        Me.btn_view_attendance.Name = "btn_view_attendance"
        Me.btn_view_attendance.Size = New System.Drawing.Size(100, 63)
        Me.btn_view_attendance.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.btn_view_attendance.TabIndex = 22
        Me.btn_view_attendance.TabStop = False
        '
        'FeeEntry
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(782, 838)
        Me.Controls.Add(Me.btn_view_attendance)
        Me.Controls.Add(Me.btn_back)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.txt_fees)
        Me.Controls.Add(Me.payment_date)
        Me.Controls.Add(Me.btn_save_attendence)
        Me.Controls.Add(Me.payment_add)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.search_student_show_payment)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.txtsearchstudent_payment)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.btnSearch_payment)
        Me.Controls.Add(Me.Label1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "FeeEntry"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "LogicalSpot Ahmedgarh"
        CType(Me.search_student_show_payment, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btn_back, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btn_view_attendance, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents btnSearch_payment As Button
    Friend WithEvents Panel1 As Panel
    Friend WithEvents txtsearchstudent_payment As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Panel2 As Panel
    Friend WithEvents search_student_show_payment As DataGridView
    Friend WithEvents Column1 As DataGridViewTextBoxColumn
    Friend WithEvents Column2 As DataGridViewTextBoxColumn
    Friend WithEvents Column3 As DataGridViewTextBoxColumn
    Friend WithEvents Column4 As DataGridViewTextBoxColumn
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents payment_add As ComboBox
    Friend WithEvents btn_save_attendence As Button
    Friend WithEvents payment_date As DateTimePicker
    Friend WithEvents txt_fees As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents btn_back As PictureBox
    Friend WithEvents btn_view_attendance As PictureBox
End Class
