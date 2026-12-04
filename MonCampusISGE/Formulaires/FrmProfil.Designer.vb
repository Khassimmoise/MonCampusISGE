<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmProfil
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
        Me.lblNomComplet = New System.Windows.Forms.Label()
        Me.lblIdentifiant = New System.Windows.Forms.Label()
        Me.grpProfil = New System.Windows.Forms.GroupBox()
        Me.lblFiliere = New System.Windows.Forms.Label()
        Me.cboFiliere = New System.Windows.Forms.ComboBox()
        Me.lblNiveau = New System.Windows.Forms.Label()
        Me.cboNiveau = New System.Windows.Forms.ComboBox()
        Me.lblBudget = New System.Windows.Forms.Label()
        Me.nudBudget = New System.Windows.Forms.NumericUpDown()
        Me.btnEnregistrerProfil = New System.Windows.Forms.Button()
        Me.grpMotDePasse = New System.Windows.Forms.GroupBox()
        Me.lblAncienMdp = New System.Windows.Forms.Label()
        Me.txtAncienMdp = New System.Windows.Forms.TextBox()
        Me.lblNouveauMdp = New System.Windows.Forms.Label()
        Me.txtNouveauMdp = New System.Windows.Forms.TextBox()
        Me.lblConfirmation = New System.Windows.Forms.Label()
        Me.txtConfirmation = New System.Windows.Forms.TextBox()
        Me.btnChangerMdp = New System.Windows.Forms.Button()
        Me.btnFermer = New System.Windows.Forms.Button()
        Me.errSaisie = New System.Windows.Forms.ErrorProvider(Me.components)
        Me.grpProfil.SuspendLayout()
        CType(Me.nudBudget, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.grpMotDePasse.SuspendLayout()
        CType(Me.errSaisie, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblNomComplet
        '
        Me.lblNomComplet.Location = New System.Drawing.Point(30, 86)
        Me.lblNomComplet.Size = New System.Drawing.Size(460, 28)
        Me.lblNomComplet.Text = "NOM Prénom"
        Me.lblNomComplet.AutoSize = False
        Me.lblNomComplet.Font = New System.Drawing.Font("Segoe UI Semibold", 12!)
        Me.lblNomComplet.Name = "lblNomComplet"
        '
        'lblIdentifiant
        '
        Me.lblIdentifiant.Location = New System.Drawing.Point(30, 114)
        Me.lblIdentifiant.Size = New System.Drawing.Size(460, 22)
        Me.lblIdentifiant.Text = "Identifiant"
        Me.lblIdentifiant.AutoSize = False
        Me.lblIdentifiant.ForeColor = System.Drawing.Color.Gray
        Me.lblIdentifiant.Name = "lblIdentifiant"
        '
        'grpProfil
        '
        Me.grpProfil.Location = New System.Drawing.Point(30, 146)
        Me.grpProfil.Size = New System.Drawing.Size(460, 185)
        Me.grpProfil.Text = "Informations"
        Me.grpProfil.Controls.Add(Me.lblFiliere)
        Me.grpProfil.Controls.Add(Me.cboFiliere)
        Me.grpProfil.Controls.Add(Me.lblNiveau)
        Me.grpProfil.Controls.Add(Me.cboNiveau)
        Me.grpProfil.Controls.Add(Me.lblBudget)
        Me.grpProfil.Controls.Add(Me.nudBudget)
        Me.grpProfil.Controls.Add(Me.btnEnregistrerProfil)
        Me.grpProfil.Name = "grpProfil"
        Me.grpProfil.TabIndex = 0
        '
        'lblFiliere
        '
        Me.lblFiliere.Location = New System.Drawing.Point(15, 35)
        Me.lblFiliere.Text = "Filière"
        Me.lblFiliere.AutoSize = True
        Me.lblFiliere.Name = "lblFiliere"
        '
        'cboFiliere
        '
        Me.cboFiliere.Location = New System.Drawing.Point(150, 32)
        Me.cboFiliere.Size = New System.Drawing.Size(290, 25)
        Me.cboFiliere.FormattingEnabled = True
        Me.cboFiliere.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboFiliere.Name = "cboFiliere"
        Me.cboFiliere.TabIndex = 1
        '
        'lblNiveau
        '
        Me.lblNiveau.Location = New System.Drawing.Point(15, 71)
        Me.lblNiveau.Text = "Niveau"
        Me.lblNiveau.AutoSize = True
        Me.lblNiveau.Name = "lblNiveau"
        '
        'cboNiveau
        '
        Me.cboNiveau.Location = New System.Drawing.Point(150, 68)
        Me.cboNiveau.Size = New System.Drawing.Size(180, 25)
        Me.cboNiveau.FormattingEnabled = True
        Me.cboNiveau.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboNiveau.Name = "cboNiveau"
        Me.cboNiveau.TabIndex = 2
        '
        'lblBudget
        '
        Me.lblBudget.Location = New System.Drawing.Point(15, 107)
        Me.lblBudget.Text = "Budget (FCFA)"
        Me.lblBudget.AutoSize = True
        Me.lblBudget.Name = "lblBudget"
        '
        'nudBudget
        '
        Me.nudBudget.Location = New System.Drawing.Point(150, 104)
        Me.nudBudget.Size = New System.Drawing.Size(150, 25)
        Me.nudBudget.Maximum = New Decimal(New Integer() {10000000, 0, 0, 0})
        Me.nudBudget.Minimum = New Decimal(New Integer() {0, 0, 0, 0})
        Me.nudBudget.Increment = New Decimal(New Integer() {5000, 0, 0, 0})
        Me.nudBudget.ThousandsSeparator = True
        Me.nudBudget.Name = "nudBudget"
        Me.nudBudget.TabIndex = 3
        '
        'btnEnregistrerProfil
        '
        Me.btnEnregistrerProfil.Location = New System.Drawing.Point(150, 138)
        Me.btnEnregistrerProfil.Size = New System.Drawing.Size(220, 36)
        Me.btnEnregistrerProfil.Text = "Enregistrer le profil"
        Me.btnEnregistrerProfil.UseVisualStyleBackColor = False
        Me.btnEnregistrerProfil.Name = "btnEnregistrerProfil"
        Me.btnEnregistrerProfil.TabIndex = 4
        '
        'grpMotDePasse
        '
        Me.grpMotDePasse.Location = New System.Drawing.Point(30, 344)
        Me.grpMotDePasse.Size = New System.Drawing.Size(460, 190)
        Me.grpMotDePasse.Text = "Changer le mot de passe"
        Me.grpMotDePasse.Controls.Add(Me.lblAncienMdp)
        Me.grpMotDePasse.Controls.Add(Me.txtAncienMdp)
        Me.grpMotDePasse.Controls.Add(Me.lblNouveauMdp)
        Me.grpMotDePasse.Controls.Add(Me.txtNouveauMdp)
        Me.grpMotDePasse.Controls.Add(Me.lblConfirmation)
        Me.grpMotDePasse.Controls.Add(Me.txtConfirmation)
        Me.grpMotDePasse.Controls.Add(Me.btnChangerMdp)
        Me.grpMotDePasse.Name = "grpMotDePasse"
        Me.grpMotDePasse.TabIndex = 5
        '
        'lblAncienMdp
        '
        Me.lblAncienMdp.Location = New System.Drawing.Point(15, 35)
        Me.lblAncienMdp.Text = "Mot de passe actuel"
        Me.lblAncienMdp.AutoSize = True
        Me.lblAncienMdp.Name = "lblAncienMdp"
        '
        'txtAncienMdp
        '
        Me.txtAncienMdp.Location = New System.Drawing.Point(180, 32)
        Me.txtAncienMdp.Size = New System.Drawing.Size(260, 25)
        Me.txtAncienMdp.UseSystemPasswordChar = True
        Me.txtAncienMdp.Name = "txtAncienMdp"
        Me.txtAncienMdp.TabIndex = 6
        '
        'lblNouveauMdp
        '
        Me.lblNouveauMdp.Location = New System.Drawing.Point(15, 71)
        Me.lblNouveauMdp.Text = "Nouveau mot de passe"
        Me.lblNouveauMdp.AutoSize = True
        Me.lblNouveauMdp.Name = "lblNouveauMdp"
        '
        'txtNouveauMdp
        '
        Me.txtNouveauMdp.Location = New System.Drawing.Point(180, 68)
        Me.txtNouveauMdp.Size = New System.Drawing.Size(260, 25)
        Me.txtNouveauMdp.UseSystemPasswordChar = True
        Me.txtNouveauMdp.Name = "txtNouveauMdp"
        Me.txtNouveauMdp.TabIndex = 7
        '
        'lblConfirmation
        '
        Me.lblConfirmation.Location = New System.Drawing.Point(15, 107)
        Me.lblConfirmation.Text = "Confirmation"
        Me.lblConfirmation.AutoSize = True
        Me.lblConfirmation.Name = "lblConfirmation"
        '
        'txtConfirmation
        '
        Me.txtConfirmation.Location = New System.Drawing.Point(180, 104)
        Me.txtConfirmation.Size = New System.Drawing.Size(260, 25)
        Me.txtConfirmation.UseSystemPasswordChar = True
        Me.txtConfirmation.Name = "txtConfirmation"
        Me.txtConfirmation.TabIndex = 8
        '
        'btnChangerMdp
        '
        Me.btnChangerMdp.Location = New System.Drawing.Point(180, 140)
        Me.btnChangerMdp.Size = New System.Drawing.Size(220, 36)
        Me.btnChangerMdp.Text = "Changer le mot de passe"
        Me.btnChangerMdp.UseVisualStyleBackColor = False
        Me.btnChangerMdp.Name = "btnChangerMdp"
        Me.btnChangerMdp.TabIndex = 9
        '
        'btnFermer
        '
        Me.btnFermer.Location = New System.Drawing.Point(370, 548)
        Me.btnFermer.Size = New System.Drawing.Size(120, 38)
        Me.btnFermer.Text = "Fermer"
        Me.btnFermer.UseVisualStyleBackColor = False
        Me.btnFermer.Name = "btnFermer"
        Me.btnFermer.TabIndex = 10
        '
        'errSaisie
        '
        Me.errSaisie.ContainerControl = Me
        Me.errSaisie.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink
        '
        'FrmProfil
        '
        Me.CancelButton = Me.btnFermer
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 17.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(520, 600)
        Me.Controls.Add(Me.lblNomComplet)
        Me.Controls.Add(Me.lblIdentifiant)
        Me.Controls.Add(Me.grpProfil)
        Me.Controls.Add(Me.grpMotDePasse)
        Me.Controls.Add(Me.btnFermer)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.75!)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmProfil"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.SymboleFenetre = MonCampusISGE.SymboleAkan.Akoma
        Me.TitreFenetre = "Mon profil"
        Me.Text = "Mon profil - MonCampus ISGE"
        CType(Me.errSaisie, System.ComponentModel.ISupportInitialize).EndInit()
        Me.grpMotDePasse.ResumeLayout(False)
        Me.grpMotDePasse.PerformLayout()
        CType(Me.nudBudget, System.ComponentModel.ISupportInitialize).EndInit()
        Me.grpProfil.ResumeLayout(False)
        Me.grpProfil.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblNomComplet As System.Windows.Forms.Label
    Friend WithEvents lblIdentifiant As System.Windows.Forms.Label
    Friend WithEvents grpProfil As System.Windows.Forms.GroupBox
    Friend WithEvents lblFiliere As System.Windows.Forms.Label
    Friend WithEvents cboFiliere As System.Windows.Forms.ComboBox
    Friend WithEvents lblNiveau As System.Windows.Forms.Label
    Friend WithEvents cboNiveau As System.Windows.Forms.ComboBox
    Friend WithEvents lblBudget As System.Windows.Forms.Label
    Friend WithEvents nudBudget As System.Windows.Forms.NumericUpDown
    Friend WithEvents btnEnregistrerProfil As System.Windows.Forms.Button
    Friend WithEvents grpMotDePasse As System.Windows.Forms.GroupBox
    Friend WithEvents lblAncienMdp As System.Windows.Forms.Label
    Friend WithEvents txtAncienMdp As System.Windows.Forms.TextBox
    Friend WithEvents lblNouveauMdp As System.Windows.Forms.Label
    Friend WithEvents txtNouveauMdp As System.Windows.Forms.TextBox
    Friend WithEvents lblConfirmation As System.Windows.Forms.Label
    Friend WithEvents txtConfirmation As System.Windows.Forms.TextBox
    Friend WithEvents btnChangerMdp As System.Windows.Forms.Button
    Friend WithEvents btnFermer As System.Windows.Forms.Button
    Friend WithEvents errSaisie As System.Windows.Forms.ErrorProvider

End Class
