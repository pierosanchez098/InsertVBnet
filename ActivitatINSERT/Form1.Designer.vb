<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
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

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.lblJoc = New System.Windows.Forms.Label()
        Me.cmbJoc = New System.Windows.Forms.ComboBox()
        Me.lblUsuari = New System.Windows.Forms.Label()
        Me.cmbUsuari = New System.Windows.Forms.ComboBox()
        Me.lblPuntuacio = New System.Windows.Forms.Label()
        Me.cmbPuntuacio = New System.Windows.Forms.NumericUpDown()
        Me.lblComentari = New System.Windows.Forms.Label()
        Me.txtComentari = New System.Windows.Forms.TextBox()
        Me.btnEnviar = New System.Windows.Forms.Button()
        Me.lblResultat = New System.Windows.Forms.Label()
        CType(Me.cmbPuntuacio, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblJoc
        '
        Me.lblJoc.AutoSize = True
        Me.lblJoc.Location = New System.Drawing.Point(198, 87)
        Me.lblJoc.Name = "lblJoc"
        Me.lblJoc.Size = New System.Drawing.Size(27, 13)
        Me.lblJoc.TabIndex = 0
        Me.lblJoc.Text = "Joc:"
        '
        'cmbJoc
        '
        Me.cmbJoc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbJoc.FormattingEnabled = True
        Me.cmbJoc.Location = New System.Drawing.Point(326, 84)
        Me.cmbJoc.Name = "cmbJoc"
        Me.cmbJoc.Size = New System.Drawing.Size(121, 21)
        Me.cmbJoc.TabIndex = 1
        '
        'lblUsuari
        '
        Me.lblUsuari.AutoSize = True
        Me.lblUsuari.Location = New System.Drawing.Point(198, 136)
        Me.lblUsuari.Name = "lblUsuari"
        Me.lblUsuari.Size = New System.Drawing.Size(40, 13)
        Me.lblUsuari.TabIndex = 2
        Me.lblUsuari.Text = "Usuari:"
        '
        'cmbUsuari
        '
        Me.cmbUsuari.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbUsuari.FormattingEnabled = True
        Me.cmbUsuari.Location = New System.Drawing.Point(326, 133)
        Me.cmbUsuari.Name = "cmbUsuari"
        Me.cmbUsuari.Size = New System.Drawing.Size(121, 21)
        Me.cmbUsuari.TabIndex = 3
        '
        'lblPuntuacio
        '
        Me.lblPuntuacio.AutoSize = True
        Me.lblPuntuacio.Location = New System.Drawing.Point(198, 184)
        Me.lblPuntuacio.Name = "lblPuntuacio"
        Me.lblPuntuacio.Size = New System.Drawing.Size(82, 13)
        Me.lblPuntuacio.TabIndex = 4
        Me.lblPuntuacio.Text = "Puntuació (1-5):"
        '
        'cmbPuntuacio
        '
        Me.cmbPuntuacio.Location = New System.Drawing.Point(327, 184)
        Me.cmbPuntuacio.Maximum = New Decimal(New Integer() {5, 0, 0, 0})
        Me.cmbPuntuacio.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        Me.cmbPuntuacio.Name = "cmbPuntuacio"
        Me.cmbPuntuacio.Size = New System.Drawing.Size(120, 20)
        Me.cmbPuntuacio.TabIndex = 5
        Me.cmbPuntuacio.Value = New Decimal(New Integer() {5, 0, 0, 0})
        '
        'lblComentari
        '
        Me.lblComentari.AutoSize = True
        Me.lblComentari.Location = New System.Drawing.Point(198, 234)
        Me.lblComentari.Name = "lblComentari"
        Me.lblComentari.Size = New System.Drawing.Size(57, 13)
        Me.lblComentari.TabIndex = 6
        Me.lblComentari.Text = "Comentari:"
        '
        'txtComentari
        '
        Me.txtComentari.Location = New System.Drawing.Point(326, 231)
        Me.txtComentari.Multiline = True
        Me.txtComentari.Name = "txtComentari"
        Me.txtComentari.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtComentari.Size = New System.Drawing.Size(92, 20)
        Me.txtComentari.TabIndex = 7
        '
        'btnEnviar
        '
        Me.btnEnviar.Location = New System.Drawing.Point(259, 303)
        Me.btnEnviar.Name = "btnEnviar"
        Me.btnEnviar.Size = New System.Drawing.Size(159, 23)
        Me.btnEnviar.TabIndex = 8
        Me.btnEnviar.Text = "Enviar valoración"
        Me.btnEnviar.UseVisualStyleBackColor = True
        '
        'lblResultat
        '
        Me.lblResultat.AutoSize = True
        Me.lblResultat.ForeColor = System.Drawing.SystemColors.ButtonShadow
        Me.lblResultat.Location = New System.Drawing.Point(476, 284)
        Me.lblResultat.Name = "lblResultat"
        Me.lblResultat.Size = New System.Drawing.Size(39, 13)
        Me.lblResultat.TabIndex = 9
        Me.lblResultat.Text = "Label1"
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.lblResultat)
        Me.Controls.Add(Me.btnEnviar)
        Me.Controls.Add(Me.txtComentari)
        Me.Controls.Add(Me.lblComentari)
        Me.Controls.Add(Me.cmbPuntuacio)
        Me.Controls.Add(Me.lblPuntuacio)
        Me.Controls.Add(Me.cmbUsuari)
        Me.Controls.Add(Me.lblUsuari)
        Me.Controls.Add(Me.cmbJoc)
        Me.Controls.Add(Me.lblJoc)
        Me.Name = "Form1"
        Me.Text = "Form1"
        CType(Me.cmbPuntuacio, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblJoc As Label
    Friend WithEvents cmbJoc As ComboBox
    Friend WithEvents lblUsuari As Label
    Friend WithEvents cmbUsuari As ComboBox
    Friend WithEvents lblPuntuacio As Label
    Friend WithEvents cmbPuntuacio As NumericUpDown
    Friend WithEvents lblComentari As Label
    Friend WithEvents txtComentari As TextBox
    Friend WithEvents btnEnviar As Button
    Friend WithEvents lblResultat As Label
End Class
