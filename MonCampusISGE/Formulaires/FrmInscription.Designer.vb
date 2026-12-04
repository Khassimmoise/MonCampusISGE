<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmInscription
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
        Me.lblNom = New System.Windows.Forms.Label()
        Me.txtNom = New System.Windows.Forms.TextBox()
        Me.lblPrenom = New System.Windows.Forms.Label()
        Me.txtPrenom = New System.Windows.Forms.TextBox()
        Me.lblFiliere = New System.Windows.Forms.Label()
        Me.cboFiliere = New System.Windows.Forms.ComboBox()
        Me.lblNiveau = New System.Windows.Forms.Label()
        Me.cboNiveau = New System.Windows.Forms.ComboBox()
        Me.lblBudget = New System.Windows.Forms.Label()
        Me.nudBudget = New System.Windows.Forms.NumericUpDown()
        Me.lblFcfa = New System.Windows.Forms.Label()
        Me.grpCompte = New System.Windows.Forms.GroupBox()
        Me.lblIdentifiant = New System.Windows.Forms.Label()
        Me.txtIdentifiant = New System.Windows.Forms.TextBox()
        Me.lblMotDePasse = New System.Windows.Forms.Label()
        Me.txtMotDePasse = New System.Windows.Forms.TextBox()
        Me.lblConfirmation = New System.Windows.Forms.Label()
        Me.txtConfirmation = New System.Windows.Forms.TextBox()
        Me.chkAfficherMdp = New System.Windows.Forms.CheckBox()
        Me.prgForce = New System.Windows.Forms.ProgressBar()
        Me.lblForce = New System.Windows.Forms.Label()
        Me.lblRegle = New System.Windows.Forms.Label()
        Me.btnCreer = New System.Windows.Forms.Button()
        Me.btnAnnuler = New System.Windows.Forms.Button()
        Me.errSaisie = New System.Windows.Forms.ErrorProvider(Me.components)
        CType(Me.nudBudget, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.grpCompte.SuspendLayout()
        CType(Me.errSaisie, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblNom
        '
        Me.lblNom.Location = New System.Drawing.Point(30, 93)
        Me.lblNom.Text = "Nom"
        Me.lblNom.AutoSize = True
        Me.lblNom.Name = "lblNom"
        '
        'txtNom
        '
        Me.txtNom.Location = New System.Drawing.Point(180, 90)
        Me.txtNom.Size = New System.Drawing.Size(300, 25)
        Me.txtNom.Name = "txtNom"
        Me.txtNom.TabIndex = 0
        '
        'lblPrenom
        '
        Me.lblPrenom.Location = New System.Drawing.Point(30, 129)
        Me.lblPrenom.Text = "Prénom"
        Me.lblPrenom.AutoSize = True
        Me.lblPrenom.Name = "lblPrenom"
        '
        'txtPrenom
        '
        Me.txtPrenom.Location = New System.Drawing.Point(180, 126)
        Me.txtPrenom.Size = New System.Drawing.Size(300, 25)
        Me.txtPrenom.Name = "txtPrenom"
        Me.txtPrenom.TabIndex = 1
        '
        'lblFiliere
        '
        Me.lblFiliere.Location = New System.Drawing.Point(30, 165)
        Me.lblFiliere.Text = "Filière"
        Me.lblFiliere.AutoSize = True
        Me.lblFiliere.Name = "lblFiliere"
        '
        'cboFiliere
        '
        Me.cboFiliere.Location = New System.Drawing.Point(180, 162)
        Me.cboFiliere.Size = New System.Drawing.Size(300, 25)
        Me.cboFiliere.FormattingEnabled = True
        Me.cboFiliere.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboFiliere.Name = "cboFiliere"
        Me.cboFiliere.TabIndex = 2
        '
        'lblNiveau
        '
        Me.lblNiveau.Location = New System.Drawing.Point(30, 201)
        Me.lblNiveau.Text = "Niveau"
        Me.lblNiveau.AutoSize = True
        Me.lblNiveau.Name = "lblNiveau"
        '
        'cboNiveau
        '
        Me.cboNiveau.Location = New System.Drawing.Point(180, 198)
        Me.cboNiveau.Size = New System.Drawing.Size(180, 25)
        Me.cboNiveau.FormattingEnabled = True
        Me.cboNiveau.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboNiveau.Name = "cboNiveau"
        Me.cboNiveau.TabIndex = 3
        '
        'lblBudget
        '
        Me.lblBudget.Location = New System.Drawing.Point(30, 237)
        Me.lblBudget.Text = "Budget mensuel"
        Me.lblBudget.AutoSize = True
        Me.lblBudget.Name = "lblBudget"
        '
        'nudBudget
        '
        Me.nudBudget.Location = New System.Drawing.Point(180, 234)
        Me.nudBudget.Size = New System.Drawing.Size(140, 25)
        Me.nudBudget.Maximum = New Decimal(New Integer() {10000000, 0, 0, 0})
        Me.nudBudget.Minimum = New Decimal(New Integer() {0, 0, 0, 0})
        Me.nudBudget.Increment = New Decimal(New Integer() {5000, 0, 0, 0})
        Me.nudBudget.Value = New Decimal(New Integer() {50000, 0, 0, 0})
        Me.nudBudget.ThousandsSeparator = True
        Me.nudBudget.Name = "nudBudget"
        Me.nudBudget.TabIndex = 4
        '
        'lblFcfa
        '
        Me.lblFcfa.Location = New System.Drawing.Point(326, 237)
        Me.lblFcfa.Text = "FCFA"
        Me.lblFcfa.AutoSize = True
        Me.lblFcfa.Name = "lblFcfa"
        '
        'grpCompte
        '
        Me.grpCompte.Location = New System.Drawing.Point(30, 276)
        Me.grpCompte.Size = New System.Drawing.Size(450, 210)
        Me.grpCompte.Text = "Compte"
        Me.grpCompte.Controls.Add(Me.lblIdentifiant)
        Me.grpCompte.Controls.Add(Me.txtIdentifiant)
        Me.grpCompte.Controls.Add(Me.lblMotDePasse)
        Me.grpCompte.Controls.Add(Me.txtMotDePasse)
        Me.grpCompte.Controls.Add(Me.lblConfirmation)
        Me.grpCompte.Controls.Add(Me.txtConfirmation)
        Me.grpCompte.Controls.Add(Me.chkAfficherMdp)
        Me.grpCompte.Controls.Add(Me.prgForce)
        Me.grpCompte.Controls.Add(Me.lblForce)
        Me.grpCompte.Controls.Add(Me.lblRegle)
        Me.grpCompte.Name = "grpCompte"
        Me.grpCompte.TabIndex = 5
        '
        'lblIdentifiant
        '
        Me.lblIdentifiant.Location = New System.Drawing.Point(15, 35)
        Me.lblIdentifiant.Text = "Identifiant"
        Me.lblIdentifiant.AutoSize = True
        Me.lblIdentifiant.Name = "lblIdentifiant"
        '
        'txtIdentifiant
        '
        Me.txtIdentifiant.Location = New System.Drawing.Point(150, 32)
        Me.txtIdentifiant.Size = New System.Drawing.Size(280, 25)
        Me.txtIdentifiant.Name = "txtIdentifiant"
        Me.txtIdentifiant.TabIndex = 6
        '
        'lblMotDePasse
        '
        Me.lblMotDePasse.Location = New System.Drawing.Point(15, 71)
        Me.lblMotDePasse.Text = "Mot de passe"
        Me.lblMotDePasse.AutoSize = True
        Me.lblMotDePasse.Name = "lblMotDePasse"
        '
        'txtMotDePasse
        '
        Me.txtMotDePasse.Location = New System.Drawing.Point(150, 68)
        Me.txtMotDePasse.Size = New System.Drawing.Size(280, 25)
        Me.txtMotDePasse.UseSystemPasswordChar = True
        Me.txtMotDePasse.Name = "txtMotDePasse"
        Me.txtMotDePasse.TabIndex = 7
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
        Me.txtConfirmation.Location = New System.Drawing.Point(150, 104)
        Me.txtConfirmation.Size = New System.Drawing.Size(280, 25)
        Me.txtConfirmation.UseSystemPasswordChar = True
        Me.txtConfirmation.Name = "txtConfirmation"
        Me.txtConfirmation.TabIndex = 8
        '
        'chkAfficherMdp
        '
        Me.chkAfficherMdp.Location = New System.Drawing.Point(150, 137)
        Me.chkAfficherMdp.Text = "Afficher le mot de passe"
        Me.chkAfficherMdp.AutoSize = True
        Me.chkAfficherMdp.UseVisualStyleBackColor = True
        Me.chkAfficherMdp.Name = "chkAfficherMdp"
        Me.chkAfficherMdp.TabIndex = 9
        '
        'prgForce
        '
        Me.prgForce.Location = New System.Drawing.Point(150, 170)
        Me.prgForce.Size = New System.Drawing.Size(180, 12)
        Me.prgForce.Maximum = 3
        Me.prgForce.Name = "prgForce"
        Me.prgForce.TabIndex = 10
        '
        'lblForce
        '
        Me.lblForce.Location = New System.Drawing.Point(340, 165)
        Me.lblForce.Size = New System.Drawing.Size(90, 22)
        Me.lblForce.Text = ""
        Me.lblForce.AutoSize = False
        Me.lblForce.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold)
        Me.lblForce.Name = "lblForce"
        '
        'lblRegle
        '
        Me.lblRegle.Location = New System.Drawing.Point(150, 184)
        Me.lblRegle.Size = New System.Drawing.Size(290, 20)
        Me.lblRegle.Text = "8 caractères minimum, dont au moins un chiffre."
        Me.lblRegle.AutoSize = False
        Me.lblRegle.ForeColor = System.Drawing.Color.Gray
        Me.lblRegle.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Italic)
        Me.lblRegle.Name = "lblRegle"
        '
        'btnCreer
        '
        Me.btnCreer.Location = New System.Drawing.Point(180, 520)
        Me.btnCreer.Size = New System.Drawing.Size(145, 40)
        Me.btnCreer.Text = "Créer mon compte"
        Me.btnCreer.UseVisualStyleBackColor = False
        Me.btnCreer.Name = "btnCreer"
        Me.btnCreer.TabIndex = 11
        '
        'btnAnnuler
        '
        Me.btnAnnuler.Location = New System.Drawing.Point(335, 520)
        Me.btnAnnuler.Size = New System.Drawing.Size(145, 40)
        Me.btnAnnuler.Text = "Annuler"
        Me.btnAnnuler.UseVisualStyleBackColor = False
        Me.btnAnnuler.Name = "btnAnnuler"
        Me.btnAnnuler.TabIndex = 12
        '
        'errSaisie
        '
        Me.errSaisie.ContainerControl = Me
        Me.errSaisie.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink
        '
        'FrmInscription
        '
        Me.AcceptButton = Me.btnCreer
        Me.CancelButton = Me.btnAnnuler
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 17.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(520, 600)
        Me.Controls.Add(Me.lblNom)
        Me.Controls.Add(Me.txtNom)
        Me.Controls.Add(Me.lblPrenom)
        Me.Controls.Add(Me.txtPrenom)
        Me.Controls.Add(Me.lblFiliere)
        Me.Controls.Add(Me.cboFiliere)
        Me.Controls.Add(Me.lblNiveau)
        Me.Controls.Add(Me.cboNiveau)
        Me.Controls.Add(Me.lblBudget)
        Me.Controls.Add(Me.nudBudget)
        Me.Controls.Add(Me.lblFcfa)
        Me.Controls.Add(Me.grpCompte)
        Me.Controls.Add(Me.btnCreer)
        Me.Controls.Add(Me.btnAnnuler)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.75!)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmInscription"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.SymboleFenetre = MonCampusISGE.SymboleAkan.Nsoromma
        Me.TitreFenetre = "Créer un compte"
        Me.Text = "Créer un compte - MonCampus ISGE"
        CType(Me.errSaisie, System.ComponentModel.ISupportInitialize).EndInit()
        Me.grpCompte.ResumeLayout(False)
        Me.grpCompte.PerformLayout()
        CType(Me.nudBudget, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblNom As System.Windows.Forms.Label
    Friend WithEvents txtNom As System.Windows.Forms.TextBox
    Friend WithEvents lblPrenom As System.Windows.Forms.Label
    Friend WithEvents txtPrenom As System.Windows.Forms.TextBox
    Friend WithEvents lblFiliere As System.Windows.Forms.Label
    Friend WithEvents cboFiliere As System.Windows.Forms.ComboBox
    Friend WithEvents lblNiveau As System.Windows.Forms.Label
    Friend WithEvents cboNiveau As System.Windows.Forms.ComboBox
    Friend WithEvents lblBudget As System.Windows.Forms.Label
    Friend WithEvents nudBudget As System.Windows.Forms.NumericUpDown
    Friend WithEvents lblFcfa As System.Windows.Forms.Label
    Friend WithEvents grpCompte As System.Windows.Forms.GroupBox
    Friend WithEvents lblIdentifiant As System.Windows.Forms.Label
    Friend WithEvents txtIdentifiant As System.Windows.Forms.TextBox
    Friend WithEvents lblMotDePasse As System.Windows.Forms.Label
    Friend WithEvents txtMotDePasse As System.Windows.Forms.TextBox
    Friend WithEvents lblConfirmation As System.Windows.Forms.Label
    Friend WithEvents txtConfirmation As System.Windows.Forms.TextBox
    Friend WithEvents chkAfficherMdp As System.Windows.Forms.CheckBox
    Friend WithEvents prgForce As System.Windows.Forms.ProgressBar
    Friend WithEvents lblForce As System.Windows.Forms.Label
    Friend WithEvents lblRegle As System.Windows.Forms.Label
    Friend WithEvents btnCreer As System.Windows.Forms.Button
    Friend WithEvents btnAnnuler As System.Windows.Forms.Button
    Friend WithEvents errSaisie As System.Windows.Forms.ErrorProvider

End Class
