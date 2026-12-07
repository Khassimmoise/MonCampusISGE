<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmContacts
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
        Me.lblRecherche = New System.Windows.Forms.Label()
        Me.txtRecherche = New System.Windows.Forms.TextBox()
        Me.lblNombre = New System.Windows.Forms.Label()
        Me.dgvContacts = New System.Windows.Forms.DataGridView()
        Me.btnAjouter = New System.Windows.Forms.Button()
        Me.btnModifier = New System.Windows.Forms.Button()
        Me.btnSupprimer = New System.Windows.Forms.Button()
        Me.btnImporterCsv = New System.Windows.Forms.Button()
        Me.btnExporterCsv = New System.Windows.Forms.Button()
        Me.btnFermer = New System.Windows.Forms.Button()
        Me.dlgExporter = New System.Windows.Forms.SaveFileDialog()
        Me.dlgImporter = New System.Windows.Forms.OpenFileDialog()
        CType(Me.dgvContacts, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblRecherche
        '
        Me.lblRecherche.Location = New System.Drawing.Point(20, 92)
        Me.lblRecherche.Text = "Rechercher :"
        Me.lblRecherche.AutoSize = True
        Me.lblRecherche.Name = "lblRecherche"
        '
        'txtRecherche
        '
        Me.txtRecherche.Location = New System.Drawing.Point(110, 88)
        Me.txtRecherche.Size = New System.Drawing.Size(360, 25)
        Me.txtRecherche.PlaceholderText = "Nom, prénom ou téléphone…"
        Me.txtRecherche.Name = "txtRecherche"
        Me.txtRecherche.TabIndex = 0
        '
        'lblNombre
        '
        Me.lblNombre.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblNombre.Location = New System.Drawing.Point(500, 90)
        Me.lblNombre.Size = New System.Drawing.Size(480, 24)
        Me.lblNombre.Text = ""
        Me.lblNombre.AutoSize = False
        Me.lblNombre.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lblNombre.ForeColor = System.Drawing.Color.Gray
        Me.lblNombre.Name = "lblNombre"
        '
        'dgvContacts
        '
        Me.dgvContacts.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvContacts.Location = New System.Drawing.Point(20, 124)
        Me.dgvContacts.Size = New System.Drawing.Size(960, 440)
        Me.dgvContacts.AllowUserToAddRows = False
        Me.dgvContacts.AllowUserToDeleteRows = False
        Me.dgvContacts.AllowUserToResizeRows = False
        Me.dgvContacts.ReadOnly = True
        Me.dgvContacts.RowHeadersVisible = False
        Me.dgvContacts.MultiSelect = False
        Me.dgvContacts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvContacts.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvContacts.Name = "dgvContacts"
        Me.dgvContacts.TabIndex = 1
        '
        'btnAjouter
        '
        Me.btnAjouter.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnAjouter.Location = New System.Drawing.Point(20, 580)
        Me.btnAjouter.Size = New System.Drawing.Size(110, 38)
        Me.btnAjouter.Text = "Ajouter"
        Me.btnAjouter.UseVisualStyleBackColor = False
        Me.btnAjouter.Name = "btnAjouter"
        Me.btnAjouter.TabIndex = 2
        '
        'btnModifier
        '
        Me.btnModifier.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnModifier.Location = New System.Drawing.Point(140, 580)
        Me.btnModifier.Size = New System.Drawing.Size(110, 38)
        Me.btnModifier.Text = "Modifier"
        Me.btnModifier.UseVisualStyleBackColor = False
        Me.btnModifier.Name = "btnModifier"
        Me.btnModifier.TabIndex = 3
        '
        'btnSupprimer
        '
        Me.btnSupprimer.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnSupprimer.Location = New System.Drawing.Point(260, 580)
        Me.btnSupprimer.Size = New System.Drawing.Size(110, 38)
        Me.btnSupprimer.Text = "Supprimer"
        Me.btnSupprimer.UseVisualStyleBackColor = False
        Me.btnSupprimer.Name = "btnSupprimer"
        Me.btnSupprimer.TabIndex = 4
        '
        'btnImporterCsv
        '
        Me.btnImporterCsv.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnImporterCsv.Location = New System.Drawing.Point(560, 580)
        Me.btnImporterCsv.Size = New System.Drawing.Size(150, 38)
        Me.btnImporterCsv.Text = "Importer CSV..."
        Me.btnImporterCsv.UseVisualStyleBackColor = False
        Me.btnImporterCsv.Name = "btnImporterCsv"
        Me.btnImporterCsv.TabIndex = 5
        '
        'btnExporterCsv
        '
        Me.btnExporterCsv.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnExporterCsv.Location = New System.Drawing.Point(720, 580)
        Me.btnExporterCsv.Size = New System.Drawing.Size(150, 38)
        Me.btnExporterCsv.Text = "Exporter CSV..."
        Me.btnExporterCsv.UseVisualStyleBackColor = False
        Me.btnExporterCsv.Name = "btnExporterCsv"
        Me.btnExporterCsv.TabIndex = 6
        '
        'btnFermer
        '
        Me.btnFermer.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnFermer.Location = New System.Drawing.Point(880, 580)
        Me.btnFermer.Size = New System.Drawing.Size(100, 38)
        Me.btnFermer.Text = "Fermer"
        Me.btnFermer.UseVisualStyleBackColor = False
        Me.btnFermer.Name = "btnFermer"
        Me.btnFermer.TabIndex = 7
        '
        'dlgExporter
        '
        Me.dlgExporter.Filter = "Fichier CSV (*.csv)|*.csv"
        Me.dlgExporter.Title = "Exporter l'annuaire"
        Me.dlgExporter.FileName = "annuaire_promotion.csv"
        '
        'dlgImporter
        '
        Me.dlgImporter.Filter = "Fichier CSV (*.csv)|*.csv"
        Me.dlgImporter.Title = "Importer un annuaire (Nom;Prénom;Téléphone;E-mail;Filière)"
        '
        'FrmContacts
        '
        Me.CancelButton = Me.btnFermer
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 17.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1000, 640)
        Me.Controls.Add(Me.lblRecherche)
        Me.Controls.Add(Me.txtRecherche)
        Me.Controls.Add(Me.lblNombre)
        Me.Controls.Add(Me.dgvContacts)
        Me.Controls.Add(Me.btnAjouter)
        Me.Controls.Add(Me.btnModifier)
        Me.Controls.Add(Me.btnSupprimer)
        Me.Controls.Add(Me.btnImporterCsv)
        Me.Controls.Add(Me.btnExporterCsv)
        Me.Controls.Add(Me.btnFermer)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.75!)
        Me.MinimumSize = New System.Drawing.Size(900, 560)
        Me.Name = "FrmContacts"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.SymboleFenetre = MonCampusISGE.SymboleAkan.Nkonsonkonson
        Me.TitreFenetre = "Annuaire de la promotion"
        Me.Text = "Annuaire de la promotion - MonCampus ISGE"
        CType(Me.dgvContacts, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblRecherche As System.Windows.Forms.Label
    Friend WithEvents txtRecherche As System.Windows.Forms.TextBox
    Friend WithEvents lblNombre As System.Windows.Forms.Label
    Friend WithEvents dgvContacts As System.Windows.Forms.DataGridView
    Friend WithEvents btnAjouter As System.Windows.Forms.Button
    Friend WithEvents btnModifier As System.Windows.Forms.Button
    Friend WithEvents btnSupprimer As System.Windows.Forms.Button
    Friend WithEvents btnImporterCsv As System.Windows.Forms.Button
    Friend WithEvents btnExporterCsv As System.Windows.Forms.Button
    Friend WithEvents btnFermer As System.Windows.Forms.Button
    Friend WithEvents dlgExporter As System.Windows.Forms.SaveFileDialog
    Friend WithEvents dlgImporter As System.Windows.Forms.OpenFileDialog

End Class
