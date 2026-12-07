<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmContact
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
        Me.lblTelephone = New System.Windows.Forms.Label()
        Me.txtTelephone = New MonCampusISGE.ZoneNumerique()
        Me.lblEmail = New System.Windows.Forms.Label()
        Me.txtEmail = New System.Windows.Forms.TextBox()
        Me.lblFiliere = New System.Windows.Forms.Label()
        Me.cboFiliere = New System.Windows.Forms.ComboBox()
        Me.btnEnregistrer = New System.Windows.Forms.Button()
        Me.btnAnnuler = New System.Windows.Forms.Button()
        Me.errSaisie = New System.Windows.Forms.ErrorProvider(Me.components)
        CType(Me.errSaisie, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblNom
        '
        Me.lblNom.Location = New System.Drawing.Point(30, 96)
        Me.lblNom.Text = "Nom"
        Me.lblNom.AutoSize = True
        Me.lblNom.Name = "lblNom"
        '
        'txtNom
        '
        Me.txtNom.Location = New System.Drawing.Point(160, 93)
        Me.txtNom.Size = New System.Drawing.Size(300, 25)
        Me.txtNom.Name = "txtNom"
        Me.txtNom.TabIndex = 0
        '
        'lblPrenom
        '
        Me.lblPrenom.Location = New System.Drawing.Point(30, 134)
        Me.lblPrenom.Text = "Prénom"
        Me.lblPrenom.AutoSize = True
        Me.lblPrenom.Name = "lblPrenom"
        '
        'txtPrenom
        '
        Me.txtPrenom.Location = New System.Drawing.Point(160, 131)
        Me.txtPrenom.Size = New System.Drawing.Size(300, 25)
        Me.txtPrenom.Name = "txtPrenom"
        Me.txtPrenom.TabIndex = 1
        '
        'lblTelephone
        '
        Me.lblTelephone.Location = New System.Drawing.Point(30, 172)
        Me.lblTelephone.Text = "Téléphone"
        Me.lblTelephone.AutoSize = True
        Me.lblTelephone.Name = "lblTelephone"
        '
        'txtTelephone
        '
        Me.txtTelephone.Location = New System.Drawing.Point(160, 169)
        Me.txtTelephone.Size = New System.Drawing.Size(140, 25)
        Me.txtTelephone.MaxLength = 8
        Me.txtTelephone.Maximum = New Decimal(New Integer() {99999999, 0, 0, 0})
        Me.txtTelephone.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.txtTelephone.PlaceholderText = "8 chiffres"
        Me.txtTelephone.Name = "txtTelephone"
        Me.txtTelephone.TabIndex = 2
        '
        'lblEmail
        '
        Me.lblEmail.Location = New System.Drawing.Point(30, 210)
        Me.lblEmail.Text = "E-mail"
        Me.lblEmail.AutoSize = True
        Me.lblEmail.Name = "lblEmail"
        '
        'txtEmail
        '
        Me.txtEmail.Location = New System.Drawing.Point(160, 207)
        Me.txtEmail.Size = New System.Drawing.Size(300, 25)
        Me.txtEmail.PlaceholderText = "facultatif - nom@exemple.bf"
        Me.txtEmail.Name = "txtEmail"
        Me.txtEmail.TabIndex = 3
        '
        'lblFiliere
        '
        Me.lblFiliere.Location = New System.Drawing.Point(30, 248)
        Me.lblFiliere.Text = "Filière"
        Me.lblFiliere.AutoSize = True
        Me.lblFiliere.Name = "lblFiliere"
        '
        'cboFiliere
        '
        Me.cboFiliere.Location = New System.Drawing.Point(160, 245)
        Me.cboFiliere.Size = New System.Drawing.Size(300, 25)
        Me.cboFiliere.FormattingEnabled = True
        Me.cboFiliere.Name = "cboFiliere"
        Me.cboFiliere.TabIndex = 4
        '
        'btnEnregistrer
        '
        Me.btnEnregistrer.Location = New System.Drawing.Point(160, 308)
        Me.btnEnregistrer.Size = New System.Drawing.Size(145, 38)
        Me.btnEnregistrer.Text = "Enregistrer"
        Me.btnEnregistrer.UseVisualStyleBackColor = False
        Me.btnEnregistrer.Name = "btnEnregistrer"
        Me.btnEnregistrer.TabIndex = 5
        '
        'btnAnnuler
        '
        Me.btnAnnuler.Location = New System.Drawing.Point(315, 308)
        Me.btnAnnuler.Size = New System.Drawing.Size(145, 38)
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
        'FrmContact
        '
        Me.AcceptButton = Me.btnEnregistrer
        Me.CancelButton = Me.btnAnnuler
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 17.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(500, 370)
        Me.Controls.Add(Me.lblNom)
        Me.Controls.Add(Me.txtNom)
        Me.Controls.Add(Me.lblPrenom)
        Me.Controls.Add(Me.txtPrenom)
        Me.Controls.Add(Me.lblTelephone)
        Me.Controls.Add(Me.txtTelephone)
        Me.Controls.Add(Me.lblEmail)
        Me.Controls.Add(Me.txtEmail)
        Me.Controls.Add(Me.lblFiliere)
        Me.Controls.Add(Me.cboFiliere)
        Me.Controls.Add(Me.btnEnregistrer)
        Me.Controls.Add(Me.btnAnnuler)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.75!)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmContact"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.SymboleFenetre = MonCampusISGE.SymboleAkan.Nkonsonkonson
        Me.TitreFenetre = "Contact"
        Me.Text = "Contact - MonCampus ISGE"
        CType(Me.errSaisie, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblNom As System.Windows.Forms.Label
    Friend WithEvents txtNom As System.Windows.Forms.TextBox
    Friend WithEvents lblPrenom As System.Windows.Forms.Label
    Friend WithEvents txtPrenom As System.Windows.Forms.TextBox
    Friend WithEvents lblTelephone As System.Windows.Forms.Label
    Friend WithEvents txtTelephone As MonCampusISGE.ZoneNumerique
    Friend WithEvents lblEmail As System.Windows.Forms.Label
    Friend WithEvents txtEmail As System.Windows.Forms.TextBox
    Friend WithEvents lblFiliere As System.Windows.Forms.Label
    Friend WithEvents cboFiliere As System.Windows.Forms.ComboBox
    Friend WithEvents btnEnregistrer As System.Windows.Forms.Button
    Friend WithEvents btnAnnuler As System.Windows.Forms.Button
    Friend WithEvents errSaisie As System.Windows.Forms.ErrorProvider

End Class
