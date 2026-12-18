<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Main_Menuvb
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Main_Menuvb))
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.btn_add = New System.Windows.Forms.PictureBox()
        Me.btn_attendance = New System.Windows.Forms.PictureBox()
        Me.btn_payment = New System.Windows.Forms.PictureBox()
        Me.btn_certificate = New System.Windows.Forms.PictureBox()
        Me.btn_exit = New System.Windows.Forms.PictureBox()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btn_add, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btn_attendance, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btn_payment, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btn_certificate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btn_exit, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'PictureBox1
        '
        Me.PictureBox1.BackColor = System.Drawing.Color.Transparent
        Me.PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), System.Drawing.Image)
        Me.PictureBox1.Location = New System.Drawing.Point(12, 268)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(631, 131)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.PictureBox1.TabIndex = 1
        Me.PictureBox1.TabStop = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(23, 570)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(321, 20)
        Me.Label1.TabIndex = 2
        Me.Label1.Text = "Designed By LogicalSpot Ahmedgarh"
        '
        'btn_add
        '
        Me.btn_add.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.btn_add.Image = CType(resources.GetObject("btn_add.Image"), System.Drawing.Image)
        Me.btn_add.Location = New System.Drawing.Point(12, 12)
        Me.btn_add.Name = "btn_add"
        Me.btn_add.Size = New System.Drawing.Size(100, 63)
        Me.btn_add.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.btn_add.TabIndex = 4
        Me.btn_add.TabStop = False
        '
        'btn_attendance
        '
        Me.btn_attendance.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.btn_attendance.Image = CType(resources.GetObject("btn_attendance.Image"), System.Drawing.Image)
        Me.btn_attendance.Location = New System.Drawing.Point(141, 12)
        Me.btn_attendance.Name = "btn_attendance"
        Me.btn_attendance.Size = New System.Drawing.Size(100, 63)
        Me.btn_attendance.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.btn_attendance.TabIndex = 5
        Me.btn_attendance.TabStop = False
        '
        'btn_payment
        '
        Me.btn_payment.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.btn_payment.Image = CType(resources.GetObject("btn_payment.Image"), System.Drawing.Image)
        Me.btn_payment.Location = New System.Drawing.Point(274, 12)
        Me.btn_payment.Name = "btn_payment"
        Me.btn_payment.Size = New System.Drawing.Size(100, 63)
        Me.btn_payment.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.btn_payment.TabIndex = 6
        Me.btn_payment.TabStop = False
        '
        'btn_certificate
        '
        Me.btn_certificate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.btn_certificate.Image = CType(resources.GetObject("btn_certificate.Image"), System.Drawing.Image)
        Me.btn_certificate.Location = New System.Drawing.Point(405, 12)
        Me.btn_certificate.Name = "btn_certificate"
        Me.btn_certificate.Size = New System.Drawing.Size(100, 63)
        Me.btn_certificate.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.btn_certificate.TabIndex = 7
        Me.btn_certificate.TabStop = False
        '
        'btn_exit
        '
        Me.btn_exit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.btn_exit.Image = CType(resources.GetObject("btn_exit.Image"), System.Drawing.Image)
        Me.btn_exit.Location = New System.Drawing.Point(534, 527)
        Me.btn_exit.Name = "btn_exit"
        Me.btn_exit.Size = New System.Drawing.Size(100, 63)
        Me.btn_exit.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.btn_exit.TabIndex = 8
        Me.btn_exit.TabStop = False
        '
        'Main_Menuvb
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center
        Me.ClientSize = New System.Drawing.Size(655, 614)
        Me.Controls.Add(Me.btn_exit)
        Me.Controls.Add(Me.btn_certificate)
        Me.Controls.Add(Me.btn_payment)
        Me.Controls.Add(Me.btn_attendance)
        Me.Controls.Add(Me.btn_add)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.PictureBox1)
        Me.DoubleBuffered = True
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.Name = "Main_Menuvb"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "LogicalSpot Ahmedgarh"
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btn_add, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btn_attendance, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btn_payment, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btn_certificate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btn_exit, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Label1 As Label
    Friend WithEvents btn_add As PictureBox
    Friend WithEvents btn_attendance As PictureBox
    Friend WithEvents btn_payment As PictureBox
    Friend WithEvents btn_certificate As PictureBox
    Friend WithEvents btn_exit As PictureBox
End Class
