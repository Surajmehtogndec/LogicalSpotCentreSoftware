<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Show_Attendance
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
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Show_Attendance))
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.st_startdate = New System.Windows.Forms.DateTimePicker()
        Me.st_enddate = New System.Windows.Forms.DateTimePicker()
        Me.showall_attendance = New System.Windows.Forms.DataGridView()
        Me.Column1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column6 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.btnShow_atds = New System.Windows.Forms.Button()
        Me.txtsearchstudent = New System.Windows.Forms.TextBox()
        Me.btn_back = New System.Windows.Forms.PictureBox()
        CType(Me.showall_attendance, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btn_back, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 19.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(39, 79)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(326, 45)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "Attendance Enquiry"
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.MidnightBlue
        Me.Panel1.Location = New System.Drawing.Point(38, 180)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(754, 3)
        Me.Panel1.TabIndex = 4
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Segoe UI", 19.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.SystemColors.AppWorkspace
        Me.Label2.Location = New System.Drawing.Point(21, 261)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(109, 45)
        Me.Label2.TabIndex = 6
        Me.Label2.Text = "From:"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Segoe UI", 19.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.SystemColors.AppWorkspace
        Me.Label3.Location = New System.Drawing.Point(518, 261)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(65, 45)
        Me.Label3.TabIndex = 7
        Me.Label3.Text = "To:"
        '
        'st_startdate
        '
        Me.st_startdate.Location = New System.Drawing.Point(29, 326)
        Me.st_startdate.Name = "st_startdate"
        Me.st_startdate.Size = New System.Drawing.Size(250, 22)
        Me.st_startdate.TabIndex = 8
        '
        'st_enddate
        '
        Me.st_enddate.Location = New System.Drawing.Point(526, 326)
        Me.st_enddate.Name = "st_enddate"
        Me.st_enddate.Size = New System.Drawing.Size(250, 22)
        Me.st_enddate.TabIndex = 9
        '
        'showall_attendance
        '
        Me.showall_attendance.AllowUserToAddRows = False
        Me.showall_attendance.AllowUserToDeleteRows = False
        Me.showall_attendance.BackgroundColor = System.Drawing.Color.White
        Me.showall_attendance.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.showall_attendance.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SunkenVertical
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.DarkGray
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.Color.White
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.RoyalBlue
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.showall_attendance.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.showall_attendance.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.showall_attendance.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.Column1, Me.Column2, Me.Column4, Me.Column6, Me.Column3})
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle2.BackColor = System.Drawing.Color.DimGray
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.Color.White
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.DodgerBlue
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.showall_attendance.DefaultCellStyle = DataGridViewCellStyle2
        Me.showall_attendance.GridColor = System.Drawing.Color.White
        Me.showall_attendance.Location = New System.Drawing.Point(144, 468)
        Me.showall_attendance.Name = "showall_attendance"
        Me.showall_attendance.ReadOnly = True
        Me.showall_attendance.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        Me.showall_attendance.RowHeadersWidth = 51
        Me.showall_attendance.RowTemplate.Height = 24
        Me.showall_attendance.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.showall_attendance.Size = New System.Drawing.Size(907, 441)
        Me.showall_attendance.TabIndex = 10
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
        'Column4
        '
        Me.Column4.HeaderText = "Course"
        Me.Column4.MinimumWidth = 6
        Me.Column4.Name = "Column4"
        Me.Column4.ReadOnly = True
        Me.Column4.Width = 125
        '
        'Column6
        '
        Me.Column6.HeaderText = "Date"
        Me.Column6.MinimumWidth = 6
        Me.Column6.Name = "Column6"
        Me.Column6.ReadOnly = True
        Me.Column6.Width = 125
        '
        'Column3
        '
        Me.Column3.HeaderText = "Status"
        Me.Column3.MinimumWidth = 6
        Me.Column3.Name = "Column3"
        Me.Column3.ReadOnly = True
        Me.Column3.Width = 125
        '
        'btnShow_atds
        '
        Me.btnShow_atds.BackColor = System.Drawing.Color.Red
        Me.btnShow_atds.FlatAppearance.BorderSize = 0
        Me.btnShow_atds.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnShow_atds.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btnShow_atds.ForeColor = System.Drawing.Color.White
        Me.btnShow_atds.Location = New System.Drawing.Point(29, 380)
        Me.btnShow_atds.Name = "btnShow_atds"
        Me.btnShow_atds.Size = New System.Drawing.Size(253, 60)
        Me.btnShow_atds.TabIndex = 11
        Me.btnShow_atds.Text = "Search"
        Me.btnShow_atds.UseVisualStyleBackColor = False
        '
        'txtsearchstudent
        '
        Me.txtsearchstudent.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtsearchstudent.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.txtsearchstudent.Location = New System.Drawing.Point(38, 140)
        Me.txtsearchstudent.Multiline = True
        Me.txtsearchstudent.Name = "txtsearchstudent"
        Me.txtsearchstudent.Size = New System.Drawing.Size(754, 40)
        Me.txtsearchstudent.TabIndex = 12
        Me.txtsearchstudent.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'btn_back
        '
        Me.btn_back.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.btn_back.Image = CType(resources.GetObject("btn_back.Image"), System.Drawing.Image)
        Me.btn_back.Location = New System.Drawing.Point(29, 12)
        Me.btn_back.Name = "btn_back"
        Me.btn_back.Size = New System.Drawing.Size(100, 63)
        Me.btn_back.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.btn_back.TabIndex = 14
        Me.btn_back.TabStop = False
        '
        'Show_Attendance
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(1211, 1055)
        Me.Controls.Add(Me.btn_back)
        Me.Controls.Add(Me.txtsearchstudent)
        Me.Controls.Add(Me.btnShow_atds)
        Me.Controls.Add(Me.showall_attendance)
        Me.Controls.Add(Me.st_enddate)
        Me.Controls.Add(Me.st_startdate)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.Label1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.Name = "Show_Attendance"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "LogicalSpot Ahmedgarh"
        CType(Me.showall_attendance, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btn_back, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents st_startdate As DateTimePicker
    Friend WithEvents st_enddate As DateTimePicker
    Friend WithEvents showall_attendance As DataGridView
    Friend WithEvents btnShow_atds As Button
    Friend WithEvents txtsearchstudent As TextBox
    Friend WithEvents Column1 As DataGridViewTextBoxColumn
    Friend WithEvents Column2 As DataGridViewTextBoxColumn
    Friend WithEvents Column4 As DataGridViewTextBoxColumn
    Friend WithEvents Column6 As DataGridViewTextBoxColumn
    Friend WithEvents Column3 As DataGridViewTextBoxColumn
    Friend WithEvents btn_back As PictureBox
End Class
