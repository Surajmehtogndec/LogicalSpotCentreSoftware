<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Add_Attendence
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Add_Attendence))
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtsearchstudent = New System.Windows.Forms.TextBox()
        Me.btnSearch = New System.Windows.Forms.Button()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.btn_save_attendence = New System.Windows.Forms.Button()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.attendence_date = New System.Windows.Forms.DateTimePicker()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.attendence_add = New System.Windows.Forms.ComboBox()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.search_student_show = New System.Windows.Forms.DataGridView()
        Me.Column1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.btn_back = New System.Windows.Forms.PictureBox()
        Me.btn_view_attendance = New System.Windows.Forms.PictureBox()
        CType(Me.search_student_show, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btn_back, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btn_view_attendance, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 19.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(22, 120)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(290, 45)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Attendance Entry"
        '
        'txtsearchstudent
        '
        Me.txtsearchstudent.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtsearchstudent.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.txtsearchstudent.Location = New System.Drawing.Point(42, 193)
        Me.txtsearchstudent.Multiline = True
        Me.txtsearchstudent.Name = "txtsearchstudent"
        Me.txtsearchstudent.Size = New System.Drawing.Size(431, 40)
        Me.txtsearchstudent.TabIndex = 1
        '
        'btnSearch
        '
        Me.btnSearch.BackColor = System.Drawing.Color.Orange
        Me.btnSearch.FlatAppearance.BorderSize = 0
        Me.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSearch.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btnSearch.ForeColor = System.Drawing.Color.White
        Me.btnSearch.Location = New System.Drawing.Point(517, 173)
        Me.btnSearch.Name = "btnSearch"
        Me.btnSearch.Size = New System.Drawing.Size(253, 60)
        Me.btnSearch.TabIndex = 2
        Me.btnSearch.Text = "Search"
        Me.btnSearch.UseVisualStyleBackColor = False
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.BlueViolet
        Me.Panel1.Location = New System.Drawing.Point(42, 233)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(431, 3)
        Me.Panel1.TabIndex = 3
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Segoe UI", 19.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.Black
        Me.Label2.Location = New System.Drawing.Point(22, 280)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(255, 45)
        Me.Label2.TabIndex = 4
        Me.Label2.Text = "Search Student"
        '
        'btn_save_attendence
        '
        Me.btn_save_attendence.BackColor = System.Drawing.Color.LightSlateGray
        Me.btn_save_attendence.FlatAppearance.BorderSize = 0
        Me.btn_save_attendence.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btn_save_attendence.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btn_save_attendence.ForeColor = System.Drawing.Color.White
        Me.btn_save_attendence.Location = New System.Drawing.Point(517, 710)
        Me.btn_save_attendence.Name = "btn_save_attendence"
        Me.btn_save_attendence.Size = New System.Drawing.Size(253, 60)
        Me.btn_save_attendence.TabIndex = 5
        Me.btn_save_attendence.Text = "Save Attendence"
        Me.btn_save_attendence.UseVisualStyleBackColor = False
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(25, 593)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(155, 29)
        Me.Label3.TabIndex = 6
        Me.Label3.Text = "Date Picker"
        '
        'attendence_date
        '
        Me.attendence_date.CustomFormat = """dd/MM/yyyy"""
        Me.attendence_date.Location = New System.Drawing.Point(30, 626)
        Me.attendence_date.Name = "attendence_date"
        Me.attendence_date.Size = New System.Drawing.Size(249, 22)
        Me.attendence_date.TabIndex = 7
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(512, 593)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(91, 29)
        Me.Label4.TabIndex = 8
        Me.Label4.Text = "Status"
        '
        'attendence_add
        '
        Me.attendence_add.BackColor = System.Drawing.Color.WhiteSmoke
        Me.attendence_add.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.attendence_add.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.attendence_add.FormattingEnabled = True
        Me.attendence_add.Items.AddRange(New Object() {"A", "P"})
        Me.attendence_add.Location = New System.Drawing.Point(517, 623)
        Me.attendence_add.Name = "attendence_add"
        Me.attendence_add.Size = New System.Drawing.Size(253, 28)
        Me.attendence_add.TabIndex = 9
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.Color.Green
        Me.Panel2.Location = New System.Drawing.Point(30, 328)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(330, 3)
        Me.Panel2.TabIndex = 4
        '
        'search_student_show
        '
        Me.search_student_show.AllowUserToAddRows = False
        Me.search_student_show.AllowUserToDeleteRows = False
        Me.search_student_show.BackgroundColor = System.Drawing.Color.White
        Me.search_student_show.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.search_student_show.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.DarkViolet
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.Color.White
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.DarkOrange
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.search_student_show.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.search_student_show.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.search_student_show.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.Column1, Me.Column2, Me.Column3, Me.Column4})
        Me.search_student_show.GridColor = System.Drawing.Color.LawnGreen
        Me.search_student_show.Location = New System.Drawing.Point(30, 370)
        Me.search_student_show.Name = "search_student_show"
        Me.search_student_show.ReadOnly = True
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.Color.DarkViolet
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.Color.White
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.Orange
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.search_student_show.RowHeadersDefaultCellStyle = DataGridViewCellStyle2
        Me.search_student_show.RowHeadersWidth = 51
        DataGridViewCellStyle3.BackColor = System.Drawing.Color.DodgerBlue
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.Color.White
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.RoyalBlue
        Me.search_student_show.RowsDefaultCellStyle = DataGridViewCellStyle3
        Me.search_student_show.RowTemplate.Height = 24
        Me.search_student_show.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.search_student_show.Size = New System.Drawing.Size(740, 210)
        Me.search_student_show.TabIndex = 10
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
        'btn_back
        '
        Me.btn_back.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.btn_back.Image = CType(resources.GetObject("btn_back.Image"), System.Drawing.Image)
        Me.btn_back.Location = New System.Drawing.Point(30, 24)
        Me.btn_back.Name = "btn_back"
        Me.btn_back.Size = New System.Drawing.Size(100, 63)
        Me.btn_back.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.btn_back.TabIndex = 13
        Me.btn_back.TabStop = False
        '
        'btn_view_attendance
        '
        Me.btn_view_attendance.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.btn_view_attendance.Image = CType(resources.GetObject("btn_view_attendance.Image"), System.Drawing.Image)
        Me.btn_view_attendance.Location = New System.Drawing.Point(634, 24)
        Me.btn_view_attendance.Name = "btn_view_attendance"
        Me.btn_view_attendance.Size = New System.Drawing.Size(100, 63)
        Me.btn_view_attendance.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.btn_view_attendance.TabIndex = 14
        Me.btn_view_attendance.TabStop = False
        '
        'Add_Attendence
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(782, 838)
        Me.Controls.Add(Me.btn_view_attendance)
        Me.Controls.Add(Me.btn_back)
        Me.Controls.Add(Me.search_student_show)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.attendence_add)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.attendence_date)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.btn_save_attendence)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.btnSearch)
        Me.Controls.Add(Me.txtsearchstudent)
        Me.Controls.Add(Me.Label1)
        Me.ForeColor = System.Drawing.Color.Black
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.Name = "Add_Attendence"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "LogicalSpot Ahmedgarh"
        CType(Me.search_student_show, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btn_back, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btn_view_attendance, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents txtsearchstudent As TextBox
    Friend WithEvents btnSearch As Button
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label2 As Label
    Friend WithEvents btn_save_attendence As Button
    Friend WithEvents Label3 As Label
    Friend WithEvents attendence_date As DateTimePicker
    Friend WithEvents Label4 As Label
    Friend WithEvents attendence_add As ComboBox
    Friend WithEvents Panel2 As Panel
    Friend WithEvents search_student_show As DataGridView
    Friend WithEvents Column1 As DataGridViewTextBoxColumn
    Friend WithEvents Column2 As DataGridViewTextBoxColumn
    Friend WithEvents Column3 As DataGridViewTextBoxColumn
    Friend WithEvents Column4 As DataGridViewTextBoxColumn
    Friend WithEvents btn_back As PictureBox
    Friend WithEvents btn_view_attendance As PictureBox
End Class
