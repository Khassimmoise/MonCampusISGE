<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmSimulateur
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
        Me.grpMatiere = New System.Windows.Forms.GroupBox()
        Me.lblMatiere = New System.Windows.Forms.Label()
        Me.cboMatiere = New System.Windows.Forms.ComboBox()
        Me.lblInfoMatiere = New System.Windows.Forms.Label()
        Me.lblObjectif = New System.Windows.Forms.Label()
        Me.nudObjectif = New System.Windows.Forms.NumericUpDown()
        Me.btnCalculer = New System.Windows.Forms.Button()
        Me.lblResultat = New System.Windows.Forms.Label()
        Me.lblDetail = New System.Windows.Forms.Label()
        Me.grpGeneral = New System.Windows.Forms.GroupBox()
        Me.lblObjectifGeneral = New System.Windows.Forms.Label()
        Me.nudObjectifGeneral = New System.Windows.Forms.NumericUpDown()
        Me.btnCalculerGeneral = New System.Windows.Forms.Button()
        Me.lblMoyenneActuelle = New System.Windows.Forms.Label()
        Me.lblResultatGeneral = New System.Windows.Forms.Label()
        Me.btnFermer = New System.Windows.Forms.Button()
        Me.grpMatiere.SuspendLayout()
        CType(Me.nudObjectif, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.grpGeneral.SuspendLayout()
        CType(Me.nudObjectifGeneral, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'grpMatiere
        '
        Me.grpMatiere.Location = New System.Drawing.Point(20, 86)
        Me.grpMatiere.Size = New System.Drawing.Size(600, 254)
        Me.grpMatiere.Text = "Objectif dans une matière"
        Me.grpMatiere.Controls.Add(Me.lblMatiere)
        Me.grpMatiere.Controls.Add(Me.cboMatiere)
        Me.grpMatiere.Controls.Add(Me.lblInfoMatiere)
        Me.grpMatiere.Controls.Add(Me.lblObjectif)
        Me.grpMatiere.Controls.Add(Me.nudObjectif)
        Me.grpMatiere.Controls.Add(Me.btnCalculer)
        Me.grpMatiere.Controls.Add(Me.lblResultat)
        Me.grpMatiere.Controls.Add(Me.lblDetail)
        Me.grpMatiere.Name = "grpMatiere"
        Me.grpMatiere.TabIndex = 0
        '
        'lblMatiere
        '
        Me.lblMatiere.Location = New System.Drawing.Point(20, 35)
        Me.lblMatiere.Text = "Matière"
        Me.lblMatiere.AutoSize = True
        Me.lblMatiere.Name = "lblMatiere"
        '
        'cboMatiere
        '
        Me.cboMatiere.Location = New System.Drawing.Point(150, 32)
        Me.cboMatiere.Size = New System.Drawing.Size(300, 25)
        Me.cboMatiere.FormattingEnabled = True
        Me.cboMatiere.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboMatiere.Name = "cboMatiere"
        Me.cboMatiere.TabIndex = 1
        '
        'lblInfoMatiere
        '
        Me.lblInfoMatiere.Location = New System.Drawing.Point(20, 66)
        Me.lblInfoMatiere.Size = New System.Drawing.Size(560, 46)
        Me.lblInfoMatiere.Text = ""
        Me.lblInfoMatiere.AutoSize = False
        Me.lblInfoMatiere.ForeColor = System.Drawing.Color.Gray
        Me.lblInfoMatiere.Name = "lblInfoMatiere"
        '
        'lblObjectif
        '
        Me.lblObjectif.Location = New System.Drawing.Point(20, 124)
        Me.lblObjectif.Text = "Objectif / 20"
        Me.lblObjectif.AutoSize = True
        Me.lblObjectif.Name = "lblObjectif"
        '
        'nudObjectif
        '
        Me.nudObjectif.Location = New System.Drawing.Point(150, 121)
        Me.nudObjectif.Size = New System.Drawing.Size(90, 25)
        Me.nudObjectif.Maximum = New Decimal(New Integer() {20, 0, 0, 0})
        Me.nudObjectif.Minimum = New Decimal(New Integer() {0, 0, 0, 0})
        Me.nudObjectif.DecimalPlaces = 2
        Me.nudObjectif.Increment = New Decimal(New Integer() {5, 0, 0, 65536})
        Me.nudObjectif.Value = New Decimal(New Integer() {12, 0, 0, 0})
        Me.nudObjectif.Name = "nudObjectif"
        Me.nudObjectif.TabIndex = 2
        '
        'btnCalculer
        '
        Me.btnCalculer.Location = New System.Drawing.Point(260, 117)
        Me.btnCalculer.Size = New System.Drawing.Size(140, 34)
        Me.btnCalculer.Text = "Calculer"
        Me.btnCalculer.UseVisualStyleBackColor = False
        Me.btnCalculer.Name = "btnCalculer"
        Me.btnCalculer.TabIndex = 3
        '
        'lblResultat
        '
        Me.lblResultat.Location = New System.Drawing.Point(20, 162)
        Me.lblResultat.Size = New System.Drawing.Size(560, 36)
        Me.lblResultat.Text = ""
        Me.lblResultat.AutoSize = False
        Me.lblResultat.Font = New System.Drawing.Font("Segoe UI", 15.75!, System.Drawing.FontStyle.Bold)
        Me.lblResultat.Name = "lblResultat"
        '
        'lblDetail
        '
        Me.lblDetail.Location = New System.Drawing.Point(20, 200)
        Me.lblDetail.Size = New System.Drawing.Size(560, 44)
        Me.lblDetail.Text = ""
        Me.lblDetail.AutoSize = False
        Me.lblDetail.Name = "lblDetail"
        '
        'grpGeneral
        '
        Me.grpGeneral.Location = New System.Drawing.Point(20, 352)
        Me.grpGeneral.Size = New System.Drawing.Size(600, 200)
        Me.grpGeneral.Text = "Bonus : objectif de moyenne générale"
        Me.grpGeneral.Controls.Add(Me.lblObjectifGeneral)
        Me.grpGeneral.Controls.Add(Me.nudObjectifGeneral)
        Me.grpGeneral.Controls.Add(Me.btnCalculerGeneral)
        Me.grpGeneral.Controls.Add(Me.lblMoyenneActuelle)
        Me.grpGeneral.Controls.Add(Me.lblResultatGeneral)
        Me.grpGeneral.Name = "grpGeneral"
        Me.grpGeneral.TabIndex = 4
        '
        'lblObjectifGeneral
        '
        Me.lblObjectifGeneral.Location = New System.Drawing.Point(20, 38)
        Me.lblObjectifGeneral.Text = "Moyenne générale visée"
        Me.lblObjectifGeneral.AutoSize = True
        Me.lblObjectifGeneral.Name = "lblObjectifGeneral"
        '
        'nudObjectifGeneral
        '
        Me.nudObjectifGeneral.Location = New System.Drawing.Point(200, 35)
        Me.nudObjectifGeneral.Size = New System.Drawing.Size(90, 25)
        Me.nudObjectifGeneral.Maximum = New Decimal(New Integer() {20, 0, 0, 0})
        Me.nudObjectifGeneral.Minimum = New Decimal(New Integer() {0, 0, 0, 0})
        Me.nudObjectifGeneral.DecimalPlaces = 2
        Me.nudObjectifGeneral.Increment = New Decimal(New Integer() {5, 0, 0, 65536})
        Me.nudObjectifGeneral.Value = New Decimal(New Integer() {12, 0, 0, 0})
        Me.nudObjectifGeneral.Name = "nudObjectifGeneral"
        Me.nudObjectifGeneral.TabIndex = 5
        '
        'btnCalculerGeneral
        '
        Me.btnCalculerGeneral.Location = New System.Drawing.Point(310, 31)
        Me.btnCalculerGeneral.Size = New System.Drawing.Size(140, 34)
        Me.btnCalculerGeneral.Text = "Calculer"
        Me.btnCalculerGeneral.UseVisualStyleBackColor = False
        Me.btnCalculerGeneral.Name = "btnCalculerGeneral"
        Me.btnCalculerGeneral.TabIndex = 6
        '
        'lblMoyenneActuelle
        '
        Me.lblMoyenneActuelle.Location = New System.Drawing.Point(20, 78)
        Me.lblMoyenneActuelle.Size = New System.Drawing.Size(560, 24)
        Me.lblMoyenneActuelle.Text = ""
        Me.lblMoyenneActuelle.AutoSize = False
        Me.lblMoyenneActuelle.ForeColor = System.Drawing.Color.Gray
        Me.lblMoyenneActuelle.Name = "lblMoyenneActuelle"
        '
        'lblResultatGeneral
        '
        Me.lblResultatGeneral.Location = New System.Drawing.Point(20, 106)
        Me.lblResultatGeneral.Size = New System.Drawing.Size(560, 82)
        Me.lblResultatGeneral.Text = ""
        Me.lblResultatGeneral.AutoSize = False
        Me.lblResultatGeneral.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold)
        Me.lblResultatGeneral.Name = "lblResultatGeneral"
        '
        'btnFermer
        '
        Me.btnFermer.Location = New System.Drawing.Point(500, 566)
        Me.btnFermer.Size = New System.Drawing.Size(120, 38)
        Me.btnFermer.Text = "Fermer"
        Me.btnFermer.UseVisualStyleBackColor = False
        Me.btnFermer.Name = "btnFermer"
        Me.btnFermer.TabIndex = 7
        '
        'FrmSimulateur
        '
        Me.AcceptButton = Me.btnCalculer
        Me.CancelButton = Me.btnFermer
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 17.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(640, 620)
        Me.Controls.Add(Me.grpMatiere)
        Me.Controls.Add(Me.grpGeneral)
        Me.Controls.Add(Me.btnFermer)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.75!)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmSimulateur"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.SymboleFenetre = MonCampusISGE.SymboleAkan.Aya
        Me.TitreFenetre = "Simulateur d'objectif"
        Me.Text = "Simulateur d'objectif - MonCampus ISGE"
        CType(Me.nudObjectifGeneral, System.ComponentModel.ISupportInitialize).EndInit()
        Me.grpGeneral.ResumeLayout(False)
        Me.grpGeneral.PerformLayout()
        CType(Me.nudObjectif, System.ComponentModel.ISupportInitialize).EndInit()
        Me.grpMatiere.ResumeLayout(False)
        Me.grpMatiere.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents grpMatiere As System.Windows.Forms.GroupBox
    Friend WithEvents lblMatiere As System.Windows.Forms.Label
    Friend WithEvents cboMatiere As System.Windows.Forms.ComboBox
    Friend WithEvents lblInfoMatiere As System.Windows.Forms.Label
    Friend WithEvents lblObjectif As System.Windows.Forms.Label
    Friend WithEvents nudObjectif As System.Windows.Forms.NumericUpDown
    Friend WithEvents btnCalculer As System.Windows.Forms.Button
    Friend WithEvents lblResultat As System.Windows.Forms.Label
    Friend WithEvents lblDetail As System.Windows.Forms.Label
    Friend WithEvents grpGeneral As System.Windows.Forms.GroupBox
    Friend WithEvents lblObjectifGeneral As System.Windows.Forms.Label
    Friend WithEvents nudObjectifGeneral As System.Windows.Forms.NumericUpDown
    Friend WithEvents btnCalculerGeneral As System.Windows.Forms.Button
    Friend WithEvents lblMoyenneActuelle As System.Windows.Forms.Label
    Friend WithEvents lblResultatGeneral As System.Windows.Forms.Label
    Friend WithEvents btnFermer As System.Windows.Forms.Button

End Class
