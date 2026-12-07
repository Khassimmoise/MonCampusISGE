<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmNotes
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
        Me.lblMatiere = New System.Windows.Forms.Label()
        Me.cboMatiere = New System.Windows.Forms.ComboBox()
        Me.dgvNotes = New System.Windows.Forms.DataGridView()
        Me.grpSaisie = New System.Windows.Forms.GroupBox()
        Me.rdoDevoir = New System.Windows.Forms.RadioButton()
        Me.rdoExamen = New System.Windows.Forms.RadioButton()
        Me.lblTypeNote = New System.Windows.Forms.Label()
        Me.lblValeur = New System.Windows.Forms.Label()
        Me.txtValeur = New MonCampusISGE.ZoneNumerique()
        Me.lblDateNote = New System.Windows.Forms.Label()
        Me.dtpDateNote = New System.Windows.Forms.DateTimePicker()
        Me.lblCommentaire = New System.Windows.Forms.Label()
        Me.txtCommentaire = New System.Windows.Forms.TextBox()
        Me.btnNouvelle = New System.Windows.Forms.Button()
        Me.btnAjouter = New System.Windows.Forms.Button()
        Me.btnModifier = New System.Windows.Forms.Button()
        Me.btnSupprimer = New System.Windows.Forms.Button()
        Me.lblAideNote = New System.Windows.Forms.Label()
        Me.lblRecap = New System.Windows.Forms.Label()
        Me.dgvRecap = New System.Windows.Forms.DataGridView()
        Me.graMoyennes = New MonCampusISGE.GraphiqueBarres()
        Me.lblMoyenneGenerale = New System.Windows.Forms.Label()
        Me.lblMention = New System.Windows.Forms.Label()
        Me.lblForteFaible = New System.Windows.Forms.Label()
        Me.btnSimulateur = New System.Windows.Forms.Button()
        Me.btnImprimerReleve = New System.Windows.Forms.Button()
        Me.btnFermer = New System.Windows.Forms.Button()
        Me.errSaisie = New System.Windows.Forms.ErrorProvider(Me.components)
        CType(Me.dgvNotes, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.grpSaisie.SuspendLayout()
        CType(Me.dgvRecap, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.errSaisie, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblMatiere
        '
        Me.lblMatiere.Location = New System.Drawing.Point(20, 90)
        Me.lblMatiere.Text = "Matière :"
        Me.lblMatiere.AutoSize = True
        Me.lblMatiere.Name = "lblMatiere"
        '
        'cboMatiere
        '
        Me.cboMatiere.Location = New System.Drawing.Point(90, 86)
        Me.cboMatiere.Size = New System.Drawing.Size(300, 25)
        Me.cboMatiere.FormattingEnabled = True
        Me.cboMatiere.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboMatiere.Name = "cboMatiere"
        Me.cboMatiere.TabIndex = 0
        '
        'dgvNotes
        '
        Me.dgvNotes.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.dgvNotes.Location = New System.Drawing.Point(20, 122)
        Me.dgvNotes.Size = New System.Drawing.Size(560, 252)
        Me.dgvNotes.AllowUserToAddRows = False
        Me.dgvNotes.AllowUserToDeleteRows = False
        Me.dgvNotes.AllowUserToResizeRows = False
        Me.dgvNotes.ReadOnly = True
        Me.dgvNotes.RowHeadersVisible = False
        Me.dgvNotes.MultiSelect = False
        Me.dgvNotes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvNotes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvNotes.Name = "dgvNotes"
        Me.dgvNotes.TabIndex = 1
        '
        'grpSaisie
        '
        Me.grpSaisie.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.grpSaisie.Location = New System.Drawing.Point(600, 84)
        Me.grpSaisie.Size = New System.Drawing.Size(560, 290)
        Me.grpSaisie.Text = "Saisir une note"
        Me.grpSaisie.Controls.Add(Me.rdoDevoir)
        Me.grpSaisie.Controls.Add(Me.rdoExamen)
        Me.grpSaisie.Controls.Add(Me.lblTypeNote)
        Me.grpSaisie.Controls.Add(Me.lblValeur)
        Me.grpSaisie.Controls.Add(Me.txtValeur)
        Me.grpSaisie.Controls.Add(Me.lblDateNote)
        Me.grpSaisie.Controls.Add(Me.dtpDateNote)
        Me.grpSaisie.Controls.Add(Me.lblCommentaire)
        Me.grpSaisie.Controls.Add(Me.txtCommentaire)
        Me.grpSaisie.Controls.Add(Me.btnNouvelle)
        Me.grpSaisie.Controls.Add(Me.btnAjouter)
        Me.grpSaisie.Controls.Add(Me.btnModifier)
        Me.grpSaisie.Controls.Add(Me.btnSupprimer)
        Me.grpSaisie.Controls.Add(Me.lblAideNote)
        Me.grpSaisie.Name = "grpSaisie"
        Me.grpSaisie.TabIndex = 2
        '
        'rdoDevoir
        '
        Me.rdoDevoir.Location = New System.Drawing.Point(130, 30)
        Me.rdoDevoir.Text = "Devoir"
        Me.rdoDevoir.AutoSize = True
        Me.rdoDevoir.Checked = True
        Me.rdoDevoir.TabStop = True
        Me.rdoDevoir.UseVisualStyleBackColor = True
        Me.rdoDevoir.Name = "rdoDevoir"
        Me.rdoDevoir.TabIndex = 3
        '
        'rdoExamen
        '
        Me.rdoExamen.Location = New System.Drawing.Point(230, 30)
        Me.rdoExamen.Text = "Examen"
        Me.rdoExamen.AutoSize = True
        Me.rdoExamen.UseVisualStyleBackColor = True
        Me.rdoExamen.Name = "rdoExamen"
        Me.rdoExamen.TabIndex = 4
        '
        'lblTypeNote
        '
        Me.lblTypeNote.Location = New System.Drawing.Point(20, 32)
        Me.lblTypeNote.Text = "Type"
        Me.lblTypeNote.AutoSize = True
        Me.lblTypeNote.Name = "lblTypeNote"
        '
        'lblValeur
        '
        Me.lblValeur.Location = New System.Drawing.Point(20, 70)
        Me.lblValeur.Text = "Note / 20"
        Me.lblValeur.AutoSize = True
        Me.lblValeur.Name = "lblValeur"
        '
        'txtValeur
        '
        Me.txtValeur.Location = New System.Drawing.Point(130, 67)
        Me.txtValeur.Size = New System.Drawing.Size(90, 25)
        Me.txtValeur.Decimales = 2
        Me.txtValeur.Maximum = New Decimal(New Integer() {20, 0, 0, 0})
        Me.txtValeur.PlaceholderText = "0 à 20"
        Me.txtValeur.Name = "txtValeur"
        Me.txtValeur.TabIndex = 5
        '
        'lblDateNote
        '
        Me.lblDateNote.Location = New System.Drawing.Point(20, 106)
        Me.lblDateNote.Text = "Date"
        Me.lblDateNote.AutoSize = True
        Me.lblDateNote.Name = "lblDateNote"
        '
        'dtpDateNote
        '
        Me.dtpDateNote.Location = New System.Drawing.Point(130, 103)
        Me.dtpDateNote.Size = New System.Drawing.Size(180, 25)
        Me.dtpDateNote.Format = System.Windows.Forms.DateTimePickerFormat.Short
        Me.dtpDateNote.Name = "dtpDateNote"
        Me.dtpDateNote.TabIndex = 6
        '
        'lblCommentaire
        '
        Me.lblCommentaire.Location = New System.Drawing.Point(20, 142)
        Me.lblCommentaire.Text = "Commentaire"
        Me.lblCommentaire.AutoSize = True
        Me.lblCommentaire.Name = "lblCommentaire"
        '
        'txtCommentaire
        '
        Me.txtCommentaire.Location = New System.Drawing.Point(130, 139)
        Me.txtCommentaire.Size = New System.Drawing.Size(400, 25)
        Me.txtCommentaire.Name = "txtCommentaire"
        Me.txtCommentaire.TabIndex = 7
        '
        'btnNouvelle
        '
        Me.btnNouvelle.Location = New System.Drawing.Point(20, 186)
        Me.btnNouvelle.Size = New System.Drawing.Size(120, 36)
        Me.btnNouvelle.Text = "Nouvelle"
        Me.btnNouvelle.UseVisualStyleBackColor = False
        Me.btnNouvelle.Name = "btnNouvelle"
        Me.btnNouvelle.TabIndex = 8
        '
        'btnAjouter
        '
        Me.btnAjouter.Location = New System.Drawing.Point(150, 186)
        Me.btnAjouter.Size = New System.Drawing.Size(120, 36)
        Me.btnAjouter.Text = "Ajouter"
        Me.btnAjouter.UseVisualStyleBackColor = False
        Me.btnAjouter.Name = "btnAjouter"
        Me.btnAjouter.TabIndex = 9
        '
        'btnModifier
        '
        Me.btnModifier.Location = New System.Drawing.Point(280, 186)
        Me.btnModifier.Size = New System.Drawing.Size(120, 36)
        Me.btnModifier.Text = "Modifier"
        Me.btnModifier.UseVisualStyleBackColor = False
        Me.btnModifier.Name = "btnModifier"
        Me.btnModifier.TabIndex = 10
        '
        'btnSupprimer
        '
        Me.btnSupprimer.Location = New System.Drawing.Point(410, 186)
        Me.btnSupprimer.Size = New System.Drawing.Size(130, 36)
        Me.btnSupprimer.Text = "Supprimer"
        Me.btnSupprimer.UseVisualStyleBackColor = False
        Me.btnSupprimer.Name = "btnSupprimer"
        Me.btnSupprimer.TabIndex = 11
        '
        'lblAideNote
        '
        Me.lblAideNote.Location = New System.Drawing.Point(20, 232)
        Me.lblAideNote.Size = New System.Drawing.Size(520, 44)
        Me.lblAideNote.Text = "Une matière a au plus une note d'examen. Moyenne = (1 - poids) × devoirs + poids × examen ; sans examen, la moyenne est provisoire."
        Me.lblAideNote.AutoSize = False
        Me.lblAideNote.ForeColor = System.Drawing.Color.Gray
        Me.lblAideNote.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Italic)
        Me.lblAideNote.Name = "lblAideNote"
        '
        'lblRecap
        '
        Me.lblRecap.Location = New System.Drawing.Point(20, 386)
        Me.lblRecap.Text = "Tableau récapitulatif"
        Me.lblRecap.AutoSize = True
        Me.lblRecap.Font = New System.Drawing.Font("Segoe UI Semibold", 11!)
        Me.lblRecap.Name = "lblRecap"
        '
        'dgvRecap
        '
        Me.dgvRecap.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvRecap.Location = New System.Drawing.Point(20, 414)
        Me.dgvRecap.Size = New System.Drawing.Size(760, 272)
        Me.dgvRecap.AllowUserToAddRows = False
        Me.dgvRecap.AllowUserToDeleteRows = False
        Me.dgvRecap.AllowUserToResizeRows = False
        Me.dgvRecap.ReadOnly = True
        Me.dgvRecap.RowHeadersVisible = False
        Me.dgvRecap.MultiSelect = False
        Me.dgvRecap.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvRecap.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvRecap.Name = "dgvRecap"
        Me.dgvRecap.TabIndex = 12
        '
        'graMoyennes
        '
        Me.graMoyennes.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right Or System.Windows.Forms.AnchorStyles.Bottom), System.Windows.Forms.AnchorStyles)
        Me.graMoyennes.Location = New System.Drawing.Point(800, 386)
        Me.graMoyennes.Size = New System.Drawing.Size(360, 300)
        Me.graMoyennes.Titre = "Moyennes par matière"
        Me.graMoyennes.Maximum = 20.0R
        Me.graMoyennes.LigneReference = 10.0R
        Me.graMoyennes.FormatValeur = "F2"
        Me.graMoyennes.Name = "graMoyennes"
        '
        'lblMoyenneGenerale
        '
        Me.lblMoyenneGenerale.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.lblMoyenneGenerale.Location = New System.Drawing.Point(20, 696)
        Me.lblMoyenneGenerale.Text = "Moyenne générale : -"
        Me.lblMoyenneGenerale.AutoSize = True
        Me.lblMoyenneGenerale.Font = New System.Drawing.Font("Segoe UI", 14!, System.Drawing.FontStyle.Bold)
        Me.lblMoyenneGenerale.Name = "lblMoyenneGenerale"
        '
        'lblMention
        '
        Me.lblMention.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.lblMention.Location = New System.Drawing.Point(330, 701)
        Me.lblMention.Size = New System.Drawing.Size(360, 24)
        Me.lblMention.Text = ""
        Me.lblMention.AutoSize = False
        Me.lblMention.Font = New System.Drawing.Font("Segoe UI Semibold", 11!)
        Me.lblMention.Name = "lblMention"
        '
        'lblForteFaible
        '
        Me.lblForteFaible.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.lblForteFaible.Location = New System.Drawing.Point(20, 730)
        Me.lblForteFaible.Size = New System.Drawing.Size(680, 22)
        Me.lblForteFaible.Text = ""
        Me.lblForteFaible.AutoSize = False
        Me.lblForteFaible.ForeColor = System.Drawing.Color.Gray
        Me.lblForteFaible.Name = "lblForteFaible"
        '
        'btnSimulateur
        '
        Me.btnSimulateur.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnSimulateur.Location = New System.Drawing.Point(720, 700)
        Me.btnSimulateur.Size = New System.Drawing.Size(140, 38)
        Me.btnSimulateur.Text = "Simulateur..."
        Me.btnSimulateur.UseVisualStyleBackColor = False
        Me.btnSimulateur.Name = "btnSimulateur"
        Me.btnSimulateur.TabIndex = 13
        '
        'btnImprimerReleve
        '
        Me.btnImprimerReleve.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnImprimerReleve.Location = New System.Drawing.Point(870, 700)
        Me.btnImprimerReleve.Size = New System.Drawing.Size(160, 38)
        Me.btnImprimerReleve.Text = "Imprimer le relevé"
        Me.btnImprimerReleve.UseVisualStyleBackColor = False
        Me.btnImprimerReleve.Name = "btnImprimerReleve"
        Me.btnImprimerReleve.TabIndex = 14
        '
        'btnFermer
        '
        Me.btnFermer.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnFermer.Location = New System.Drawing.Point(1040, 700)
        Me.btnFermer.Size = New System.Drawing.Size(120, 38)
        Me.btnFermer.Text = "Fermer"
        Me.btnFermer.UseVisualStyleBackColor = False
        Me.btnFermer.Name = "btnFermer"
        Me.btnFermer.TabIndex = 15
        '
        'errSaisie
        '
        Me.errSaisie.ContainerControl = Me
        Me.errSaisie.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink
        '
        'FrmNotes
        '
        Me.CancelButton = Me.btnFermer
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 17.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1180, 760)
        Me.Controls.Add(Me.lblMatiere)
        Me.Controls.Add(Me.cboMatiere)
        Me.Controls.Add(Me.dgvNotes)
        Me.Controls.Add(Me.grpSaisie)
        Me.Controls.Add(Me.lblRecap)
        Me.Controls.Add(Me.dgvRecap)
        Me.Controls.Add(Me.graMoyennes)
        Me.Controls.Add(Me.lblMoyenneGenerale)
        Me.Controls.Add(Me.lblMention)
        Me.Controls.Add(Me.lblForteFaible)
        Me.Controls.Add(Me.btnSimulateur)
        Me.Controls.Add(Me.btnImprimerReleve)
        Me.Controls.Add(Me.btnFermer)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.75!)
        Me.MinimumSize = New System.Drawing.Size(1100, 720)
        Me.Name = "FrmNotes"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.SymboleFenetre = MonCampusISGE.SymboleAkan.MateMasie
        Me.TitreFenetre = "Notes et moyennes"
        Me.Text = "Notes et moyennes - MonCampus ISGE"
        CType(Me.errSaisie, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvRecap, System.ComponentModel.ISupportInitialize).EndInit()
        Me.grpSaisie.ResumeLayout(False)
        Me.grpSaisie.PerformLayout()
        CType(Me.dgvNotes, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblMatiere As System.Windows.Forms.Label
    Friend WithEvents cboMatiere As System.Windows.Forms.ComboBox
    Friend WithEvents dgvNotes As System.Windows.Forms.DataGridView
    Friend WithEvents grpSaisie As System.Windows.Forms.GroupBox
    Friend WithEvents rdoDevoir As System.Windows.Forms.RadioButton
    Friend WithEvents rdoExamen As System.Windows.Forms.RadioButton
    Friend WithEvents lblTypeNote As System.Windows.Forms.Label
    Friend WithEvents lblValeur As System.Windows.Forms.Label
    Friend WithEvents txtValeur As MonCampusISGE.ZoneNumerique
    Friend WithEvents lblDateNote As System.Windows.Forms.Label
    Friend WithEvents dtpDateNote As System.Windows.Forms.DateTimePicker
    Friend WithEvents lblCommentaire As System.Windows.Forms.Label
    Friend WithEvents txtCommentaire As System.Windows.Forms.TextBox
    Friend WithEvents btnNouvelle As System.Windows.Forms.Button
    Friend WithEvents btnAjouter As System.Windows.Forms.Button
    Friend WithEvents btnModifier As System.Windows.Forms.Button
    Friend WithEvents btnSupprimer As System.Windows.Forms.Button
    Friend WithEvents lblAideNote As System.Windows.Forms.Label
    Friend WithEvents lblRecap As System.Windows.Forms.Label
    Friend WithEvents dgvRecap As System.Windows.Forms.DataGridView
    Friend WithEvents graMoyennes As MonCampusISGE.GraphiqueBarres
    Friend WithEvents lblMoyenneGenerale As System.Windows.Forms.Label
    Friend WithEvents lblMention As System.Windows.Forms.Label
    Friend WithEvents lblForteFaible As System.Windows.Forms.Label
    Friend WithEvents btnSimulateur As System.Windows.Forms.Button
    Friend WithEvents btnImprimerReleve As System.Windows.Forms.Button
    Friend WithEvents btnFermer As System.Windows.Forms.Button
    Friend WithEvents errSaisie As System.Windows.Forms.ErrorProvider

End Class
