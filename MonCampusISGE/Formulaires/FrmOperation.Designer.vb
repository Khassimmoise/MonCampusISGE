<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmOperation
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
        Me.grpSens = New System.Windows.Forms.GroupBox()
        Me.rdoDepense = New System.Windows.Forms.RadioButton()
        Me.rdoRevenu = New System.Windows.Forms.RadioButton()
        Me.lblDateOp = New System.Windows.Forms.Label()
        Me.dtpDateOp = New System.Windows.Forms.DateTimePicker()
        Me.lblCategorie = New System.Windows.Forms.Label()
        Me.cboCategorie = New System.Windows.Forms.ComboBox()
        Me.lblLibelle = New System.Windows.Forms.Label()
        Me.txtLibelle = New System.Windows.Forms.TextBox()
        Me.lblMontant = New System.Windows.Forms.Label()
        Me.txtMontant = New MonCampusISGE.ZoneNumerique()
        Me.lblFcfa = New System.Windows.Forms.Label()
        Me.btnEnregistrer = New System.Windows.Forms.Button()
        Me.btnAnnuler = New System.Windows.Forms.Button()
        Me.errSaisie = New System.Windows.Forms.ErrorProvider(Me.components)
        Me.grpSens.SuspendLayout()
        CType(Me.errSaisie, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'grpSens
        '
        Me.grpSens.Location = New System.Drawing.Point(30, 84)
        Me.grpSens.Size = New System.Drawing.Size(440, 62)
        Me.grpSens.Text = "Sens"
        Me.grpSens.Controls.Add(Me.rdoDepense)
        Me.grpSens.Controls.Add(Me.rdoRevenu)
        Me.grpSens.Name = "grpSens"
        Me.grpSens.TabIndex = 0
        '
        'rdoDepense
        '
        Me.rdoDepense.Location = New System.Drawing.Point(20, 26)
        Me.rdoDepense.Text = "Dépense"
        Me.rdoDepense.AutoSize = True
        Me.rdoDepense.Checked = True
        Me.rdoDepense.TabStop = True
        Me.rdoDepense.UseVisualStyleBackColor = True
        Me.rdoDepense.Name = "rdoDepense"
        Me.rdoDepense.TabIndex = 1
        '
        'rdoRevenu
        '
        Me.rdoRevenu.Location = New System.Drawing.Point(160, 26)
        Me.rdoRevenu.Text = "Revenu"
        Me.rdoRevenu.AutoSize = True
        Me.rdoRevenu.UseVisualStyleBackColor = True
        Me.rdoRevenu.Name = "rdoRevenu"
        Me.rdoRevenu.TabIndex = 2
        '
        'lblDateOp
        '
        Me.lblDateOp.Location = New System.Drawing.Point(30, 166)
        Me.lblDateOp.Text = "Date"
        Me.lblDateOp.AutoSize = True
        Me.lblDateOp.Name = "lblDateOp"
        '
        'dtpDateOp
        '
        Me.dtpDateOp.Location = New System.Drawing.Point(160, 163)
        Me.dtpDateOp.Size = New System.Drawing.Size(180, 25)
        Me.dtpDateOp.Format = System.Windows.Forms.DateTimePickerFormat.Short
        Me.dtpDateOp.Name = "dtpDateOp"
        Me.dtpDateOp.TabIndex = 3
        '
        'lblCategorie
        '
        Me.lblCategorie.Location = New System.Drawing.Point(30, 204)
        Me.lblCategorie.Text = "Catégorie"
        Me.lblCategorie.AutoSize = True
        Me.lblCategorie.Name = "lblCategorie"
        '
        'cboCategorie
        '
        Me.cboCategorie.Location = New System.Drawing.Point(160, 201)
        Me.cboCategorie.Size = New System.Drawing.Size(300, 25)
        Me.cboCategorie.FormattingEnabled = True
        Me.cboCategorie.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboCategorie.Name = "cboCategorie"
        Me.cboCategorie.TabIndex = 4
        '
        'lblLibelle
        '
        Me.lblLibelle.Location = New System.Drawing.Point(30, 242)
        Me.lblLibelle.Text = "Libellé"
        Me.lblLibelle.AutoSize = True
        Me.lblLibelle.Name = "lblLibelle"
        '
        'txtLibelle
        '
        Me.txtLibelle.Location = New System.Drawing.Point(160, 239)
        Me.txtLibelle.Size = New System.Drawing.Size(300, 25)
        Me.txtLibelle.PlaceholderText = "ex. Taxi-moto vers l'ISGE"
        Me.txtLibelle.Name = "txtLibelle"
        Me.txtLibelle.TabIndex = 5
        '
        'lblMontant
        '
        Me.lblMontant.Location = New System.Drawing.Point(30, 280)
        Me.lblMontant.Text = "Montant"
        Me.lblMontant.AutoSize = True
        Me.lblMontant.Name = "lblMontant"
        '
        'txtMontant
        '
        Me.txtMontant.Location = New System.Drawing.Point(160, 277)
        Me.txtMontant.Size = New System.Drawing.Size(140, 25)
        Me.txtMontant.GrouperMilliers = True
        Me.txtMontant.Maximum = New Decimal(New Integer() {100000000, 0, 0, 0})
        Me.txtMontant.PlaceholderText = "ex. 15 000"
        Me.txtMontant.Name = "txtMontant"
        Me.txtMontant.TabIndex = 6
        '
        'lblFcfa
        '
        Me.lblFcfa.Location = New System.Drawing.Point(306, 280)
        Me.lblFcfa.Text = "FCFA"
        Me.lblFcfa.AutoSize = True
        Me.lblFcfa.Name = "lblFcfa"
        '
        'btnEnregistrer
        '
        Me.btnEnregistrer.Location = New System.Drawing.Point(160, 328)
        Me.btnEnregistrer.Size = New System.Drawing.Size(145, 38)
        Me.btnEnregistrer.Text = "Enregistrer"
        Me.btnEnregistrer.UseVisualStyleBackColor = False
        Me.btnEnregistrer.Name = "btnEnregistrer"
        Me.btnEnregistrer.TabIndex = 7
        '
        'btnAnnuler
        '
        Me.btnAnnuler.Location = New System.Drawing.Point(315, 328)
        Me.btnAnnuler.Size = New System.Drawing.Size(145, 38)
        Me.btnAnnuler.Text = "Annuler"
        Me.btnAnnuler.UseVisualStyleBackColor = False
        Me.btnAnnuler.Name = "btnAnnuler"
        Me.btnAnnuler.TabIndex = 8
        '
        'errSaisie
        '
        Me.errSaisie.ContainerControl = Me
        Me.errSaisie.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink
        '
        'FrmOperation
        '
        Me.AcceptButton = Me.btnEnregistrer
        Me.CancelButton = Me.btnAnnuler
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 17.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(500, 390)
        Me.Controls.Add(Me.grpSens)
        Me.Controls.Add(Me.lblDateOp)
        Me.Controls.Add(Me.dtpDateOp)
        Me.Controls.Add(Me.lblCategorie)
        Me.Controls.Add(Me.cboCategorie)
        Me.Controls.Add(Me.lblLibelle)
        Me.Controls.Add(Me.txtLibelle)
        Me.Controls.Add(Me.lblMontant)
        Me.Controls.Add(Me.txtMontant)
        Me.Controls.Add(Me.lblFcfa)
        Me.Controls.Add(Me.btnEnregistrer)
        Me.Controls.Add(Me.btnAnnuler)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.75!)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmOperation"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.SymboleFenetre = MonCampusISGE.SymboleAkan.BeseSaka
        Me.TitreFenetre = "Opération"
        Me.Text = "Opération - MonCampus ISGE"
        CType(Me.errSaisie, System.ComponentModel.ISupportInitialize).EndInit()
        Me.grpSens.ResumeLayout(False)
        Me.grpSens.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents grpSens As System.Windows.Forms.GroupBox
    Friend WithEvents rdoDepense As System.Windows.Forms.RadioButton
    Friend WithEvents rdoRevenu As System.Windows.Forms.RadioButton
    Friend WithEvents lblDateOp As System.Windows.Forms.Label
    Friend WithEvents dtpDateOp As System.Windows.Forms.DateTimePicker
    Friend WithEvents lblCategorie As System.Windows.Forms.Label
    Friend WithEvents cboCategorie As System.Windows.Forms.ComboBox
    Friend WithEvents lblLibelle As System.Windows.Forms.Label
    Friend WithEvents txtLibelle As System.Windows.Forms.TextBox
    Friend WithEvents lblMontant As System.Windows.Forms.Label
    Friend WithEvents txtMontant As MonCampusISGE.ZoneNumerique
    Friend WithEvents lblFcfa As System.Windows.Forms.Label
    Friend WithEvents btnEnregistrer As System.Windows.Forms.Button
    Friend WithEvents btnAnnuler As System.Windows.Forms.Button
    Friend WithEvents errSaisie As System.Windows.Forms.ErrorProvider

End Class
