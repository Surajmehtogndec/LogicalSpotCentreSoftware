<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Student_Information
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Student_Information))
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.btnview = New System.Windows.Forms.Button()
        Me.btnclear = New System.Windows.Forms.Button()
        Me.btn_save = New System.Windows.Forms.Button()
        Me.txtbatch = New System.Windows.Forms.ComboBox()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.txtcourseduration = New System.Windows.Forms.ComboBox()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.txtaddress = New System.Windows.Forms.TextBox()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.txtcourse = New System.Windows.Forms.ComboBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.txtstudentid = New System.Windows.Forms.TextBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.txtqualification = New System.Windows.Forms.TextBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.txtmobilenumber = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.txtaadharnumber = New System.Windows.Forms.TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.gendertransgender = New System.Windows.Forms.RadioButton()
        Me.genderfemale = New System.Windows.Forms.RadioButton()
        Me.gendermale = New System.Windows.Forms.RadioButton()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.txtdateofbirth = New System.Windows.Forms.DateTimePicker()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtstdmothername = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtstdfathername = New System.Windows.Forms.TextBox()
        Me.txtstdname = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.btn_back = New System.Windows.Forms.PictureBox()
        Me.GroupBox1.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btn_back, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.btnview)
        Me.GroupBox1.Controls.Add(Me.btnclear)
        Me.GroupBox1.Controls.Add(Me.btn_save)
        Me.GroupBox1.Controls.Add(Me.txtbatch)
        Me.GroupBox1.Controls.Add(Me.Label13)
        Me.GroupBox1.Controls.Add(Me.txtcourseduration)
        Me.GroupBox1.Controls.Add(Me.Label12)
        Me.GroupBox1.Controls.Add(Me.txtaddress)
        Me.GroupBox1.Controls.Add(Me.Label11)
        Me.GroupBox1.Controls.Add(Me.txtcourse)
        Me.GroupBox1.Controls.Add(Me.Label10)
        Me.GroupBox1.Controls.Add(Me.txtstudentid)
        Me.GroupBox1.Controls.Add(Me.Label9)
        Me.GroupBox1.Controls.Add(Me.txtqualification)
        Me.GroupBox1.Controls.Add(Me.Label8)
        Me.GroupBox1.Controls.Add(Me.txtmobilenumber)
        Me.GroupBox1.Controls.Add(Me.Label7)
        Me.GroupBox1.Controls.Add(Me.txtaadharnumber)
        Me.GroupBox1.Controls.Add(Me.Label6)
        Me.GroupBox1.Controls.Add(Me.gendertransgender)
        Me.GroupBox1.Controls.Add(Me.genderfemale)
        Me.GroupBox1.Controls.Add(Me.gendermale)
        Me.GroupBox1.Controls.Add(Me.Label5)
        Me.GroupBox1.Controls.Add(Me.txtdateofbirth)
        Me.GroupBox1.Controls.Add(Me.Label4)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.txtstdmothername)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.txtstdfathername)
        Me.GroupBox1.Controls.Add(Me.txtstdname)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Dock = System.Windows.Forms.DockStyle.Right
        Me.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.GroupBox1.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox1.ForeColor = System.Drawing.SystemColors.AppWorkspace
        Me.GroupBox1.Location = New System.Drawing.Point(263, 0)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(1639, 1033)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "ADD/UPDATE/DELETE"
        '
        'btnview
        '
        Me.btnview.BackColor = System.Drawing.Color.DimGray
        Me.btnview.FlatAppearance.BorderSize = 0
        Me.btnview.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnview.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnview.ForeColor = System.Drawing.Color.White
        Me.btnview.Location = New System.Drawing.Point(1125, 846)
        Me.btnview.Name = "btnview"
        Me.btnview.Size = New System.Drawing.Size(438, 51)
        Me.btnview.TabIndex = 35
        Me.btnview.Text = "View"
        Me.btnview.UseVisualStyleBackColor = False
        '
        'btnclear
        '
        Me.btnclear.BackColor = System.Drawing.Color.Red
        Me.btnclear.FlatAppearance.BorderSize = 0
        Me.btnclear.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnclear.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnclear.ForeColor = System.Drawing.Color.White
        Me.btnclear.Location = New System.Drawing.Point(581, 846)
        Me.btnclear.Name = "btnclear"
        Me.btnclear.Size = New System.Drawing.Size(438, 51)
        Me.btnclear.TabIndex = 34
        Me.btnclear.Text = "Clear"
        Me.btnclear.UseVisualStyleBackColor = False
        '
        'btn_save
        '
        Me.btn_save.BackColor = System.Drawing.Color.DodgerBlue
        Me.btn_save.FlatAppearance.BorderSize = 0
        Me.btn_save.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btn_save.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_save.ForeColor = System.Drawing.Color.White
        Me.btn_save.Location = New System.Drawing.Point(29, 846)
        Me.btn_save.Name = "btn_save"
        Me.btn_save.Size = New System.Drawing.Size(438, 51)
        Me.btn_save.TabIndex = 33
        Me.btn_save.Text = "Save"
        Me.btn_save.UseVisualStyleBackColor = False
        '
        'txtbatch
        '
        Me.txtbatch.FormattingEnabled = True
        Me.txtbatch.Items.AddRange(New Object() {"Morning Time ", "Evening Time"})
        Me.txtbatch.Location = New System.Drawing.Point(590, 617)
        Me.txtbatch.Name = "txtbatch"
        Me.txtbatch.Size = New System.Drawing.Size(438, 28)
        Me.txtbatch.TabIndex = 32
        Me.txtbatch.Text = "Student Batch"
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label13.Location = New System.Drawing.Point(585, 576)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(85, 29)
        Me.Label13.TabIndex = 31
        Me.Label13.Text = "Batch:"
        '
        'txtcourseduration
        '
        Me.txtcourseduration.FormattingEnabled = True
        Me.txtcourseduration.Items.AddRange(New Object() {"6 Months", "3 Months", "2 Months"})
        Me.txtcourseduration.Location = New System.Drawing.Point(590, 530)
        Me.txtcourseduration.Name = "txtcourseduration"
        Me.txtcourseduration.Size = New System.Drawing.Size(438, 28)
        Me.txtcourseduration.TabIndex = 30
        Me.txtcourseduration.Text = "Course Duration"
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label12.Location = New System.Drawing.Point(585, 488)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(115, 29)
        Me.Label12.TabIndex = 29
        Me.Label12.Text = "Duration:"
        '
        'txtaddress
        '
        Me.txtaddress.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtaddress.Location = New System.Drawing.Point(1125, 427)
        Me.txtaddress.Multiline = True
        Me.txtaddress.Name = "txtaddress"
        Me.txtaddress.Size = New System.Drawing.Size(438, 218)
        Me.txtaddress.TabIndex = 28
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.Location = New System.Drawing.Point(1124, 395)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(113, 29)
        Me.Label11.TabIndex = 27
        Me.Label11.Text = "Address:"
        '
        'txtcourse
        '
        Me.txtcourse.FormattingEnabled = True
        Me.txtcourse.Items.AddRange(New Object() {"VB.Net", "C#", "C & C++", "Java", "Python", "Ruby", "ASP.Net", "PHP", "Boostrap 4", "HTML CSS JS", "Andriod", "Swift", "My SQL", "SQL Server", "MS Access", "SQL Lite", "Basic Computer", "Hardware & Networking", "Flash 5", "Photoshop PS", "Core Draw"})
        Me.txtcourse.Location = New System.Drawing.Point(590, 442)
        Me.txtcourse.Name = "txtcourse"
        Me.txtcourse.Size = New System.Drawing.Size(438, 28)
        Me.txtcourse.TabIndex = 26
        Me.txtcourse.Text = "Student Course"
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.Location = New System.Drawing.Point(585, 395)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(101, 29)
        Me.Label10.TabIndex = 25
        Me.Label10.Text = "Course:"
        '
        'txtstudentid
        '
        Me.txtstudentid.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtstudentid.Location = New System.Drawing.Point(1125, 308)
        Me.txtstudentid.Multiline = True
        Me.txtstudentid.Name = "txtstudentid"
        Me.txtstudentid.Size = New System.Drawing.Size(438, 57)
        Me.txtstudentid.TabIndex = 24
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.Location = New System.Drawing.Point(1120, 276)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(138, 29)
        Me.Label9.TabIndex = 23
        Me.Label9.Text = "Student ID:"
        '
        'txtqualification
        '
        Me.txtqualification.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtqualification.Location = New System.Drawing.Point(590, 309)
        Me.txtqualification.Multiline = True
        Me.txtqualification.Name = "txtqualification"
        Me.txtqualification.Size = New System.Drawing.Size(438, 57)
        Me.txtqualification.TabIndex = 22
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.Location = New System.Drawing.Point(585, 277)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(160, 29)
        Me.Label8.TabIndex = 21
        Me.Label8.Text = "Qualification:"
        '
        'txtmobilenumber
        '
        Me.txtmobilenumber.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtmobilenumber.Location = New System.Drawing.Point(1125, 206)
        Me.txtmobilenumber.Multiline = True
        Me.txtmobilenumber.Name = "txtmobilenumber"
        Me.txtmobilenumber.Size = New System.Drawing.Size(438, 57)
        Me.txtmobilenumber.TabIndex = 20
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(1124, 173)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(134, 29)
        Me.Label7.TabIndex = 19
        Me.Label7.Text = "Mobile No:"
        '
        'txtaadharnumber
        '
        Me.txtaadharnumber.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtaadharnumber.Location = New System.Drawing.Point(590, 204)
        Me.txtaadharnumber.Multiline = True
        Me.txtaadharnumber.Name = "txtaadharnumber"
        Me.txtaadharnumber.Size = New System.Drawing.Size(438, 57)
        Me.txtaadharnumber.TabIndex = 18
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(585, 173)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(140, 29)
        Me.Label6.TabIndex = 17
        Me.Label6.Text = "Aadhar No:"
        '
        'gendertransgender
        '
        Me.gendertransgender.AutoSize = True
        Me.gendertransgender.Location = New System.Drawing.Point(138, 367)
        Me.gendertransgender.Name = "gendertransgender"
        Me.gendertransgender.Size = New System.Drawing.Size(135, 24)
        Me.gendertransgender.TabIndex = 16
        Me.gendertransgender.TabStop = True
        Me.gendertransgender.Text = "Transgender"
        Me.gendertransgender.UseVisualStyleBackColor = True
        '
        'genderfemale
        '
        Me.genderfemale.AutoSize = True
        Me.genderfemale.Location = New System.Drawing.Point(138, 322)
        Me.genderfemale.Name = "genderfemale"
        Me.genderfemale.Size = New System.Drawing.Size(91, 24)
        Me.genderfemale.TabIndex = 15
        Me.genderfemale.TabStop = True
        Me.genderfemale.Text = "Female"
        Me.genderfemale.UseVisualStyleBackColor = True
        '
        'gendermale
        '
        Me.gendermale.AutoSize = True
        Me.gendermale.Location = New System.Drawing.Point(138, 282)
        Me.gendermale.Name = "gendermale"
        Me.gendermale.Size = New System.Drawing.Size(70, 24)
        Me.gendermale.TabIndex = 14
        Me.gendermale.TabStop = True
        Me.gendermale.Text = "Male"
        Me.gendermale.UseVisualStyleBackColor = True
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(24, 247)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(103, 29)
        Me.Label5.TabIndex = 13
        Me.Label5.Text = "Gender:"
        '
        'txtdateofbirth
        '
        Me.txtdateofbirth.Location = New System.Drawing.Point(29, 206)
        Me.txtdateofbirth.Name = "txtdateofbirth"
        Me.txtdateofbirth.Size = New System.Drawing.Size(438, 26)
        Me.txtdateofbirth.TabIndex = 12
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(24, 173)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(165, 29)
        Me.Label4.TabIndex = 11
        Me.Label4.Text = "Date Of Birth:"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(1120, 62)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(173, 29)
        Me.Label3.TabIndex = 10
        Me.Label3.Text = "Mother Name:"
        '
        'txtstdmothername
        '
        Me.txtstdmothername.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtstdmothername.Location = New System.Drawing.Point(1125, 94)
        Me.txtstdmothername.Multiline = True
        Me.txtstdmothername.Name = "txtstdmothername"
        Me.txtstdmothername.Size = New System.Drawing.Size(438, 57)
        Me.txtstdmothername.TabIndex = 9
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(585, 62)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(167, 29)
        Me.Label2.TabIndex = 8
        Me.Label2.Text = "Father Name:"
        '
        'txtstdfathername
        '
        Me.txtstdfathername.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtstdfathername.Location = New System.Drawing.Point(590, 94)
        Me.txtstdfathername.Multiline = True
        Me.txtstdfathername.Name = "txtstdfathername"
        Me.txtstdfathername.Size = New System.Drawing.Size(438, 57)
        Me.txtstdfathername.TabIndex = 7
        '
        'txtstdname
        '
        Me.txtstdname.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtstdname.Location = New System.Drawing.Point(29, 94)
        Me.txtstdname.Multiline = True
        Me.txtstdname.Name = "txtstdname"
        Me.txtstdname.Size = New System.Drawing.Size(438, 57)
        Me.txtstdname.TabIndex = 6
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(24, 62)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(88, 29)
        Me.Label1.TabIndex = 5
        Me.Label1.Text = "Name:"
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), System.Drawing.Image)
        Me.PictureBox1.Location = New System.Drawing.Point(68, 308)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(307, 328)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.PictureBox1.TabIndex = 11
        Me.PictureBox1.TabStop = False
        '
        'btn_back
        '
        Me.btn_back.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.btn_back.Image = CType(resources.GetObject("btn_back.Image"), System.Drawing.Image)
        Me.btn_back.Location = New System.Drawing.Point(42, 12)
        Me.btn_back.Name = "btn_back"
        Me.btn_back.Size = New System.Drawing.Size(100, 63)
        Me.btn_back.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.btn_back.TabIndex = 12
        Me.btn_back.TabStop = False
        '
        'Student_Information
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(1902, 1033)
        Me.Controls.Add(Me.btn_back)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.GroupBox1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.Name = "Student_Information"
        Me.Text = "LogicalSpot Ahmedgah"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btn_back, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents Label1 As Label
    Friend WithEvents txtstdfathername As TextBox
    Friend WithEvents txtstdname As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents txtstdmothername As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Label4 As Label
    Friend WithEvents txtdateofbirth As DateTimePicker
    Friend WithEvents Label5 As Label
    Friend WithEvents gendertransgender As RadioButton
    Friend WithEvents genderfemale As RadioButton
    Friend WithEvents gendermale As RadioButton
    Friend WithEvents Label6 As Label
    Friend WithEvents txtmobilenumber As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents txtaadharnumber As TextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents txtstudentid As TextBox
    Friend WithEvents Label9 As Label
    Friend WithEvents txtqualification As TextBox
    Friend WithEvents Label10 As Label
    Friend WithEvents txtcourse As ComboBox
    Friend WithEvents txtaddress As TextBox
    Friend WithEvents Label11 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents txtcourseduration As ComboBox
    Friend WithEvents Label13 As Label
    Friend WithEvents txtbatch As ComboBox
    Friend WithEvents btn_save As Button
    Friend WithEvents btnclear As Button
    Friend WithEvents btnview As Button
    Friend WithEvents btn_back As PictureBox
End Class
