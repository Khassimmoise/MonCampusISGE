<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmAPropos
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
        Me.lblNomLogiciel = New System.Windows.Forms.Label()
        Me.lblVersion = New System.Windows.Forms.Label()
        Me.lblDescription = New System.Windows.Forms.Label()
        Me.lblBinome = New System.Windows.Forms.Label()
        Me.lblEncadrement = New System.Windows.Forms.Label()
        Me.lblAkan = New System.Windows.Forms.Label()
        Me.lnkLexique = New System.Windows.Forms.LinkLabel()
        Me.btnFermer = New System.Windows.Forms.Button()
        CType(Me.picLogo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'picLogo
        '
        Me.picLogo.Location = New System.Drawing.Point(30, 92)
        Me.picLogo.Size = New System.Drawing.Size(120, 120)
        Me.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.picLogo.TabStop = False
        Me.picLogo.Name = "picLogo"
        '
        'lblNomLogiciel
        '
        Me.lblNomLogiciel.Location = New System.Drawing.Point(170, 92)
        Me.lblNomLogiciel.Size = New System.Drawing.Size(360, 36)
        Me.lblNomLogiciel.Text = "MonCampus ISGE"
        Me.lblNomLogiciel.AutoSize = False
        Me.lblNomLogiciel.Font = New System.Drawing.Font("Segoe UI", 18!, System.Drawing.FontStyle.Bold)
        Me.lblNomLogiciel.Name = "lblNomLogiciel"
        '
        'lblVersion
        '
        Me.lblVersion.Location = New System.Drawing.Point(172, 130)
        Me.lblVersion.Size = New System.Drawing.Size(360, 22)
        Me.lblVersion.Text = "Version"
        Me.lblVersion.AutoSize = False
        Me.lblVersion.ForeColor = System.Drawing.Color.Gray
        Me.lblVersion.Name = "lblVersion"
        '
        'lblDescription
        '
        Me.lblDescription.Location = New System.Drawing.Point(172, 156)
        Me.lblDescription.Size = New System.Drawing.Size(360, 56)
        Me.lblDescription.Text = "L'assistant numérique de l'étudiant de l'ISGE-BF : emploi du temps, notes, devoirs, budget et annuaire."
        Me.lblDescription.AutoSize = False
        Me.lblDescription.Name = "lblDescription"
        '
        'lblBinome
        '
        Me.lblBinome.Location = New System.Drawing.Point(30, 228)
        Me.lblBinome.Size = New System.Drawing.Size(500, 50)
        Me.lblBinome.Text = "Binôme"
        Me.lblBinome.AutoSize = False
        Me.lblBinome.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold)
        Me.lblBinome.Name = "lblBinome"
        '
        'lblEncadrement
        '
        Me.lblEncadrement.Location = New System.Drawing.Point(30, 282)
        Me.lblEncadrement.Size = New System.Drawing.Size(500, 44)
        Me.lblEncadrement.Text = "Encadrement"
        Me.lblEncadrement.AutoSize = False
        Me.lblEncadrement.Name = "lblEncadrement"
        '
        'lblAkan
        '
        Me.lblAkan.Location = New System.Drawing.Point(30, 332)
        Me.lblAkan.Size = New System.Drawing.Size(500, 84)
        Me.lblAkan.Text = "Symboles"
        Me.lblAkan.AutoSize = False
        Me.lblAkan.ForeColor = System.Drawing.Color.Gray
        Me.lblAkan.Font = New System.Drawing.Font("Segoe UI", 9!, System.Drawing.FontStyle.Italic)
        Me.lblAkan.Name = "lblAkan"
        '
        'lnkLexique
        '
        Me.lnkLexique.Location = New System.Drawing.Point(30, 422)
        Me.lnkLexique.Text = "Voir le lexique des symboles Adinkra"
        Me.lnkLexique.AutoSize = True
        Me.lnkLexique.Name = "lnkLexique"
        Me.lnkLexique.TabIndex = 0
        '
        'btnFermer
        '
        Me.btnFermer.Location = New System.Drawing.Point(420, 466)
        Me.btnFermer.Size = New System.Drawing.Size(110, 38)
        Me.btnFermer.Text = "Fermer"
        Me.btnFermer.UseVisualStyleBackColor = False
        Me.btnFermer.Name = "btnFermer"
        Me.btnFermer.TabIndex = 1
        '
        'FrmAPropos
        '
        Me.AcceptButton = Me.btnFermer
        Me.CancelButton = Me.btnFermer
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 17.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(560, 520)
        Me.Controls.Add(Me.picLogo)
        Me.Controls.Add(Me.lblNomLogiciel)
        Me.Controls.Add(Me.lblVersion)
        Me.Controls.Add(Me.lblDescription)
        Me.Controls.Add(Me.lblBinome)
        Me.Controls.Add(Me.lblEncadrement)
        Me.Controls.Add(Me.lblAkan)
        Me.Controls.Add(Me.lnkLexique)
        Me.Controls.Add(Me.btnFermer)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.75!)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmAPropos"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.SymboleFenetre = MonCampusISGE.SymboleAkan.OsramNeNsoromma
        Me.TitreFenetre = "À propos"
        Me.Text = "À propos - MonCampus ISGE"
        CType(Me.picLogo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents picLogo As System.Windows.Forms.PictureBox
    Friend WithEvents lblNomLogiciel As System.Windows.Forms.Label
    Friend WithEvents lblVersion As System.Windows.Forms.Label
    Friend WithEvents lblDescription As System.Windows.Forms.Label
    Friend WithEvents lblBinome As System.Windows.Forms.Label
    Friend WithEvents lblEncadrement As System.Windows.Forms.Label
    Friend WithEvents lblAkan As System.Windows.Forms.Label
    Friend WithEvents lnkLexique As System.Windows.Forms.LinkLabel
    Friend WithEvents btnFermer As System.Windows.Forms.Button

End Class
