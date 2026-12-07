<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmAccueil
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
        Me.mnuPrincipal = New System.Windows.Forms.MenuStrip()
        Me.mnuFichier = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuProfil = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuSep1 = New System.Windows.Forms.ToolStripSeparator()
        Me.mnuSauvegarder = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuRestaurer = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuSep2 = New System.Windows.Forms.ToolStripSeparator()
        Me.mnuThemeSombre = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuSep3 = New System.Windows.Forms.ToolStripSeparator()
        Me.mnuDeconnexion = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuQuitter = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuEtudes = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuMatieres = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuNotes = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuSimulateur = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuReleve = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuOrganisation = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuEmploiDuTemps = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuTaches = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuBudget = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuBudgetMois = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuNouvelleOperation = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuPromotion = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuContacts = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuIA = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuAssistant = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuConseilsIA = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuPlanRevision = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuAide = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuSymboles = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuJournal = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuSep4 = New System.Windows.Forms.ToolStripSeparator()
        Me.mnuAPropos = New System.Windows.Forms.ToolStripMenuItem()
        Me.tlsAcces = New System.Windows.Forms.ToolStrip()
        Me.tsbNotes = New System.Windows.Forms.ToolStripButton()
        Me.tsbEmploiDuTemps = New System.Windows.Forms.ToolStripButton()
        Me.tsbTaches = New System.Windows.Forms.ToolStripButton()
        Me.tsbBudget = New System.Windows.Forms.ToolStripButton()
        Me.tsbContacts = New System.Windows.Forms.ToolStripButton()
        Me.tsbAssistant = New System.Windows.Forms.ToolStripButton()
        Me.tsbSep1 = New System.Windows.Forms.ToolStripSeparator()
        Me.tsbActualiser = New System.Windows.Forms.ToolStripButton()
        Me.stsEtat = New System.Windows.Forms.StatusStrip()
        Me.lblUtilisateur = New System.Windows.Forms.ToolStripStatusLabel()
        Me.lblNotification = New System.Windows.Forms.ToolStripStatusLabel()
        Me.lblDate = New System.Windows.Forms.ToolStripStatusLabel()
        Me.pnlContenu = New System.Windows.Forms.Panel()
        Me.lblSalutation = New System.Windows.Forms.Label()
        Me.lblSymboleDuJour = New System.Windows.Forms.Label()
        Me.cnsConseil = New MonCampusISGE.CarteConseil()
        Me.crtMoyenne = New MonCampusISGE.CarteIndicateur()
        Me.crtProchainCours = New MonCampusISGE.CarteIndicateur()
        Me.crtARendre = New MonCampusISGE.CarteIndicateur()
        Me.crtBudget = New MonCampusISGE.CarteIndicateur()
        Me.prgBudget = New System.Windows.Forms.ProgressBar()
        Me.graDepenses = New MonCampusISGE.GraphiqueAnneau()
        Me.graMoyennes = New MonCampusISGE.GraphiqueBarres()
        Me.tmrRappel = New System.Windows.Forms.Timer(Me.components)
        Me.tmrHorloge = New System.Windows.Forms.Timer(Me.components)
        Me.icoNotification = New System.Windows.Forms.NotifyIcon(Me.components)
        Me.dlgSauvegarder = New System.Windows.Forms.SaveFileDialog()
        Me.dlgRestaurer = New System.Windows.Forms.OpenFileDialog()
        Me.mnuPrincipal.SuspendLayout()
        Me.tlsAcces.SuspendLayout()
        Me.stsEtat.SuspendLayout()
        Me.pnlContenu.SuspendLayout()
        Me.crtMoyenne.SuspendLayout()
        Me.crtProchainCours.SuspendLayout()
        Me.crtARendre.SuspendLayout()
        Me.crtBudget.SuspendLayout()
        Me.SuspendLayout()
        '
        'mnuPrincipal
        '
        Me.mnuPrincipal.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuFichier, Me.mnuEtudes, Me.mnuOrganisation, Me.mnuBudget, Me.mnuPromotion, Me.mnuIA, Me.mnuAide})
        Me.mnuPrincipal.Location = New System.Drawing.Point(0, 0)
        Me.mnuPrincipal.Size = New System.Drawing.Size(1200, 28)
        Me.mnuPrincipal.Dock = System.Windows.Forms.DockStyle.Top
        Me.mnuPrincipal.Name = "mnuPrincipal"
        '
        'mnuFichier
        '
        Me.mnuFichier.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuProfil, Me.mnuSep1, Me.mnuSauvegarder, Me.mnuRestaurer, Me.mnuSep2, Me.mnuThemeSombre, Me.mnuSep3, Me.mnuDeconnexion, Me.mnuQuitter})
        Me.mnuFichier.Text = "&Fichier"
        Me.mnuFichier.Name = "mnuFichier"
        '
        'mnuProfil
        '
        Me.mnuProfil.Text = "Mon &profil..."
        Me.mnuProfil.Name = "mnuProfil"
        '
        'mnuSep1
        '
        Me.mnuSep1.Name = "mnuSep1"
        '
        'mnuSauvegarder
        '
        Me.mnuSauvegarder.Text = "&Sauvegarder mes données..."
        Me.mnuSauvegarder.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.S), System.Windows.Forms.Keys)
        Me.mnuSauvegarder.Name = "mnuSauvegarder"
        '
        'mnuRestaurer
        '
        Me.mnuRestaurer.Text = "&Restaurer une sauvegarde..."
        Me.mnuRestaurer.Name = "mnuRestaurer"
        '
        'mnuSep2
        '
        Me.mnuSep2.Name = "mnuSep2"
        '
        'mnuThemeSombre
        '
        Me.mnuThemeSombre.Text = "Thème s&ombre"
        Me.mnuThemeSombre.CheckOnClick = True
        Me.mnuThemeSombre.Name = "mnuThemeSombre"
        '
        'mnuSep3
        '
        Me.mnuSep3.Name = "mnuSep3"
        '
        'mnuDeconnexion
        '
        Me.mnuDeconnexion.Text = "Se &déconnecter"
        Me.mnuDeconnexion.Name = "mnuDeconnexion"
        '
        'mnuQuitter
        '
        Me.mnuQuitter.Text = "&Quitter"
        Me.mnuQuitter.Name = "mnuQuitter"
        '
        'mnuEtudes
        '
        Me.mnuEtudes.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuMatieres, Me.mnuNotes, Me.mnuSimulateur, Me.mnuReleve})
        Me.mnuEtudes.Text = "É&tudes"
        Me.mnuEtudes.Name = "mnuEtudes"
        '
        'mnuMatieres
        '
        Me.mnuMatieres.Text = "&Matières..."
        Me.mnuMatieres.Name = "mnuMatieres"
        '
        'mnuNotes
        '
        Me.mnuNotes.Text = "&Notes et moyennes..."
        Me.mnuNotes.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.N), System.Windows.Forms.Keys)
        Me.mnuNotes.Name = "mnuNotes"
        '
        'mnuSimulateur
        '
        Me.mnuSimulateur.Text = "&Simulateur d'objectif..."
        Me.mnuSimulateur.Name = "mnuSimulateur"
        '
        'mnuReleve
        '
        Me.mnuReleve.Text = "&Imprimer le relevé de notes..."
        Me.mnuReleve.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.P), System.Windows.Forms.Keys)
        Me.mnuReleve.Name = "mnuReleve"
        '
        'mnuOrganisation
        '
        Me.mnuOrganisation.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuEmploiDuTemps, Me.mnuTaches})
        Me.mnuOrganisation.Text = "&Organisation"
        Me.mnuOrganisation.Name = "mnuOrganisation"
        '
        'mnuEmploiDuTemps
        '
        Me.mnuEmploiDuTemps.Text = "&Emploi du temps..."
        Me.mnuEmploiDuTemps.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.E), System.Windows.Forms.Keys)
        Me.mnuEmploiDuTemps.Name = "mnuEmploiDuTemps"
        '
        'mnuTaches
        '
        Me.mnuTaches.Text = "&Devoirs et examens..."
        Me.mnuTaches.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.D), System.Windows.Forms.Keys)
        Me.mnuTaches.Name = "mnuTaches"
        '
        'mnuBudget
        '
        Me.mnuBudget.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuBudgetMois, Me.mnuNouvelleOperation})
        Me.mnuBudget.Text = "&Budget"
        Me.mnuBudget.Name = "mnuBudget"
        '
        'mnuBudgetMois
        '
        Me.mnuBudgetMois.Text = "&Budget du mois..."
        Me.mnuBudgetMois.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.B), System.Windows.Forms.Keys)
        Me.mnuBudgetMois.Name = "mnuBudgetMois"
        '
        'mnuNouvelleOperation
        '
        Me.mnuNouvelleOperation.Text = "&Nouvelle opération..."
        Me.mnuNouvelleOperation.Name = "mnuNouvelleOperation"
        '
        'mnuPromotion
        '
        Me.mnuPromotion.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuContacts})
        Me.mnuPromotion.Text = "&Promotion"
        Me.mnuPromotion.Name = "mnuPromotion"
        '
        'mnuContacts
        '
        Me.mnuContacts.Text = "&Annuaire de la promotion..."
        Me.mnuContacts.Name = "mnuContacts"
        '
        'mnuIA
        '
        Me.mnuIA.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuAssistant, Me.mnuConseilsIA, Me.mnuPlanRevision})
        Me.mnuIA.Text = "Assistant &IA"
        Me.mnuIA.Name = "mnuIA"
        '
        'mnuAssistant
        '
        Me.mnuAssistant.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.I), System.Windows.Forms.Keys)
        Me.mnuAssistant.Text = "Discuter avec l'&assistant..."
        Me.mnuAssistant.Name = "mnuAssistant"
        '
        'mnuConseilsIA
        '
        Me.mnuConseilsIA.Text = "Mes &conseils du jour"
        Me.mnuConseilsIA.Name = "mnuConseilsIA"
        '
        'mnuPlanRevision
        '
        Me.mnuPlanRevision.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.R), System.Windows.Forms.Keys)
        Me.mnuPlanRevision.Text = "Mon &plan de révision"
        Me.mnuPlanRevision.Name = "mnuPlanRevision"
        '
        'mnuAide
        '
        Me.mnuAide.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuSymboles, Me.mnuJournal, Me.mnuSep4, Me.mnuAPropos})
        Me.mnuAide.Text = "&Aide"
        Me.mnuAide.Name = "mnuAide"
        '
        'mnuSymboles
        '
        Me.mnuSymboles.Text = "&Lexique des symboles Adinkra..."
        Me.mnuSymboles.Name = "mnuSymboles"
        '
        'mnuJournal
        '
        Me.mnuJournal.Text = "Ouvrir le &journal des erreurs"
        Me.mnuJournal.Name = "mnuJournal"
        '
        'mnuSep4
        '
        Me.mnuSep4.Name = "mnuSep4"
        '
        'mnuAPropos
        '
        Me.mnuAPropos.Text = "À &propos..."
        Me.mnuAPropos.Name = "mnuAPropos"
        '
        'tlsAcces
        '
        Me.tlsAcces.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.tsbNotes, Me.tsbEmploiDuTemps, Me.tsbTaches, Me.tsbBudget, Me.tsbContacts, Me.tsbAssistant, Me.tsbSep1, Me.tsbActualiser})
        Me.tlsAcces.Location = New System.Drawing.Point(0, 28)
        Me.tlsAcces.Size = New System.Drawing.Size(1200, 39)
        Me.tlsAcces.Dock = System.Windows.Forms.DockStyle.Top
        Me.tlsAcces.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden
        Me.tlsAcces.ImageScalingSize = New System.Drawing.Size(24, 24)
        Me.tlsAcces.Padding = New System.Windows.Forms.Padding(8, 4, 8, 4)
        Me.tlsAcces.Name = "tlsAcces"
        '
        'tsbNotes
        '
        Me.tsbNotes.Text = "Notes"
        Me.tsbNotes.ToolTipText = "Notes et moyennes (Ctrl+N)"
        Me.tsbNotes.Name = "tsbNotes"
        '
        'tsbEmploiDuTemps
        '
        Me.tsbEmploiDuTemps.Text = "Emploi du temps"
        Me.tsbEmploiDuTemps.ToolTipText = "Emploi du temps (Ctrl+E)"
        Me.tsbEmploiDuTemps.Name = "tsbEmploiDuTemps"
        '
        'tsbTaches
        '
        Me.tsbTaches.Text = "Devoirs"
        Me.tsbTaches.ToolTipText = "Devoirs et examens (Ctrl+D)"
        Me.tsbTaches.Name = "tsbTaches"
        '
        'tsbBudget
        '
        Me.tsbBudget.Text = "Budget"
        Me.tsbBudget.ToolTipText = "Budget du mois (Ctrl+B)"
        Me.tsbBudget.Name = "tsbBudget"
        '
        'tsbContacts
        '
        Me.tsbContacts.Text = "Annuaire"
        Me.tsbContacts.ToolTipText = "Annuaire de la promotion"
        Me.tsbContacts.Name = "tsbContacts"
        '
        'tsbAssistant
        '
        Me.tsbAssistant.Text = "Assistant IA"
        Me.tsbAssistant.ToolTipText = "Poser une question à l'assistant (Ctrl+I)"
        Me.tsbAssistant.Name = "tsbAssistant"
        '
        'tsbSep1
        '
        Me.tsbSep1.Name = "tsbSep1"
        '
        'tsbActualiser
        '
        Me.tsbActualiser.Text = "Actualiser"
        Me.tsbActualiser.ToolTipText = "Mettre à jour le tableau de bord (F5)"
        Me.tsbActualiser.Name = "tsbActualiser"
        '
        'stsEtat
        '
        Me.stsEtat.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.lblUtilisateur, Me.lblNotification, Me.lblDate})
        Me.stsEtat.Location = New System.Drawing.Point(0, 756)
        Me.stsEtat.Size = New System.Drawing.Size(1200, 24)
        Me.stsEtat.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.stsEtat.Name = "stsEtat"
        '
        'lblUtilisateur
        '
        Me.lblUtilisateur.Text = "Utilisateur"
        Me.lblUtilisateur.Name = "lblUtilisateur"
        '
        'lblNotification
        '
        Me.lblNotification.Text = ""
        Me.lblNotification.Spring = True
        Me.lblNotification.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lblNotification.Name = "lblNotification"
        '
        'lblDate
        '
        Me.lblDate.Text = "Date"
        Me.lblDate.Name = "lblDate"
        '
        'pnlContenu
        '
        Me.pnlContenu.Location = New System.Drawing.Point(0, 139)
        Me.pnlContenu.Size = New System.Drawing.Size(1200, 617)
        Me.pnlContenu.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlContenu.AutoScroll = True
        Me.pnlContenu.Controls.Add(Me.lblSalutation)
        Me.pnlContenu.Controls.Add(Me.lblSymboleDuJour)
        Me.pnlContenu.Controls.Add(Me.cnsConseil)
        Me.pnlContenu.Controls.Add(Me.crtMoyenne)
        Me.pnlContenu.Controls.Add(Me.crtProchainCours)
        Me.pnlContenu.Controls.Add(Me.crtARendre)
        Me.pnlContenu.Controls.Add(Me.crtBudget)
        Me.pnlContenu.Controls.Add(Me.graDepenses)
        Me.pnlContenu.Controls.Add(Me.graMoyennes)
        Me.pnlContenu.Name = "pnlContenu"
        Me.pnlContenu.TabIndex = 0
        '
        'lblSalutation
        '
        Me.lblSalutation.Location = New System.Drawing.Point(20, 12)
        Me.lblSalutation.Size = New System.Drawing.Size(900, 34)
        Me.lblSalutation.Text = "Bonjour"
        Me.lblSalutation.AutoSize = False
        Me.lblSalutation.Font = New System.Drawing.Font("Segoe UI Semibold", 16!)
        Me.lblSalutation.Name = "lblSalutation"
        '
        'lblSymboleDuJour
        '
        Me.lblSymboleDuJour.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblSymboleDuJour.Location = New System.Drawing.Point(22, 46)
        Me.lblSymboleDuJour.Size = New System.Drawing.Size(1150, 22)
        Me.lblSymboleDuJour.Text = "Symbole du jour"
        Me.lblSymboleDuJour.AutoSize = False
        Me.lblSymboleDuJour.ForeColor = System.Drawing.Color.Gray
        Me.lblSymboleDuJour.Font = New System.Drawing.Font("Segoe UI", 9!, System.Drawing.FontStyle.Italic)
        Me.lblSymboleDuJour.Name = "lblSymboleDuJour"
        '
        'cnsConseil
        '
        Me.cnsConseil.Location = New System.Drawing.Point(600, 8)
        Me.cnsConseil.Size = New System.Drawing.Size(555, 64)
        Me.cnsConseil.Name = "cnsConseil"
        Me.cnsConseil.TabIndex = 1
        '
        'crtMoyenne
        '
        Me.crtMoyenne.Location = New System.Drawing.Point(20, 80)
        Me.crtMoyenne.Size = New System.Drawing.Size(270, 150)
        Me.crtMoyenne.Titre = "Ma moyenne"
        Me.crtMoyenne.Symbole = MonCampusISGE.SymboleAkan.MateMasie
        Me.crtMoyenne.Name = "crtMoyenne"
        '
        'crtProchainCours
        '
        Me.crtProchainCours.Location = New System.Drawing.Point(305, 80)
        Me.crtProchainCours.Size = New System.Drawing.Size(270, 150)
        Me.crtProchainCours.Titre = "Prochain cours"
        Me.crtProchainCours.Symbole = MonCampusISGE.SymboleAkan.Nkyinkyim
        Me.crtProchainCours.Name = "crtProchainCours"
        '
        'crtARendre
        '
        Me.crtARendre.Location = New System.Drawing.Point(590, 80)
        Me.crtARendre.Size = New System.Drawing.Size(270, 150)
        Me.crtARendre.Titre = "À rendre"
        Me.crtARendre.Symbole = MonCampusISGE.SymboleAkan.DameDame
        Me.crtARendre.Name = "crtARendre"
        '
        'crtBudget
        '
        Me.crtBudget.Location = New System.Drawing.Point(875, 80)
        Me.crtBudget.Size = New System.Drawing.Size(270, 150)
        Me.crtBudget.Titre = "Budget du mois"
        Me.crtBudget.Symbole = MonCampusISGE.SymboleAkan.BeseSaka
        Me.crtBudget.Controls.Add(Me.prgBudget)
        Me.crtBudget.Name = "crtBudget"
        '
        'prgBudget
        '
        Me.prgBudget.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.prgBudget.Location = New System.Drawing.Point(18, 126)
        Me.prgBudget.Size = New System.Drawing.Size(234, 12)
        Me.prgBudget.Name = "prgBudget"
        Me.prgBudget.TabIndex = 1
        '
        'graDepenses
        '
        Me.graDepenses.Location = New System.Drawing.Point(20, 248)
        Me.graDepenses.Size = New System.Drawing.Size(560, 340)
        Me.graDepenses.Titre = "Dépenses du mois par catégorie (FCFA)"
        Me.graDepenses.Name = "graDepenses"
        '
        'graMoyennes
        '
        Me.graMoyennes.Location = New System.Drawing.Point(595, 248)
        Me.graMoyennes.Size = New System.Drawing.Size(560, 340)
        Me.graMoyennes.Titre = "Moyennes par matière"
        Me.graMoyennes.Maximum = 20.0R
        Me.graMoyennes.LigneReference = 10.0R
        Me.graMoyennes.FormatValeur = "F2"
        Me.graMoyennes.Name = "graMoyennes"
        '
        'tmrRappel
        '
        Me.tmrRappel.Interval = 1800000
        '
        'tmrHorloge
        '
        Me.tmrHorloge.Interval = 60000
        '
        'icoNotification
        '
        Me.icoNotification.Text = "MonCampus ISGE"
        '
        'dlgSauvegarder
        '
        Me.dlgSauvegarder.Filter = "Base MonCampus (*.db)|*.db"
        Me.dlgSauvegarder.Title = "Sauvegarder mes données"
        '
        'dlgRestaurer
        '
        Me.dlgRestaurer.Filter = "Base MonCampus (*.db)|*.db"
        Me.dlgRestaurer.Title = "Restaurer une sauvegarde"
        '
        'FrmAccueil
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 17.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1200, 780)
        Me.Controls.Add(Me.mnuPrincipal)
        Me.Controls.Add(Me.tlsAcces)
        Me.Controls.Add(Me.stsEtat)
        Me.Controls.Add(Me.pnlContenu)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.75!)
        Me.MinimumSize = New System.Drawing.Size(1000, 700)
        Me.Name = "FrmAccueil"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.SymboleFenetre = MonCampusISGE.SymboleAkan.Adinkrahene
        Me.TitreFenetre = "Tableau de bord"
        Me.Text = "Tableau de bord - MonCampus ISGE"
        Me.KeyPreview = True
        Me.MainMenuStrip = Me.mnuPrincipal
        Me.crtBudget.ResumeLayout(False)
        Me.crtBudget.PerformLayout()
        Me.crtARendre.ResumeLayout(False)
        Me.crtARendre.PerformLayout()
        Me.crtProchainCours.ResumeLayout(False)
        Me.crtProchainCours.PerformLayout()
        Me.crtMoyenne.ResumeLayout(False)
        Me.crtMoyenne.PerformLayout()
        Me.pnlContenu.ResumeLayout(False)
        Me.pnlContenu.PerformLayout()
        Me.stsEtat.ResumeLayout(False)
        Me.stsEtat.PerformLayout()
        Me.tlsAcces.ResumeLayout(False)
        Me.tlsAcces.PerformLayout()
        Me.mnuPrincipal.ResumeLayout(False)
        Me.mnuPrincipal.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents mnuPrincipal As System.Windows.Forms.MenuStrip
    Friend WithEvents mnuFichier As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuProfil As System.Windows.Forms.ToolStripMenuItem
    Friend mnuSep1 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents mnuSauvegarder As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuRestaurer As System.Windows.Forms.ToolStripMenuItem
    Friend mnuSep2 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents mnuThemeSombre As System.Windows.Forms.ToolStripMenuItem
    Friend mnuSep3 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents mnuDeconnexion As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuQuitter As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuEtudes As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuMatieres As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuNotes As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuSimulateur As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuReleve As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuOrganisation As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuEmploiDuTemps As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuTaches As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuBudget As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuBudgetMois As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuNouvelleOperation As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuPromotion As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuContacts As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuIA As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuAssistant As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuConseilsIA As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuPlanRevision As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuAide As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuSymboles As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuJournal As System.Windows.Forms.ToolStripMenuItem
    Friend mnuSep4 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents mnuAPropos As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents tlsAcces As System.Windows.Forms.ToolStrip
    Friend WithEvents tsbNotes As System.Windows.Forms.ToolStripButton
    Friend WithEvents tsbEmploiDuTemps As System.Windows.Forms.ToolStripButton
    Friend WithEvents tsbTaches As System.Windows.Forms.ToolStripButton
    Friend WithEvents tsbBudget As System.Windows.Forms.ToolStripButton
    Friend WithEvents tsbContacts As System.Windows.Forms.ToolStripButton
    Friend WithEvents tsbAssistant As System.Windows.Forms.ToolStripButton
    Friend tsbSep1 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents tsbActualiser As System.Windows.Forms.ToolStripButton
    Friend WithEvents stsEtat As System.Windows.Forms.StatusStrip
    Friend WithEvents lblUtilisateur As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents lblNotification As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents lblDate As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents pnlContenu As System.Windows.Forms.Panel
    Friend WithEvents lblSalutation As System.Windows.Forms.Label
    Friend WithEvents lblSymboleDuJour As System.Windows.Forms.Label
    Friend WithEvents cnsConseil As MonCampusISGE.CarteConseil
    Friend WithEvents crtMoyenne As MonCampusISGE.CarteIndicateur
    Friend WithEvents crtProchainCours As MonCampusISGE.CarteIndicateur
    Friend WithEvents crtARendre As MonCampusISGE.CarteIndicateur
    Friend WithEvents crtBudget As MonCampusISGE.CarteIndicateur
    Friend WithEvents prgBudget As System.Windows.Forms.ProgressBar
    Friend WithEvents graDepenses As MonCampusISGE.GraphiqueAnneau
    Friend WithEvents graMoyennes As MonCampusISGE.GraphiqueBarres
    Friend WithEvents tmrRappel As System.Windows.Forms.Timer
    Friend WithEvents tmrHorloge As System.Windows.Forms.Timer
    Friend WithEvents icoNotification As System.Windows.Forms.NotifyIcon
    Friend WithEvents dlgSauvegarder As System.Windows.Forms.SaveFileDialog
    Friend WithEvents dlgRestaurer As System.Windows.Forms.OpenFileDialog

End Class
