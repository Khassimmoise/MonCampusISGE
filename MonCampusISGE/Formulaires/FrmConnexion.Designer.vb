<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmConnexion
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
        Me.picLogo = New System.Windows.Forms.PictureBox()
        Me.lblBienvenue = New System.Windows.Forms.Label()
        Me.lblIdentifiant = New System.Windows.Forms.Label()
        Me.txtIdentifiant = New System.Windows.Forms.TextBox()
        Me.lblMotDePasse = New System.Windows.Forms.Label()
        Me.txtMotDePasse = New System.Windows.Forms.TextBox()
        Me.chkAfficherMdp = New System.Windows.Forms.CheckBox()
        Me.btnConnexion = New System.Windows.Forms.Button()
        Me.lblMessage = New System.Windows.Forms.Label()
        Me.lnkInscription = New System.Windows.Forms.LinkLabel()
        Me.lblDemo = New System.Windows.Forms.Label()
        CType(Me.picLogo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'picLogo
        '
        Me.picLogo.Location = New System.Drawing.Point(140, 84)
        Me.picLogo.Size = New System.Drawing.Size(160, 150)
        Me.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.picLogo.TabStop = False
        Me.picLogo.Name = "picLogo"
        '
        'lblBienvenue
        '
        Me.lblBienvenue.Location = New System.Drawing.Point(20, 238)
        Me.lblBienvenue.Size = New System.Drawing.Size(400, 30)
        Me.lblBienvenue.Text = "Akwaaba ! Bienvenue sur MonCampus"
        Me.lblBienvenue.AutoSize = False
        Me.lblBienvenue.Font = New System.Drawing.Font("Segoe UI Semibold", 13!)
        Me.lblBienvenue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lblBienvenue.Name = "lblBienvenue"
        '
        'lblIdentifiant
        '
        Me.lblIdentifiant.Location = New System.Drawing.Point(60, 284)
        Me.lblIdentifiant.Text = "Identifiant"
        Me.lblIdentifiant.AutoSize = True
        Me.lblIdentifiant.Name = "lblIdentifiant"
        '
        'txtIdentifiant
        '
        Me.txtIdentifiant.Location = New System.Drawing.Point(60, 305)
        Me.txtIdentifiant.Size = New System.Drawing.Size(320, 25)
        Me.txtIdentifiant.Name = "txtIdentifiant"
        Me.txtIdentifiant.TabIndex = 0
        '
        'lblMotDePasse
        '
        Me.lblMotDePasse.Location = New System.Drawing.Point(60, 340)
        Me.lblMotDePasse.Text = "Mot de passe"
        Me.lblMotDePasse.AutoSize = True
        Me.lblMotDePasse.Name = "lblMotDePasse"
        '
        'txtMotDePasse
        '
        Me.txtMotDePasse.Location = New System.Drawing.Point(60, 361)
        Me.txtMotDePasse.Size = New System.Drawing.Size(320, 25)
        Me.txtMotDePasse.UseSystemPasswordChar = True
        Me.txtMotDePasse.Name = "txtMotDePasse"
        Me.txtMotDePasse.TabIndex = 1
        '
        'chkAfficherMdp
        '
        Me.chkAfficherMdp.Location = New System.Drawing.Point(60, 392)
        Me.chkAfficherMdp.Text = "Afficher le mot de passe"
        Me.chkAfficherMdp.AutoSize = True
        Me.chkAfficherMdp.UseVisualStyleBackColor = True
        Me.chkAfficherMdp.Name = "chkAfficherMdp"
        Me.chkAfficherMdp.TabIndex = 2
        '
        'btnConnexion
        '
        Me.btnConnexion.Location = New System.Drawing.Point(60, 422)
        Me.btnConnexion.Size = New System.Drawing.Size(320, 40)
        Me.btnConnexion.Text = "Se connecter"
        Me.btnConnexion.UseVisualStyleBackColor = False
        Me.btnConnexion.Name = "btnConnexion"
        Me.btnConnexion.TabIndex = 3
        '
        'lblMessage
        '
        Me.lblMessage.Location = New System.Drawing.Point(20, 468)
        Me.lblMessage.Size = New System.Drawing.Size(400, 22)
        Me.lblMessage.Text = ""
        Me.lblMessage.AutoSize = False
        Me.lblMessage.ForeColor = System.Drawing.Color.Firebrick
        Me.lblMessage.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lblMessage.Name = "lblMessage"
        '
        'lnkInscription
        '
        Me.lnkInscription.Location = New System.Drawing.Point(20, 494)
        Me.lnkInscription.Size = New System.Drawing.Size(400, 22)
        Me.lnkInscription.Text = "Pas encore de compte ? Créer un compte"
        Me.lnkInscription.AutoSize = False
        Me.lnkInscription.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lnkInscription.Name = "lnkInscription"
        Me.lnkInscription.TabIndex = 4
        '
        'lblDemo
        '
        Me.lblDemo.Location = New System.Drawing.Point(20, 524)
        Me.lblDemo.Size = New System.Drawing.Size(400, 20)
        Me.lblDemo.Text = "Démonstration : demo / Demo2026!"
        Me.lblDemo.AutoSize = False
        Me.lblDemo.ForeColor = System.Drawing.Color.Gray
        Me.lblDemo.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Italic)
        Me.lblDemo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lblDemo.Name = "lblDemo"
        '
        'FrmConnexion
        '
        Me.AcceptButton = Me.btnConnexion
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 17.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(440, 560)
        Me.Controls.Add(Me.picLogo)
        Me.Controls.Add(Me.lblBienvenue)
        Me.Controls.Add(Me.lblIdentifiant)
        Me.Controls.Add(Me.txtIdentifiant)
        Me.Controls.Add(Me.lblMotDePasse)
        Me.Controls.Add(Me.txtMotDePasse)
        Me.Controls.Add(Me.chkAfficherMdp)
        Me.Controls.Add(Me.btnConnexion)
        Me.Controls.Add(Me.lblMessage)
        Me.Controls.Add(Me.lnkInscription)
        Me.Controls.Add(Me.lblDemo)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.75!)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.Name = "FrmConnexion"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.SymboleFenetre = MonCampusISGE.SymboleAkan.Eban
        Me.TitreFenetre = "Connexion"
        Me.Text = "Connexion - MonCampus ISGE"
        CType(Me.picLogo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents picLogo As System.Windows.Forms.PictureBox
    Friend WithEvents lblBienvenue As System.Windows.Forms.Label
    Friend WithEvents lblIdentifiant As System.Windows.Forms.Label
    Friend WithEvents txtIdentifiant As System.Windows.Forms.TextBox
    Friend WithEvents lblMotDePasse As System.Windows.Forms.Label
    Friend WithEvents txtMotDePasse As System.Windows.Forms.TextBox
    Friend WithEvents chkAfficherMdp As System.Windows.Forms.CheckBox
    Friend WithEvents btnConnexion As System.Windows.Forms.Button
    Friend WithEvents lblMessage As System.Windows.Forms.Label
    Friend WithEvents lnkInscription As System.Windows.Forms.LinkLabel
    Friend WithEvents lblDemo As System.Windows.Forms.Label

End Class
