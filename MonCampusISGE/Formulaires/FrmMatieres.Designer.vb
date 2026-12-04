<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmMatieres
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
        Me.dgvMatieres = New System.Windows.Forms.DataGridView()
        Me.grpMatiere = New System.Windows.Forms.GroupBox()
        Me.lblLibelle = New System.Windows.Forms.Label()
        Me.txtLibelle = New System.Windows.Forms.TextBox()
        Me.lblCoefficient = New System.Windows.Forms.Label()
        Me.nudCoefficient = New System.Windows.Forms.NumericUpDown()
        Me.lblPoidsExamen = New System.Windows.Forms.Label()
        Me.nudPoidsExamen = New System.Windows.Forms.NumericUpDown()
        Me.lblPourcent = New System.Windows.Forms.Label()
        Me.lblEnseignant = New System.Windows.Forms.Label()
        Me.txtEnseignant = New System.Windows.Forms.TextBox()
        Me.lblCouleur = New System.Windows.Forms.Label()
        Me.pnlCouleur = New System.Windows.Forms.Panel()
        Me.btnCouleur = New System.Windows.Forms.Button()
        Me.lblInfoCascade = New System.Windows.Forms.Label()
        Me.btnNouveau = New System.Windows.Forms.Button()
        Me.btnEnregistrer = New System.Windows.Forms.Button()
        Me.btnSupprimer = New System.Windows.Forms.Button()
        Me.lblNombre = New System.Windows.Forms.Label()
        Me.btnFermer = New System.Windows.Forms.Button()
        Me.dlgCouleur = New System.Windows.Forms.ColorDialog()
        Me.errSaisie = New System.Windows.Forms.ErrorProvider(Me.components)
        CType(Me.dgvMatieres, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.grpMatiere.SuspendLayout()
        CType(Me.nudCoefficient, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.nudPoidsExamen, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlCouleur.SuspendLayout()
        CType(Me.errSaisie, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'dgvMatieres
        '
        Me.dgvMatieres.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvMatieres.Location = New System.Drawing.Point(20, 86)
        Me.dgvMatieres.Size = New System.Drawing.Size(580, 494)
        Me.dgvMatieres.AllowUserToAddRows = False
        Me.dgvMatieres.AllowUserToDeleteRows = False
        Me.dgvMatieres.AllowUserToResizeRows = False
        Me.dgvMatieres.ReadOnly = True
        Me.dgvMatieres.RowHeadersVisible = False
        Me.dgvMatieres.MultiSelect = False
        Me.dgvMatieres.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvMatieres.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvMatieres.Name = "dgvMatieres"
        Me.dgvMatieres.TabIndex = 0
        '
        'grpMatiere
        '
        Me.grpMatiere.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.grpMatiere.Location = New System.Drawing.Point(620, 86)
        Me.grpMatiere.Size = New System.Drawing.Size(360, 380)
        Me.grpMatiere.Text = "Matière"
        Me.grpMatiere.Controls.Add(Me.lblLibelle)
        Me.grpMatiere.Controls.Add(Me.txtLibelle)
        Me.grpMatiere.Controls.Add(Me.lblCoefficient)
        Me.grpMatiere.Controls.Add(Me.nudCoefficient)
        Me.grpMatiere.Controls.Add(Me.lblPoidsExamen)
        Me.grpMatiere.Controls.Add(Me.nudPoidsExamen)
        Me.grpMatiere.Controls.Add(Me.lblPourcent)
        Me.grpMatiere.Controls.Add(Me.lblEnseignant)
        Me.grpMatiere.Controls.Add(Me.txtEnseignant)
        Me.grpMatiere.Controls.Add(Me.lblCouleur)
        Me.grpMatiere.Controls.Add(Me.pnlCouleur)
        Me.grpMatiere.Controls.Add(Me.btnCouleur)
        Me.grpMatiere.Controls.Add(Me.lblInfoCascade)
        Me.grpMatiere.Controls.Add(Me.btnNouveau)
        Me.grpMatiere.Controls.Add(Me.btnEnregistrer)
        Me.grpMatiere.Controls.Add(Me.btnSupprimer)
        Me.grpMatiere.Name = "grpMatiere"
        Me.grpMatiere.TabIndex = 1
        '
        'lblLibelle
        '
        Me.lblLibelle.Location = New System.Drawing.Point(15, 35)
        Me.lblLibelle.Text = "Libellé"
        Me.lblLibelle.AutoSize = True
        Me.lblLibelle.Name = "lblLibelle"
        '
        'txtLibelle
        '
        Me.txtLibelle.Location = New System.Drawing.Point(130, 32)
        Me.txtLibelle.Size = New System.Drawing.Size(210, 25)
        Me.txtLibelle.Name = "txtLibelle"
        Me.txtLibelle.TabIndex = 2
        '
        'lblCoefficient
        '
        Me.lblCoefficient.Location = New System.Drawing.Point(15, 71)
        Me.lblCoefficient.Text = "Coefficient"
        Me.lblCoefficient.AutoSize = True
        Me.lblCoefficient.Name = "lblCoefficient"
        '
        'nudCoefficient
        '
        Me.nudCoefficient.Location = New System.Drawing.Point(130, 68)
        Me.nudCoefficient.Size = New System.Drawing.Size(80, 25)
        Me.nudCoefficient.Maximum = New Decimal(New Integer() {10, 0, 0, 0})
        Me.nudCoefficient.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        Me.nudCoefficient.Value = New Decimal(New Integer() {1, 0, 0, 0})
        Me.nudCoefficient.Name = "nudCoefficient"
        Me.nudCoefficient.TabIndex = 3
        '
        'lblPoidsExamen
        '
        Me.lblPoidsExamen.Location = New System.Drawing.Point(15, 107)
        Me.lblPoidsExamen.Text = "Poids examen"
        Me.lblPoidsExamen.AutoSize = True
        Me.lblPoidsExamen.Name = "lblPoidsExamen"
        '
        'nudPoidsExamen
        '
        Me.nudPoidsExamen.Location = New System.Drawing.Point(130, 104)
        Me.nudPoidsExamen.Size = New System.Drawing.Size(80, 25)
        Me.nudPoidsExamen.Maximum = New Decimal(New Integer() {100, 0, 0, 0})
        Me.nudPoidsExamen.Minimum = New Decimal(New Integer() {0, 0, 0, 0})
        Me.nudPoidsExamen.Increment = New Decimal(New Integer() {5, 0, 0, 0})
        Me.nudPoidsExamen.Value = New Decimal(New Integer() {60, 0, 0, 0})
        Me.nudPoidsExamen.Name = "nudPoidsExamen"
        Me.nudPoidsExamen.TabIndex = 4
        '
        'lblPourcent
        '
        Me.lblPourcent.Location = New System.Drawing.Point(215, 107)
        Me.lblPourcent.Text = "%"
        Me.lblPourcent.AutoSize = True
        Me.lblPourcent.Name = "lblPourcent"
        '
        'lblEnseignant
        '
        Me.lblEnseignant.Location = New System.Drawing.Point(15, 143)
        Me.lblEnseignant.Text = "Enseignant"
        Me.lblEnseignant.AutoSize = True
        Me.lblEnseignant.Name = "lblEnseignant"
        '
        'txtEnseignant
        '
        Me.txtEnseignant.Location = New System.Drawing.Point(130, 140)
        Me.txtEnseignant.Size = New System.Drawing.Size(210, 25)
        Me.txtEnseignant.Name = "txtEnseignant"
        Me.txtEnseignant.TabIndex = 5
        '
        'lblCouleur
        '
        Me.lblCouleur.Location = New System.Drawing.Point(15, 181)
        Me.lblCouleur.Text = "Couleur"
        Me.lblCouleur.AutoSize = True
        Me.lblCouleur.Name = "lblCouleur"
        '
        'pnlCouleur
        '
        Me.pnlCouleur.Location = New System.Drawing.Point(130, 176)
        Me.pnlCouleur.Size = New System.Drawing.Size(40, 30)
        Me.pnlCouleur.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlCouleur.Tag = "garder"
        Me.pnlCouleur.Name = "pnlCouleur"
        Me.pnlCouleur.TabIndex = 6
        '
        'btnCouleur
        '
        Me.btnCouleur.Location = New System.Drawing.Point(180, 175)
        Me.btnCouleur.Size = New System.Drawing.Size(160, 32)
        Me.btnCouleur.Text = "Choisir..."
        Me.btnCouleur.UseVisualStyleBackColor = False
        Me.btnCouleur.Name = "btnCouleur"
        Me.btnCouleur.TabIndex = 7
        '
        'lblInfoCascade
        '
        Me.lblInfoCascade.Location = New System.Drawing.Point(15, 220)
        Me.lblInfoCascade.Size = New System.Drawing.Size(330, 40)
        Me.lblInfoCascade.Text = "Attention : supprimer une matière supprime aussi ses notes et ses cours."
        Me.lblInfoCascade.AutoSize = False
        Me.lblInfoCascade.ForeColor = System.Drawing.Color.Gray
        Me.lblInfoCascade.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Italic)
        Me.lblInfoCascade.Name = "lblInfoCascade"
        '
        'btnNouveau
        '
        Me.btnNouveau.Location = New System.Drawing.Point(15, 272)
        Me.btnNouveau.Size = New System.Drawing.Size(160, 36)
        Me.btnNouveau.Text = "Nouvelle"
        Me.btnNouveau.UseVisualStyleBackColor = False
        Me.btnNouveau.Name = "btnNouveau"
        Me.btnNouveau.TabIndex = 8
        '
        'btnEnregistrer
        '
        Me.btnEnregistrer.Location = New System.Drawing.Point(185, 272)
        Me.btnEnregistrer.Size = New System.Drawing.Size(160, 36)
        Me.btnEnregistrer.Text = "Enregistrer"
        Me.btnEnregistrer.UseVisualStyleBackColor = False
        Me.btnEnregistrer.Name = "btnEnregistrer"
        Me.btnEnregistrer.TabIndex = 9
        '
        'btnSupprimer
        '
        Me.btnSupprimer.Location = New System.Drawing.Point(15, 320)
        Me.btnSupprimer.Size = New System.Drawing.Size(330, 36)
        Me.btnSupprimer.Text = "Supprimer la matière"
        Me.btnSupprimer.UseVisualStyleBackColor = False
        Me.btnSupprimer.Name = "btnSupprimer"
        Me.btnSupprimer.TabIndex = 10
        '
        'lblNombre
        '
        Me.lblNombre.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblNombre.Location = New System.Drawing.Point(620, 480)
        Me.lblNombre.Size = New System.Drawing.Size(360, 22)
        Me.lblNombre.Text = ""
        Me.lblNombre.AutoSize = False
        Me.lblNombre.ForeColor = System.Drawing.Color.Gray
        Me.lblNombre.Name = "lblNombre"
        '
        'btnFermer
        '
        Me.btnFermer.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnFermer.Location = New System.Drawing.Point(860, 546)
        Me.btnFermer.Size = New System.Drawing.Size(120, 36)
        Me.btnFermer.Text = "Fermer"
        Me.btnFermer.UseVisualStyleBackColor = False
        Me.btnFermer.Name = "btnFermer"
        Me.btnFermer.TabIndex = 11
        '
        'dlgCouleur
        '
        Me.dlgCouleur.FullOpen = True
        '
        'errSaisie
        '
        Me.errSaisie.ContainerControl = Me
        Me.errSaisie.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink
        '
        'FrmMatieres
        '
        Me.CancelButton = Me.btnFermer
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 17.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1000, 600)
        Me.Controls.Add(Me.dgvMatieres)
        Me.Controls.Add(Me.grpMatiere)
        Me.Controls.Add(Me.lblNombre)
        Me.Controls.Add(Me.btnFermer)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.75!)
        Me.MinimumSize = New System.Drawing.Size(900, 560)
        Me.Name = "FrmMatieres"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.SymboleFenetre = MonCampusISGE.SymboleAkan.MateMasie
        Me.TitreFenetre = "Mes matières"
        Me.Text = "Mes matières - MonCampus ISGE"
        CType(Me.errSaisie, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlCouleur.ResumeLayout(False)
        Me.pnlCouleur.PerformLayout()
        CType(Me.nudPoidsExamen, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.nudCoefficient, System.ComponentModel.ISupportInitialize).EndInit()
        Me.grpMatiere.ResumeLayout(False)
        Me.grpMatiere.PerformLayout()
        CType(Me.dgvMatieres, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents dgvMatieres As System.Windows.Forms.DataGridView
    Friend WithEvents grpMatiere As System.Windows.Forms.GroupBox
    Friend WithEvents lblLibelle As System.Windows.Forms.Label
    Friend WithEvents txtLibelle As System.Windows.Forms.TextBox
    Friend WithEvents lblCoefficient As System.Windows.Forms.Label
    Friend WithEvents nudCoefficient As System.Windows.Forms.NumericUpDown
    Friend WithEvents lblPoidsExamen As System.Windows.Forms.Label
    Friend WithEvents nudPoidsExamen As System.Windows.Forms.NumericUpDown
    Friend WithEvents lblPourcent As System.Windows.Forms.Label
    Friend WithEvents lblEnseignant As System.Windows.Forms.Label
    Friend WithEvents txtEnseignant As System.Windows.Forms.TextBox
    Friend WithEvents lblCouleur As System.Windows.Forms.Label
    Friend WithEvents pnlCouleur As System.Windows.Forms.Panel
    Friend WithEvents btnCouleur As System.Windows.Forms.Button
    Friend WithEvents lblInfoCascade As System.Windows.Forms.Label
    Friend WithEvents btnNouveau As System.Windows.Forms.Button
    Friend WithEvents btnEnregistrer As System.Windows.Forms.Button
    Friend WithEvents btnSupprimer As System.Windows.Forms.Button
    Friend WithEvents lblNombre As System.Windows.Forms.Label
    Friend WithEvents btnFermer As System.Windows.Forms.Button
    Friend WithEvents dlgCouleur As System.Windows.Forms.ColorDialog
    Friend WithEvents errSaisie As System.Windows.Forms.ErrorProvider

End Class
