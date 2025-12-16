<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
        components = New ComponentModel.Container()
        Panel1 = New Panel()
        Label8 = New Label()
        Label1 = New Label()
        Label2 = New Label()
        TextBox1 = New TextBox()
        TextBox2 = New TextBox()
        Label3 = New Label()
        Label4 = New Label()
        Label5 = New Label()
        PictureBox1 = New PictureBox()
        PictureBox2 = New PictureBox()
        Label6 = New Label()
        Label7 = New Label()
        Button1 = New Button()
        Button2 = New Button()
        Button3 = New Button()
        Timer1 = New Timer(components)
        Button4 = New Button()
        Panel2 = New Panel()
        Panel3 = New Panel()
        Label9 = New Label()
        Panel1.SuspendLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        Panel2.SuspendLayout()
        Panel3.SuspendLayout()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.MistyRose
        Panel1.Controls.Add(Label9)
        Panel1.Controls.Add(Label8)
        Panel1.Location = New Point(-2, 0)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(809, 65)
        Panel1.TabIndex = 0
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Font = New Font("Century Gothic", 16.2F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label8.ForeColor = Color.DeepPink
        Label8.Location = New Point(22, 20)
        Label8.Name = "Label8"
        Label8.Size = New Size(332, 34)
        Label8.TabIndex = 0
        Label8.Text = "ROLL THE DICE TO PLAY!"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Century Gothic", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(118, 88)
        Label1.Name = "Label1"
        Label1.Size = New Size(183, 27)
        Label1.TabIndex = 1
        Label1.Text = "PLAYER 1 NAME"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Century Gothic", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(534, 88)
        Label2.Name = "Label2"
        Label2.Size = New Size(183, 27)
        Label2.TabIndex = 2
        Label2.Text = "PLAYER 2 NAME"
        ' 
        ' TextBox1
        ' 
        TextBox1.Font = New Font("Century Gothic", 13.8F, FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        TextBox1.Location = New Point(92, 129)
        TextBox1.Name = "TextBox1"
        TextBox1.Size = New Size(232, 36)
        TextBox1.TabIndex = 3
        ' 
        ' TextBox2
        ' 
        TextBox2.Font = New Font("Century Gothic", 13.8F, FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        TextBox2.Location = New Point(506, 129)
        TextBox2.Name = "TextBox2"
        TextBox2.Size = New Size(232, 36)
        TextBox2.TabIndex = 4
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Century Gothic", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(74, 219)
        Label3.Name = "Label3"
        Label3.Size = New Size(32, 27)
        Label3.TabIndex = 5
        Label3.Text = "--"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Century Gothic", 13.8F, FontStyle.Bold)
        Label4.Location = New Point(141, 37)
        Label4.Name = "Label4"
        Label4.Size = New Size(32, 27)
        Label4.TabIndex = 6
        Label4.Text = "--"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.BackColor = Color.Transparent
        Label5.Font = New Font("Century Gothic", 13.8F, FontStyle.Bold)
        Label5.Location = New Point(151, 37)
        Label5.Name = "Label5"
        Label5.Size = New Size(32, 27)
        Label5.TabIndex = 7
        Label5.Text = "--"
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Location = New Point(35, 77)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(245, 243)
        PictureBox1.TabIndex = 8
        PictureBox1.TabStop = False
        ' 
        ' PictureBox2
        ' 
        PictureBox2.Location = New Point(38, 77)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(245, 243)
        PictureBox2.TabIndex = 9
        PictureBox2.TabStop = False
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Century Gothic", 13.8F, FontStyle.Bold)
        Label6.Location = New Point(35, 338)
        Label6.Name = "Label6"
        Label6.Size = New Size(100, 27)
        Label6.TabIndex = 10
        Label6.Text = "Player 1"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Century Gothic", 13.8F, FontStyle.Bold)
        Label7.Location = New Point(38, 338)
        Label7.Name = "Label7"
        Label7.Size = New Size(100, 27)
        Label7.TabIndex = 11
        Label7.Text = "Player 2"
        ' 
        ' Button1
        ' 
        Button1.BackColor = Color.Lavender
        Button1.Font = New Font("Century Gothic", 16.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Button1.ForeColor = Color.DeepPink
        Button1.Location = New Point(109, 678)
        Button1.Name = "Button1"
        Button1.Size = New Size(193, 80)
        Button1.TabIndex = 12
        Button1.Text = "Roll"
        Button1.UseVisualStyleBackColor = False
        ' 
        ' Button2
        ' 
        Button2.BackColor = Color.MistyRose
        Button2.Font = New Font("Century Gothic", 16.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Button2.ForeColor = Color.Red
        Button2.Location = New Point(308, 678)
        Button2.Name = "Button2"
        Button2.Size = New Size(193, 80)
        Button2.TabIndex = 13
        Button2.Text = "Stop"
        Button2.UseVisualStyleBackColor = False
        ' 
        ' Button3
        ' 
        Button3.BackColor = Color.PaleGreen
        Button3.Font = New Font("Century Gothic", 16.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Button3.ForeColor = Color.DarkGreen
        Button3.Location = New Point(507, 678)
        Button3.Name = "Button3"
        Button3.Size = New Size(193, 80)
        Button3.TabIndex = 14
        Button3.Text = "Exit"
        Button3.UseVisualStyleBackColor = False
        ' 
        ' Timer1
        ' 
        ' 
        ' Button4
        ' 
        Button4.BackColor = Color.White
        Button4.Font = New Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Button4.ForeColor = Color.HotPink
        Button4.Location = New Point(360, 167)
        Button4.Name = "Button4"
        Button4.Size = New Size(116, 39)
        Button4.TabIndex = 15
        Button4.Text = "Register"
        Button4.UseVisualStyleBackColor = False
        ' 
        ' Panel2
        ' 
        Panel2.BackColor = Color.LightPink
        Panel2.Controls.Add(Label4)
        Panel2.Controls.Add(Label6)
        Panel2.Controls.Add(PictureBox1)
        Panel2.Location = New Point(74, 276)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(304, 382)
        Panel2.TabIndex = 16
        ' 
        ' Panel3
        ' 
        Panel3.BackColor = Color.LightPink
        Panel3.Controls.Add(Label7)
        Panel3.Controls.Add(Label5)
        Panel3.Controls.Add(PictureBox2)
        Panel3.Location = New Point(434, 276)
        Panel3.Name = "Panel3"
        Panel3.Size = New Size(304, 382)
        Panel3.TabIndex = 17
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Font = New Font("Century Gothic", 12F, FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label9.ForeColor = Color.DeepPink
        Label9.Location = New Point(495, 42)
        Label9.Name = "Label9"
        Label9.Size = New Size(314, 23)
        Label9.TabIndex = 1
        Label9.Text = "Created By: Juilian Iris Frondozo"
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.LavenderBlush
        ClientSize = New Size(809, 791)
        Controls.Add(Button4)
        Controls.Add(Button3)
        Controls.Add(Button2)
        Controls.Add(Button1)
        Controls.Add(Label3)
        Controls.Add(TextBox2)
        Controls.Add(TextBox1)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(Panel1)
        Controls.Add(Panel2)
        Controls.Add(Panel3)
        Name = "Form1"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Dice Game"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        Panel2.ResumeLayout(False)
        Panel2.PerformLayout()
        Panel3.ResumeLayout(False)
        Panel3.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents TextBox2 As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Button1 As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents Button3 As Button
    Friend WithEvents Timer1 As Timer
    Friend WithEvents Button4 As Button
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Panel3 As Panel
    Friend WithEvents Label8 As Label
    Friend WithEvents Label9 As Label

End Class
