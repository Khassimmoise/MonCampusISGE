<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmBudget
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
        Me.btnMoisPrecedent = New System.Windows.Forms.Button()
        Me.dtpMois = New System.Windows.Forms.DateTimePicker()
        Me.btnMoisSuivant = New System.Windows.Forms.Button()
        Me.lblBudgetMensuel = New System.Windows.Forms.Label()
        Me.crtRevenus = New MonCampusISGE.CarteIndicateur()
        Me.crtDepenses = New MonCampusISGE.CarteIndicateur()
        Me.crtSolde = New MonCampusISGE.CarteIndicateur()
        Me.lblTitreAlerte = New System.Windows.Forms.Label()
        Me.prgBudget = New System.Windows.Forms.ProgressBar()
        Me.lblAlerte = New System.Windows.Forms.Label()
        Me.lblProjection = New System.Windows.Forms.Label()
        Me.lblComparaison = New System.Windows.Forms.Label()
        Me.dgvOperations = New System.Windows.Forms.DataGridView()
        Me.graDepenses = New MonCampusISGE.GraphiqueAnneau()
        Me.btnAjouter = New System.Windows.Forms.Button()
        Me.btnModifier = New System.Windows.Forms.Button()
        Me.btnSupprimer = New System.Windows.Forms.Button()
        Me.btnExporterCsv = New System.Windows.Forms.Button()
        Me.btnFermer = New System.Windows.Forms.Button()
        Me.dlgExporter = New System.Windows.Forms.SaveFileDialog()
        Me.crtRevenus.SuspendLayout()
        Me.crtDepenses.SuspendLayout()
        Me.crtSolde.SuspendLayout()
        CType(Me.dgvOperations, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'btnMoisPrecedent
        '
        Me.btnMoisPrecedent.Location = New System.Drawing.Point(20, 88)
        Me.btnMoisPrecedent.Size = New System.Drawing.Size(40, 30)
        Me.btnMoisPrecedent.Text = "◀"
        Me.btnMoisPrecedent.UseVisualStyleBackColor = False
        Me.btnMoisPrecedent.Name = "btnMoisPrecedent"
        Me.btnMoisPrecedent.TabIndex = 0
        '
        'dtpMois
        '
        Me.dtpMois.Location = New System.Drawing.Point(66, 90)
        Me.dtpMois.Size = New System.Drawing.Size(200, 25)
        Me.dtpMois.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpMois.CustomFormat = "MMMM yyyy"
        Me.dtpMois.ShowUpDown = True
        Me.dtpMois.Name = "dtpMois"
        Me.dtpMois.TabIndex = 1
        '
        'btnMoisSuivant
        '
        Me.btnMoisSuivant.Location = New System.Drawing.Point(272, 88)
        Me.btnMoisSuivant.Size = New System.Drawing.Size(40, 30)
        Me.btnMoisSuivant.Text = "▶"
        Me.btnMoisSuivant.UseVisualStyleBackColor = False
        Me.btnMoisSuivant.Name = "btnMoisSuivant"
        Me.btnMoisSuivant.TabIndex = 2
        '
        'lblBudgetMensuel
        '
        Me.lblBudgetMensuel.Location = New System.Drawing.Point(330, 94)
        Me.lblBudgetMensuel.Size = New System.Drawing.Size(520, 22)
        Me.lblBudgetMensuel.Text = ""
        Me.lblBudgetMensuel.AutoSize = False
        Me.lblBudgetMensuel.ForeColor = System.Drawing.Color.Gray
        Me.lblBudgetMensuel.Name = "lblBudgetMensuel"
        '
        'crtRevenus
        '
        Me.crtRevenus.Location = New System.Drawing.Point(20, 130)
        Me.crtRevenus.Size = New System.Drawing.Size(270, 120)
        Me.crtRevenus.Titre = "Revenus"
        Me.crtRevenus.Symbole = MonCampusISGE.SymboleAkan.BeseSaka
        Me.crtRevenus.Name = "crtRevenus"
        '
        'crtDepenses
        '
        Me.crtDepenses.Location = New System.Drawing.Point(300, 130)
        Me.crtDepenses.Size = New System.Drawing.Size(270, 120)
        Me.crtDepenses.Titre = "Dépenses"
        Me.crtDepenses.Symbole = MonCampusISGE.SymboleAkan.BeseSaka
        Me.crtDepenses.Name = "crtDepenses"
        '
        'crtSolde
        '
        Me.crtSolde.Location = New System.Drawing.Point(580, 130)
        Me.crtSolde.Size = New System.Drawing.Size(270, 120)
        Me.crtSolde.Titre = "Solde du mois"
        Me.crtSolde.Symbole = MonCampusISGE.SymboleAkan.BeseSaka
        Me.crtSolde.Name = "crtSolde"
        '
        'lblTitreAlerte
        '
        Me.lblTitreAlerte.Location = New System.Drawing.Point(866, 130)
        Me.lblTitreAlerte.Text = "Budget utilisé"
        Me.lblTitreAlerte.AutoSize = True
        Me.lblTitreAlerte.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold)
        Me.lblTitreAlerte.Name = "lblTitreAlerte"
        '
        'prgBudget
        '
        Me.prgBudget.Location = New System.Drawing.Point(866, 156)
        Me.prgBudget.Size = New System.Drawing.Size(294, 16)
        Me.prgBudget.Name = "prgBudget"
        Me.prgBudget.TabIndex = 3
        '
        'lblAlerte
        '
        Me.lblAlerte.Location = New System.Drawing.Point(866, 178)
        Me.lblAlerte.Size = New System.Drawing.Size(294, 44)
        Me.lblAlerte.Text = ""
        Me.lblAlerte.AutoSize = False
        Me.lblAlerte.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold)
        Me.lblAlerte.Name = "lblAlerte"
        '
        'lblProjection
        '
        Me.lblProjection.Location = New System.Drawing.Point(866, 222)
        Me.lblProjection.Size = New System.Drawing.Size(294, 40)
        Me.lblProjection.Text = ""
        Me.lblProjection.AutoSize = False
        Me.lblProjection.ForeColor = System.Drawing.Color.Gray
        Me.lblProjection.Font = New System.Drawing.Font("Segoe UI", 8.25!)
        Me.lblProjection.Name = "lblProjection"
        '
        'lblComparaison
        '
        Me.lblComparaison.Location = New System.Drawing.Point(20, 256)
        Me.lblComparaison.Size = New System.Drawing.Size(830, 20)
        Me.lblComparaison.Text = ""
        Me.lblComparaison.AutoSize = False
        Me.lblComparaison.ForeColor = System.Drawing.Color.Gray
        Me.lblComparaison.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Italic)
        Me.lblComparaison.Name = "lblComparaison"
        '
        'dgvOperations
        '
        Me.dgvOperations.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvOperations.Location = New System.Drawing.Point(20, 280)
        Me.dgvOperations.Size = New System.Drawing.Size(700, 404)
        Me.dgvOperations.AllowUserToAddRows = False
        Me.dgvOperations.AllowUserToDeleteRows = False
        Me.dgvOperations.AllowUserToResizeRows = False
        Me.dgvOperations.ReadOnly = True
        Me.dgvOperations.RowHeadersVisible = False
        Me.dgvOperations.MultiSelect = False
        Me.dgvOperations.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvOperations.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvOperations.Name = "dgvOperations"
        Me.dgvOperations.TabIndex = 4
        '
        'graDepenses
        '
        Me.graDepenses.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right Or System.Windows.Forms.AnchorStyles.Bottom), System.Windows.Forms.AnchorStyles)
        Me.graDepenses.Location = New System.Drawing.Point(740, 280)
        Me.graDepenses.Size = New System.Drawing.Size(420, 404)
        Me.graDepenses.Titre = "Dépenses par catégorie"
        Me.graDepenses.Name = "graDepenses"
        '
        'btnAjouter
        '
        Me.btnAjouter.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnAjouter.Location = New System.Drawing.Point(20, 700)
        Me.btnAjouter.Size = New System.Drawing.Size(120, 38)
        Me.btnAjouter.Text = "Ajouter"
        Me.btnAjouter.UseVisualStyleBackColor = False
        Me.btnAjouter.Name = "btnAjouter"
        Me.btnAjouter.TabIndex = 5
        '
        'btnModifier
        '
        Me.btnModifier.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnModifier.Location = New System.Drawing.Point(150, 700)
        Me.btnModifier.Size = New System.Drawing.Size(120, 38)
        Me.btnModifier.Text = "Modifier"
        Me.btnModifier.UseVisualStyleBackColor = False
        Me.btnModifier.Name = "btnModifier"
        Me.btnModifier.TabIndex = 6
        '
        'btnSupprimer
        '
        Me.btnSupprimer.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnSupprimer.Location = New System.Drawing.Point(280, 700)
        Me.btnSupprimer.Size = New System.Drawing.Size(120, 38)
        Me.btnSupprimer.Text = "Supprimer"
        Me.btnSupprimer.UseVisualStyleBackColor = False
        Me.btnSupprimer.Name = "btnSupprimer"
        Me.btnSupprimer.TabIndex = 7
        '
        'btnExporterCsv
        '
        Me.btnExporterCsv.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnExporterCsv.Location = New System.Drawing.Point(870, 700)
        Me.btnExporterCsv.Size = New System.Drawing.Size(160, 38)
        Me.btnExporterCsv.Text = "Exporter en CSV"
        Me.btnExporterCsv.UseVisualStyleBackColor = False
        Me.btnExporterCsv.Name = "btnExporterCsv"
        Me.btnExporterCsv.TabIndex = 8
        '
        'btnFermer
        '
        Me.btnFermer.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnFermer.Location = New System.Drawing.Point(1040, 700)
        Me.btnFermer.Size = New System.Drawing.Size(120, 38)
        Me.btnFermer.Text = "Fermer"
        Me.btnFermer.UseVisualStyleBackColor = False
        Me.btnFermer.Name = "btnFermer"
        Me.btnFermer.TabIndex = 9
        '
        'dlgExporter
        '
        Me.dlgExporter.Filter = "Fichier CSV (*.csv)|*.csv"
        Me.dlgExporter.Title = "Exporter les opérations du mois"
        '
        'FrmBudget
        '
        Me.CancelButton = Me.btnFermer
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 17.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1180, 760)
        Me.Controls.Add(Me.btnMoisPrecedent)
        Me.Controls.Add(Me.dtpMois)
        Me.Controls.Add(Me.btnMoisSuivant)
        Me.Controls.Add(Me.lblBudgetMensuel)
        Me.Controls.Add(Me.crtRevenus)
        Me.Controls.Add(Me.crtDepenses)
        Me.Controls.Add(Me.crtSolde)
        Me.Controls.Add(Me.lblTitreAlerte)
        Me.Controls.Add(Me.prgBudget)
        Me.Controls.Add(Me.lblAlerte)
        Me.Controls.Add(Me.lblProjection)
        Me.Controls.Add(Me.lblComparaison)
        Me.Controls.Add(Me.dgvOperations)
        Me.Controls.Add(Me.graDepenses)
        Me.Controls.Add(Me.btnAjouter)
        Me.Controls.Add(Me.btnModifier)
        Me.Controls.Add(Me.btnSupprimer)
        Me.Controls.Add(Me.btnExporterCsv)
        Me.Controls.Add(Me.btnFermer)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.75!)
        Me.MinimumSize = New System.Drawing.Size(1100, 720)
        Me.Name = "FrmBudget"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.SymboleFenetre = MonCampusISGE.SymboleAkan.BeseSaka
        Me.TitreFenetre = "Budget"
        Me.Text = "Budget - MonCampus ISGE"
        CType(Me.dgvOperations, System.ComponentModel.ISupportInitialize).EndInit()
        Me.crtSolde.ResumeLayout(False)
        Me.crtSolde.PerformLayout()
        Me.crtDepenses.ResumeLayout(False)
        Me.crtDepenses.PerformLayout()
        Me.crtRevenus.ResumeLayout(False)
        Me.crtRevenus.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents btnMoisPrecedent As System.Windows.Forms.Button
    Friend WithEvents dtpMois As System.Windows.Forms.DateTimePicker
    Friend WithEvents btnMoisSuivant As System.Windows.Forms.Button
    Friend WithEvents lblBudgetMensuel As System.Windows.Forms.Label
    Friend WithEvents crtRevenus As MonCampusISGE.CarteIndicateur
    Friend WithEvents crtDepenses As MonCampusISGE.CarteIndicateur
    Friend WithEvents crtSolde As MonCampusISGE.CarteIndicateur
    Friend WithEvents lblTitreAlerte As System.Windows.Forms.Label
    Friend WithEvents prgBudget As System.Windows.Forms.ProgressBar
    Friend WithEvents lblAlerte As System.Windows.Forms.Label
    Friend WithEvents lblProjection As System.Windows.Forms.Label
    Friend WithEvents lblComparaison As System.Windows.Forms.Label
    Friend WithEvents dgvOperations As System.Windows.Forms.DataGridView
    Friend WithEvents graDepenses As MonCampusISGE.GraphiqueAnneau
    Friend WithEvents btnAjouter As System.Windows.Forms.Button
    Friend WithEvents btnModifier As System.Windows.Forms.Button
    Friend WithEvents btnSupprimer As System.Windows.Forms.Button
    Friend WithEvents btnExporterCsv As System.Windows.Forms.Button
    Friend WithEvents btnFermer As System.Windows.Forms.Button
    Friend WithEvents dlgExporter As System.Windows.Forms.SaveFileDialog

End Class
