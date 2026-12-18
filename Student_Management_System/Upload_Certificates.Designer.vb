<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Upload_Certificates
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Upload_Certificates))
        Dim DataGridViewCellStyle7 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle8 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle9 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.btn_back = New System.Windows.Forms.PictureBox()
        Me.btn_view_attendance = New System.Windows.Forms.PictureBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.txtsearchstudent = New System.Windows.Forms.TextBox()
        Me.btnSearch = New System.Windows.Forms.Button()
        Me.search_student_show = New System.Windows.Forms.DataGridView()
        Me.Column1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.certificate_date = New System.Windows.Forms.DateTimePicker()
        Me.OpenFileDialog1 = New System.Windows.Forms.OpenFileDialog()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.certificate_path = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.certificate_status = New System.Windows.Forms.ComboBox()
        Me.btn_upload_certificate = New System.Windows.Forms.Button()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.certificate_number = New System.Windows.Forms.TextBox()
        CType(Me.btn_back, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btn_view_attendance, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.search_student_show, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'btn_back
        '
        Me.btn_back.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.btn_back.Image = CType(resources.GetObject("btn_back.Image"), System.Drawing.Image)
        Me.btn_back.Location = New System.Drawing.Point(21, 12)
        Me.btn_back.Name = "btn_back"
        Me.btn_back.Size = New System.Drawing.Size(100, 63)
        Me.btn_back.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.btn_back.TabIndex = 14
        Me.btn_back.TabStop = False
        '
        'btn_view_attendance
        '
        Me.btn_view_attendance.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.btn_view_attendance.Image = CType(resources.GetObject("btn_view_attendance.Image"), System.Drawing.Image)
        Me.btn_view_attendance.Location = New System.Drawing.Point(655, 12)
        Me.btn_view_attendance.Name = "btn_view_attendance"
        Me.btn_view_attendance.Size = New System.Drawing.Size(100, 63)
        Me.btn_view_attendance.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.btn_view_attendance.TabIndex = 15
        Me.btn_view_attendance.TabStop = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 19.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(13, 117)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(302, 45)
        Me.Label1.TabIndex = 16
        Me.Label1.Text = "Certificate Upload"
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.BlueViolet
        Me.Panel1.Location = New System.Drawing.Point(21, 222)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(431, 3)
        Me.Panel1.TabIndex = 17
        '
        'txtsearchstudent
        '
        Me.txtsearchstudent.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtsearchstudent.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.txtsearchstudent.Location = New System.Drawing.Point(21, 182)
        Me.txtsearchstudent.Multiline = True
        Me.txtsearchstudent.Name = "txtsearchstudent"
        Me.txtsearchstudent.Size = New System.Drawing.Size(431, 40)
        Me.txtsearchstudent.TabIndex = 1
        Me.txtsearchstudent.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'btnSearch
        '
        Me.btnSearch.BackColor = System.Drawing.Color.Orange
        Me.btnSearch.FlatAppearance.BorderSize = 0
        Me.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSearch.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btnSearch.ForeColor = System.Drawing.Color.White
        Me.btnSearch.Location = New System.Drawing.Point(488, 165)
        Me.btnSearch.Name = "btnSearch"
        Me.btnSearch.Size = New System.Drawing.Size(253, 60)
        Me.btnSearch.TabIndex = 18
        Me.btnSearch.Text = "Search"
        Me.btnSearch.UseVisualStyleBackColor = False
        '
        'search_student_show
        '
        Me.search_student_show.AllowUserToAddRows = False
        Me.search_student_show.AllowUserToDeleteRows = False
        Me.search_student_show.BackgroundColor = System.Drawing.Color.White
        Me.search_student_show.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.search_student_show.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
        DataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle7.BackColor = System.Drawing.Color.DarkViolet
        DataGridViewCellStyle7.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle7.ForeColor = System.Drawing.Color.White
        DataGridViewCellStyle7.SelectionBackColor = System.Drawing.Color.DarkOrange
        DataGridViewCellStyle7.SelectionForeColor = System.Drawing.Color.White
        DataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.search_student_show.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle7
        Me.search_student_show.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.search_student_show.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.Column1, Me.Column2, Me.Column3, Me.Column4})
        Me.search_student_show.GridColor = System.Drawing.Color.LawnGreen
        Me.search_student_show.Location = New System.Drawing.Point(21, 265)
        Me.search_student_show.Name = "search_student_show"
        Me.search_student_show.ReadOnly = True
        DataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle8.BackColor = System.Drawing.Color.DarkViolet
        DataGridViewCellStyle8.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle8.ForeColor = System.Drawing.Color.White
        DataGridViewCellStyle8.SelectionBackColor = System.Drawing.Color.Orange
        DataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.search_student_show.RowHeadersDefaultCellStyle = DataGridViewCellStyle8
        Me.search_student_show.RowHeadersWidth = 51
        DataGridViewCellStyle9.BackColor = System.Drawing.Color.DodgerBlue
        DataGridViewCellStyle9.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle9.ForeColor = System.Drawing.Color.White
        DataGridViewCellStyle9.SelectionBackColor = System.Drawing.Color.RoyalBlue
        Me.search_student_show.RowsDefaultCellStyle = DataGridViewCellStyle9
        Me.search_student_show.RowTemplate.Height = 24
        Me.search_student_show.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.search_student_show.Size = New System.Drawing.Size(740, 210)
        Me.search_student_show.TabIndex = 19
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
        Me.Column4.HeaderText = "Duration"
        Me.Column4.MinimumWidth = 6
        Me.Column4.Name = "Column4"
        Me.Column4.ReadOnly = True
        Me.Column4.Width = 125
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(16, 532)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(143, 29)
        Me.Label3.TabIndex = 20
        Me.Label3.Text = "Issue Date"
        '
        'certificate_date
        '
        Me.certificate_date.CustomFormat = """dd/MM/yyyy"""
        Me.certificate_date.Location = New System.Drawing.Point(21, 564)
        Me.certificate_date.Name = "certificate_date"
        Me.certificate_date.Size = New System.Drawing.Size(249, 22)
        Me.certificate_date.TabIndex = 21
        '
        'OpenFileDialog1
        '
        Me.OpenFileDialog1.FileName = "OpenFileDialog1"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(16, 616)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(138, 29)
        Me.Label5.TabIndex = 22
        Me.Label5.Text = "Certificate"
        '
        'certificate_path
        '
        Me.certificate_path.AllowDrop = True
        Me.certificate_path.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.certificate_path.Location = New System.Drawing.Point(21, 648)
        Me.certificate_path.Multiline = True
        Me.certificate_path.Name = "certificate_path"
        Me.certificate_path.ReadOnly = True
        Me.certificate_path.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.certificate_path.Size = New System.Drawing.Size(250, 48)
        Me.certificate_path.TabIndex = 0
        Me.certificate_path.TabStop = False
        Me.certificate_path.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(506, 636)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(91, 29)
        Me.Label4.TabIndex = 24
        Me.Label4.Text = "Status"
        '
        'certificate_status
        '
        Me.certificate_status.BackColor = System.Drawing.Color.WhiteSmoke
        Me.certificate_status.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.certificate_status.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.certificate_status.FormattingEnabled = True
        Me.certificate_status.Items.AddRange(New Object() {"Issue", "Pending"})
        Me.certificate_status.Location = New System.Drawing.Point(502, 668)
        Me.certificate_status.Name = "certificate_status"
        Me.certificate_status.Size = New System.Drawing.Size(253, 28)
        Me.certificate_status.TabIndex = 25
        '
        'btn_upload_certificate
        '
        Me.btn_upload_certificate.BackColor = System.Drawing.Color.LightSlateGray
        Me.btn_upload_certificate.FlatAppearance.BorderSize = 0
        Me.btn_upload_certificate.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btn_upload_certificate.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btn_upload_certificate.ForeColor = System.Drawing.Color.White
        Me.btn_upload_certificate.Location = New System.Drawing.Point(21, 745)
        Me.btn_upload_certificate.Name = "btn_upload_certificate"
        Me.btn_upload_certificate.Size = New System.Drawing.Size(734, 60)
        Me.btn_upload_certificate.TabIndex = 26
        Me.btn_upload_certificate.Text = "Upload Certificate"
        Me.btn_upload_certificate.UseVisualStyleBackColor = False
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(506, 532)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(188, 29)
        Me.Label2.TabIndex = 27
        Me.Label2.Text = "Certificate No."
        '
        'certificate_number
        '
        Me.certificate_number.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.certificate_number.Location = New System.Drawing.Point(505, 564)
        Me.certificate_number.Multiline = True
        Me.certificate_number.Name = "certificate_number"
        Me.certificate_number.Size = New System.Drawing.Size(250, 48)
        Me.certificate_number.TabIndex = 28
        Me.certificate_number.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Upload_Certificates
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(782, 838)
        Me.Controls.Add(Me.certificate_number)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.btn_upload_certificate)
        Me.Controls.Add(Me.certificate_status)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.certificate_path)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.certificate_date)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.search_student_show)
        Me.Controls.Add(Me.btnSearch)
        Me.Controls.Add(Me.txtsearchstudent)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.btn_view_attendance)
        Me.Controls.Add(Me.btn_back)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.Name = "Upload_Certificates"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "LogicalSpot Ahmedgarh"
        CType(Me.btn_back, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btn_view_attendance, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.search_student_show, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents btn_back As PictureBox
    Friend WithEvents btn_view_attendance As PictureBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents txtsearchstudent As TextBox
    Friend WithEvents btnSearch As Button
    Friend WithEvents search_student_show As DataGridView
    Friend WithEvents Column1 As DataGridViewTextBoxColumn
    Friend WithEvents Column2 As DataGridViewTextBoxColumn
    Friend WithEvents Column3 As DataGridViewTextBoxColumn
    Friend WithEvents Column4 As DataGridViewTextBoxColumn
    Friend WithEvents Label3 As Label
    Friend WithEvents certificate_date As DateTimePicker
    Friend WithEvents OpenFileDialog1 As OpenFileDialog
    Friend WithEvents Label5 As Label
    Friend WithEvents certificate_path As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents certificate_status As ComboBox
    Friend WithEvents btn_upload_certificate As Button
    Friend WithEvents Label2 As Label
    Friend WithEvents certificate_number As TextBox
End Class
