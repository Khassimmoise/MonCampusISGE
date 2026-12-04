<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmTache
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
        Me.lblTitre = New System.Windows.Forms.Label()
        Me.txtTitre = New System.Windows.Forms.TextBox()
        Me.lblTypeTache = New System.Windows.Forms.Label()
        Me.cboTypeTache = New System.Windows.Forms.ComboBox()
        Me.lblMatiere = New System.Windows.Forms.Label()
        Me.cboMatiere = New System.Windows.Forms.ComboBox()
        Me.lblDateLimite = New System.Windows.Forms.Label()
        Me.dtpDateLimite = New System.Windows.Forms.DateTimePicker()
        Me.lblPriorite = New System.Windows.Forms.Label()
        Me.cboPriorite = New System.Windows.Forms.ComboBox()
        Me.chkTerminee = New System.Windows.Forms.CheckBox()
        Me.btnEnregistrer = New System.Windows.Forms.Button()
        Me.btnAnnuler = New System.Windows.Forms.Button()
        Me.errSaisie = New System.Windows.Forms.ErrorProvider(Me.components)
        CType(Me.errSaisie, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblTitre
        '
        Me.lblTitre.Location = New System.Drawing.Point(30, 96)
        Me.lblTitre.Text = "Titre"
        Me.lblTitre.AutoSize = True
        Me.lblTitre.Name = "lblTitre"
        '
        'txtTitre
        '
        Me.txtTitre.Location = New System.Drawing.Point(170, 93)
        Me.txtTitre.Size = New System.Drawing.Size(310, 25)
        Me.txtTitre.Name = "txtTitre"
        Me.txtTitre.TabIndex = 0
        '
        'lblTypeTache
        '
        Me.lblTypeTache.Location = New System.Drawing.Point(30, 134)
        Me.lblTypeTache.Text = "Type"
        Me.lblTypeTache.AutoSize = True
        Me.lblTypeTache.Name = "lblTypeTache"
        '
        'cboTypeTache
        '
        Me.cboTypeTache.Location = New System.Drawing.Point(170, 131)
        Me.cboTypeTache.Size = New System.Drawing.Size(180, 25)
        Me.cboTypeTache.FormattingEnabled = True
        Me.cboTypeTache.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboTypeTache.Name = "cboTypeTache"
        Me.cboTypeTache.TabIndex = 1
        '
        'lblMatiere
        '
        Me.lblMatiere.Location = New System.Drawing.Point(30, 172)
        Me.lblMatiere.Text = "Matière"
        Me.lblMatiere.AutoSize = True
        Me.lblMatiere.Name = "lblMatiere"
        '
        'cboMatiere
        '
        Me.cboMatiere.Location = New System.Drawing.Point(170, 169)
        Me.cboMatiere.Size = New System.Drawing.Size(310, 25)
        Me.cboMatiere.FormattingEnabled = True
        Me.cboMatiere.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboMatiere.Name = "cboMatiere"
        Me.cboMatiere.TabIndex = 2
        '
        'lblDateLimite
        '
        Me.lblDateLimite.Location = New System.Drawing.Point(30, 210)
        Me.lblDateLimite.Text = "Date limite"
        Me.lblDateLimite.AutoSize = True
        Me.lblDateLimite.Name = "lblDateLimite"
        '
        'dtpDateLimite
        '
        Me.dtpDateLimite.Location = New System.Drawing.Point(170, 207)
        Me.dtpDateLimite.Size = New System.Drawing.Size(180, 25)
        Me.dtpDateLimite.Format = System.Windows.Forms.DateTimePickerFormat.Short
        Me.dtpDateLimite.Name = "dtpDateLimite"
        Me.dtpDateLimite.TabIndex = 3
        '
        'lblPriorite
        '
        Me.lblPriorite.Location = New System.Drawing.Point(30, 248)
        Me.lblPriorite.Text = "Priorité"
        Me.lblPriorite.AutoSize = True
        Me.lblPriorite.Name = "lblPriorite"
        '
        'cboPriorite
        '
        Me.cboPriorite.Location = New System.Drawing.Point(170, 245)
        Me.cboPriorite.Size = New System.Drawing.Size(180, 25)
        Me.cboPriorite.FormattingEnabled = True
        Me.cboPriorite.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboPriorite.Name = "cboPriorite"
        Me.cboPriorite.TabIndex = 4
        '
        'chkTerminee
        '
        Me.chkTerminee.Location = New System.Drawing.Point(170, 282)
        Me.chkTerminee.Text = "Tâche terminée"
        Me.chkTerminee.AutoSize = True
        Me.chkTerminee.UseVisualStyleBackColor = True
        Me.chkTerminee.Name = "chkTerminee"
        Me.chkTerminee.TabIndex = 5
        '
        'btnEnregistrer
        '
        Me.btnEnregistrer.Location = New System.Drawing.Point(170, 330)
        Me.btnEnregistrer.Size = New System.Drawing.Size(150, 38)
        Me.btnEnregistrer.Text = "Enregistrer"
        Me.btnEnregistrer.UseVisualStyleBackColor = False
        Me.btnEnregistrer.Name = "btnEnregistrer"
        Me.btnEnregistrer.TabIndex = 6
        '
        'btnAnnuler
        '
        Me.btnAnnuler.Location = New System.Drawing.Point(330, 330)
        Me.btnAnnuler.Size = New System.Drawing.Size(150, 38)
        Me.btnAnnuler.Text = "Annuler"
        Me.btnAnnuler.UseVisualStyleBackColor = False
        Me.btnAnnuler.Name = "btnAnnuler"
        Me.btnAnnuler.TabIndex = 7
        '
        'errSaisie
        '
        Me.errSaisie.ContainerControl = Me
        Me.errSaisie.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink
        '
        'FrmTache
        '
        Me.AcceptButton = Me.btnEnregistrer
        Me.CancelButton = Me.btnAnnuler
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 17.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(520, 400)
        Me.Controls.Add(Me.lblTitre)
        Me.Controls.Add(Me.txtTitre)
        Me.Controls.Add(Me.lblTypeTache)
        Me.Controls.Add(Me.cboTypeTache)
        Me.Controls.Add(Me.lblMatiere)
        Me.Controls.Add(Me.cboMatiere)
        Me.Controls.Add(Me.lblDateLimite)
        Me.Controls.Add(Me.dtpDateLimite)
        Me.Controls.Add(Me.lblPriorite)
        Me.Controls.Add(Me.cboPriorite)
        Me.Controls.Add(Me.chkTerminee)
        Me.Controls.Add(Me.btnEnregistrer)
        Me.Controls.Add(Me.btnAnnuler)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.75!)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmTache"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.SymboleFenetre = MonCampusISGE.SymboleAkan.DameDame
        Me.TitreFenetre = "Tâche"
        Me.Text = "Tâche - MonCampus ISGE"
        CType(Me.errSaisie, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblTitre As System.Windows.Forms.Label
    Friend WithEvents txtTitre As System.Windows.Forms.TextBox
    Friend WithEvents lblTypeTache As System.Windows.Forms.Label
    Friend WithEvents cboTypeTache As System.Windows.Forms.ComboBox
    Friend WithEvents lblMatiere As System.Windows.Forms.Label
    Friend WithEvents cboMatiere As System.Windows.Forms.ComboBox
    Friend WithEvents lblDateLimite As System.Windows.Forms.Label
    Friend WithEvents dtpDateLimite As System.Windows.Forms.DateTimePicker
    Friend WithEvents lblPriorite As System.Windows.Forms.Label
    Friend WithEvents cboPriorite As System.Windows.Forms.ComboBox
    Friend WithEvents chkTerminee As System.Windows.Forms.CheckBox
    Friend WithEvents btnEnregistrer As System.Windows.Forms.Button
    Friend WithEvents btnAnnuler As System.Windows.Forms.Button
    Friend WithEvents errSaisie As System.Windows.Forms.ErrorProvider

End Class
