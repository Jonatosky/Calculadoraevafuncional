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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        txtDisplay = New TextBox()
        btn1 = New Button()
        btn2 = New Button()
        btn3 = New Button()
        btn4 = New Button()
        btn5 = New Button()
        btn6 = New Button()
        btn7 = New Button()
        btn8 = New Button()
        btn9 = New Button()
        btn0 = New Button()
        btnSuma = New Button()
        btnResta = New Button()
        btnMult = New Button()
        btnDiv = New Button()
        btnIgual = New Button()
        PictureBox1 = New PictureBox()
        btnClear = New Button()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' txtDisplay
        ' 
        txtDisplay.Location = New Point(166, 148)
        txtDisplay.Name = "txtDisplay"
        txtDisplay.ReadOnly = True
        txtDisplay.Size = New Size(241, 27)
        txtDisplay.TabIndex = 0
        ' 
        ' btn1
        ' 
        btn1.Location = New Point(109, 313)
        btn1.Name = "btn1"
        btn1.Size = New Size(94, 29)
        btn1.TabIndex = 1
        btn1.Text = "1"
        btn1.UseVisualStyleBackColor = True
        ' 
        ' btn2
        ' 
        btn2.Location = New Point(229, 313)
        btn2.Name = "btn2"
        btn2.Size = New Size(94, 29)
        btn2.TabIndex = 2
        btn2.Text = "2"
        btn2.UseVisualStyleBackColor = True
        ' 
        ' btn3
        ' 
        btn3.Location = New Point(352, 313)
        btn3.Name = "btn3"
        btn3.Size = New Size(94, 29)
        btn3.TabIndex = 3
        btn3.Text = "3"
        btn3.UseVisualStyleBackColor = True
        ' 
        ' btn4
        ' 
        btn4.Location = New Point(109, 264)
        btn4.Name = "btn4"
        btn4.Size = New Size(94, 29)
        btn4.TabIndex = 4
        btn4.Text = "4"
        btn4.UseVisualStyleBackColor = True
        ' 
        ' btn5
        ' 
        btn5.Location = New Point(229, 264)
        btn5.Name = "btn5"
        btn5.Size = New Size(94, 29)
        btn5.TabIndex = 5
        btn5.Text = "5"
        btn5.UseVisualStyleBackColor = True
        ' 
        ' btn6
        ' 
        btn6.Location = New Point(352, 264)
        btn6.Name = "btn6"
        btn6.Size = New Size(94, 29)
        btn6.TabIndex = 6
        btn6.Text = "6"
        btn6.UseVisualStyleBackColor = True
        ' 
        ' btn7
        ' 
        btn7.Location = New Point(109, 216)
        btn7.Name = "btn7"
        btn7.Size = New Size(94, 29)
        btn7.TabIndex = 7
        btn7.Text = "7"
        btn7.UseVisualStyleBackColor = True
        ' 
        ' btn8
        ' 
        btn8.Location = New Point(229, 216)
        btn8.Name = "btn8"
        btn8.Size = New Size(94, 29)
        btn8.TabIndex = 8
        btn8.Text = "8"
        btn8.UseVisualStyleBackColor = True
        ' 
        ' btn9
        ' 
        btn9.Location = New Point(352, 216)
        btn9.Name = "btn9"
        btn9.Size = New Size(94, 29)
        btn9.TabIndex = 9
        btn9.Text = "9"
        btn9.UseVisualStyleBackColor = True
        ' 
        ' btn0
        ' 
        btn0.Location = New Point(229, 363)
        btn0.Name = "btn0"
        btn0.Size = New Size(94, 29)
        btn0.TabIndex = 10
        btn0.Text = "0"
        btn0.UseVisualStyleBackColor = True
        ' 
        ' btnSuma
        ' 
        btnSuma.Location = New Point(488, 216)
        btnSuma.Name = "btnSuma"
        btnSuma.Size = New Size(94, 29)
        btnSuma.TabIndex = 11
        btnSuma.Text = "+"
        btnSuma.UseVisualStyleBackColor = True
        ' 
        ' btnResta
        ' 
        btnResta.Location = New Point(493, 264)
        btnResta.Name = "btnResta"
        btnResta.Size = New Size(94, 29)
        btnResta.TabIndex = 12
        btnResta.Text = "-"
        btnResta.UseVisualStyleBackColor = True
        ' 
        ' btnMult
        ' 
        btnMult.Location = New Point(488, 313)
        btnMult.Name = "btnMult"
        btnMult.Size = New Size(94, 29)
        btnMult.TabIndex = 13
        btnMult.Text = "*"
        btnMult.UseVisualStyleBackColor = True
        ' 
        ' btnDiv
        ' 
        btnDiv.Location = New Point(493, 360)
        btnDiv.Name = "btnDiv"
        btnDiv.Size = New Size(94, 29)
        btnDiv.TabIndex = 14
        btnDiv.Text = "/"
        btnDiv.UseVisualStyleBackColor = True
        ' 
        ' btnIgual
        ' 
        btnIgual.Location = New Point(493, 409)
        btnIgual.Name = "btnIgual"
        btnIgual.Size = New Size(94, 29)
        btnIgual.TabIndex = 15
        btnIgual.Text = "="
        btnIgual.UseVisualStyleBackColor = True
        ' 
        ' PictureBox1
        ' 
        PictureBox1.BackColor = SystemColors.ActiveCaption
        PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), Image)
        PictureBox1.Location = New Point(185, 52)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(197, 63)
        PictureBox1.SizeMode = PictureBoxSizeMode.AutoSize
        PictureBox1.TabIndex = 16
        PictureBox1.TabStop = False
        ' 
        ' btnClear
        ' 
        btnClear.Location = New Point(357, 408)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(94, 29)
        btnClear.TabIndex = 17
        btnClear.Text = "C"
        btnClear.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(btnClear)
        Controls.Add(PictureBox1)
        Controls.Add(btnIgual)
        Controls.Add(btnDiv)
        Controls.Add(btnMult)
        Controls.Add(btnResta)
        Controls.Add(btnSuma)
        Controls.Add(btn0)
        Controls.Add(btn9)
        Controls.Add(btn8)
        Controls.Add(btn7)
        Controls.Add(btn6)
        Controls.Add(btn5)
        Controls.Add(btn4)
        Controls.Add(btn3)
        Controls.Add(btn2)
        Controls.Add(btn1)
        Controls.Add(txtDisplay)
        FormBorderStyle = FormBorderStyle.Fixed3D
        Name = "Form1"
        Text = "CalculadoraEva"
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents txtDisplay As TextBox
    Friend WithEvents btn1 As Button
    Friend WithEvents btn2 As Button
    Friend WithEvents btn3 As Button
    Friend WithEvents btn4 As Button
    Friend WithEvents btn5 As Button
    Friend WithEvents btn6 As Button
    Friend WithEvents btn7 As Button
    Friend WithEvents btn8 As Button
    Friend WithEvents btn9 As Button
    Friend WithEvents btn0 As Button
    Friend WithEvents btnSuma As Button
    Friend WithEvents btnResta As Button
    Friend WithEvents btnMult As Button
    Friend WithEvents btnDiv As Button
    Friend WithEvents btnIgual As Button
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents btnClear As Button

End Class
