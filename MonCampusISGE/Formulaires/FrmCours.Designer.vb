<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmCours
    Inherits FrmBaseCampus

    'Form remplace la méthode Dispose pour nettoyer la liste des composants.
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

    'Requise par le Concepteur Windows Form
    Private components As System.ComponentModel.IContainer

    'REMARQUE : la procédure suivante est requise par le Concepteur Windows Form
    'Elle peut être modifiée à l'aide du Concepteur Windows Form.
    'Ne la modifiez pas à l'aide de l'éditeur de code.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.lblMatiere = New System.Windows.Forms.Label()
        Me.cboMatiere = New System.Windows.Forms.ComboBox()
        Me.lblJour = New System.Windows.Forms.Label()
        Me.cboJour = New System.Windows.Forms.ComboBox()
        Me.lblDebut = New System.Windows.Forms.Label()
        Me.dtpDebut = New System.Windows.Forms.DateTimePicker()
        Me.lblFin = New System.Windows.Forms.Label()
        Me.dtpFin = New System.Windows.Forms.DateTimePicker()
        Me.lblSalle = New System.Windows.Forms.Label()
        Me.txtSalle = New System.Windows.Forms.TextBox()
        Me.lblRegle = New System.Windows.Forms.Label()
        Me.btnEnregistrer = New System.Windows.Forms.Button()
        Me.btnAnnuler = New System.Windows.Forms.Button()
        Me.errSaisie = New System.Windows.Forms.ErrorProvider(Me.components)
        CType(Me.errSaisie, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblMatiere
        '
        Me.lblMatiere.Location = New System.Drawing.Point(30, 96)
        Me.lblMatiere.Text = "Matière"
        Me.lblMatiere.AutoSize = True
        Me.lblMatiere.Name = "lblMatiere"
        '
        'cboMatiere
        '
        Me.cboMatiere.Location = New System.Drawing.Point(160, 93)
        Me.cboMatiere.Size = New System.Drawing.Size(280, 25)
        Me.cboMatiere.FormattingEnabled = True
        Me.cboMatiere.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboMatiere.Name = "cboMatiere"
        Me.cboMatiere.TabIndex = 0
        '
        'lblJour
        '
        Me.lblJour.Location = New System.Drawing.Point(30, 134)
        Me.lblJour.Text = "Jour"
        Me.lblJour.AutoSize = True
        Me.lblJour.Name = "lblJour"
        '
        'cboJour
        '
        Me.cboJour.Location = New System.Drawing.Point(160, 131)
        Me.cboJour.Size = New System.Drawing.Size(180, 25)
        Me.cboJour.FormattingEnabled = True
        Me.cboJour.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboJour.Name = "cboJour"
        Me.cboJour.TabIndex = 1
        '
        'lblDebut
        '
        Me.lblDebut.Location = New System.Drawing.Point(30, 172)
        Me.lblDebut.Text = "Heure de début"
        Me.lblDebut.AutoSize = True
        Me.lblDebut.Name = "lblDebut"
        '
        'dtpDebut
        '
        Me.dtpDebut.Location = New System.Drawing.Point(160, 169)
        Me.dtpDebut.Size = New System.Drawing.Size(100, 25)
        Me.dtpDebut.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpDebut.CustomFormat = "HH:mm"
        Me.dtpDebut.ShowUpDown = True
        Me.dtpDebut.Name = "dtpDebut"
        Me.dtpDebut.TabIndex = 2
        '
        'lblFin
        '
        Me.lblFin.Location = New System.Drawing.Point(30, 210)
        Me.lblFin.Text = "Heure de fin"
        Me.lblFin.AutoSize = True
        Me.lblFin.Name = "lblFin"
        '
        'dtpFin
        '
        Me.dtpFin.Location = New System.Drawing.Point(160, 207)
        Me.dtpFin.Size = New System.Drawing.Size(100, 25)
        Me.dtpFin.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpFin.CustomFormat = "HH:mm"
        Me.dtpFin.ShowUpDown = True
        Me.dtpFin.Name = "dtpFin"
        Me.dtpFin.TabIndex = 3
        '
        'lblSalle
        '
        Me.lblSalle.Location = New System.Drawing.Point(30, 248)
        Me.lblSalle.Text = "Salle"
        Me.lblSalle.AutoSize = True
        Me.lblSalle.Name = "lblSalle"
        '
        'txtSalle
        '
        Me.txtSalle.Location = New System.Drawing.Point(160, 245)
        Me.txtSalle.Size = New System.Drawing.Size(280, 25)
        Me.txtSalle.Name = "txtSalle"
        Me.txtSalle.TabIndex = 4
        '
        'lblRegle
        '
        Me.lblRegle.Location = New System.Drawing.Point(160, 278)
        Me.lblRegle.Size = New System.Drawing.Size(280, 22)
        Me.lblRegle.Text = "Entre 07:00 et 20:00, sans chevaucher un autre cours."
        Me.lblRegle.AutoSize = False
        Me.lblRegle.ForeColor = System.Drawing.Color.Gray
        Me.lblRegle.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Italic)
        Me.lblRegle.Name = "lblRegle"
        '
        'btnEnregistrer
        '
        Me.btnEnregistrer.Location = New System.Drawing.Point(160, 330)
        Me.btnEnregistrer.Size = New System.Drawing.Size(135, 38)
        Me.btnEnregistrer.Text = "Enregistrer"
        Me.btnEnregistrer.UseVisualStyleBackColor = False
        Me.btnEnregistrer.Name = "btnEnregistrer"
        Me.btnEnregistrer.TabIndex = 5
        '
        'btnAnnuler
        '
        Me.btnAnnuler.Location = New System.Drawing.Point(305, 330)
        Me.btnAnnuler.Size = New System.Drawing.Size(135, 38)
        Me.btnAnnuler.Text = "Annuler"
        Me.btnAnnuler.UseVisualStyleBackColor = False
        Me.btnAnnuler.Name = "btnAnnuler"
        Me.btnAnnuler.TabIndex = 6
        '
        'errSaisie
        '
        Me.errSaisie.ContainerControl = Me
        Me.errSaisie.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink
        '
        'FrmCours
        '
        Me.AcceptButton = Me.btnEnregistrer
        Me.CancelButton = Me.btnAnnuler
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 17.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(480, 400)
        Me.Controls.Add(Me.lblMatiere)
        Me.Controls.Add(Me.cboMatiere)
        Me.Controls.Add(Me.lblJour)
        Me.Controls.Add(Me.cboJour)
        Me.Controls.Add(Me.lblDebut)
        Me.Controls.Add(Me.dtpDebut)
        Me.Controls.Add(Me.lblFin)
        Me.Controls.Add(Me.dtpFin)
        Me.Controls.Add(Me.lblSalle)
        Me.Controls.Add(Me.txtSalle)
        Me.Controls.Add(Me.lblRegle)
        Me.Controls.Add(Me.btnEnregistrer)
        Me.Controls.Add(Me.btnAnnuler)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.75!)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmCours"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.SymboleFenetre = MonCampusISGE.SymboleAkan.Nkyinkyim
        Me.TitreFenetre = "Cours"
        Me.Text = "Cours - MonCampus ISGE"
        CType(Me.errSaisie, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblMatiere As System.Windows.Forms.Label
    Friend WithEvents cboMatiere As System.Windows.Forms.ComboBox
    Friend WithEvents lblJour As System.Windows.Forms.Label
    Friend WithEvents cboJour As System.Windows.Forms.ComboBox
    Friend WithEvents lblDebut As System.Windows.Forms.Label
    Friend WithEvents dtpDebut As System.Windows.Forms.DateTimePicker
    Friend WithEvents lblFin As System.Windows.Forms.Label
    Friend WithEvents dtpFin As System.Windows.Forms.DateTimePicker
    Friend WithEvents lblSalle As System.Windows.Forms.Label
    Friend WithEvents txtSalle As System.Windows.Forms.TextBox
    Friend WithEvents lblRegle As System.Windows.Forms.Label
    Friend WithEvents btnEnregistrer As System.Windows.Forms.Button
    Friend WithEvents btnAnnuler As System.Windows.Forms.Button
    Friend WithEvents errSaisie As System.Windows.Forms.ErrorProvider

End Class
