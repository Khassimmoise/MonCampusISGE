<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmTaches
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
        Me.lblFiltre = New System.Windows.Forms.Label()
        Me.cboFiltre = New System.Windows.Forms.ComboBox()
        Me.lblRecherche = New System.Windows.Forms.Label()
        Me.txtRecherche = New System.Windows.Forms.TextBox()
        Me.lblStatistiques = New System.Windows.Forms.Label()
        Me.dgvTaches = New System.Windows.Forms.DataGridView()
        Me.lblLegende = New System.Windows.Forms.Label()
        Me.btnAjouter = New System.Windows.Forms.Button()
        Me.btnModifier = New System.Windows.Forms.Button()
        Me.btnTerminer = New System.Windows.Forms.Button()
        Me.btnSupprimer = New System.Windows.Forms.Button()
        Me.btnFermer = New System.Windows.Forms.Button()
        CType(Me.dgvTaches, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblFiltre
        '
        Me.lblFiltre.Location = New System.Drawing.Point(20, 92)
        Me.lblFiltre.Text = "Afficher :"
        Me.lblFiltre.AutoSize = True
        Me.lblFiltre.Name = "lblFiltre"
        '
        'cboFiltre
        '
        Me.cboFiltre.Location = New System.Drawing.Point(90, 88)
        Me.cboFiltre.Size = New System.Drawing.Size(180, 25)
        Me.cboFiltre.FormattingEnabled = True
        Me.cboFiltre.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboFiltre.Name = "cboFiltre"
        Me.cboFiltre.TabIndex = 0
        '
        'lblRecherche
        '
        Me.lblRecherche.Location = New System.Drawing.Point(290, 92)
        Me.lblRecherche.Text = "Rechercher :"
        Me.lblRecherche.AutoSize = True
        Me.lblRecherche.Name = "lblRecherche"
        '
        'txtRecherche
        '
        Me.txtRecherche.Location = New System.Drawing.Point(380, 88)
        Me.txtRecherche.Size = New System.Drawing.Size(300, 25)
        Me.txtRecherche.PlaceholderText = "Rechercher un titre…"
        Me.txtRecherche.Name = "txtRecherche"
        Me.txtRecherche.TabIndex = 1
        '
        'lblStatistiques
        '
        Me.lblStatistiques.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblStatistiques.Location = New System.Drawing.Point(700, 90)
        Me.lblStatistiques.Size = New System.Drawing.Size(460, 24)
        Me.lblStatistiques.Text = ""
        Me.lblStatistiques.AutoSize = False
        Me.lblStatistiques.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lblStatistiques.ForeColor = System.Drawing.Color.Gray
        Me.lblStatistiques.Name = "lblStatistiques"
        '
        'dgvTaches
        '
        Me.dgvTaches.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvTaches.Location = New System.Drawing.Point(20, 124)
        Me.dgvTaches.Size = New System.Drawing.Size(1140, 520)
        Me.dgvTaches.AllowUserToAddRows = False
        Me.dgvTaches.AllowUserToDeleteRows = False
        Me.dgvTaches.AllowUserToResizeRows = False
        Me.dgvTaches.ReadOnly = False
        Me.dgvTaches.RowHeadersVisible = False
        Me.dgvTaches.MultiSelect = False
        Me.dgvTaches.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvTaches.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvTaches.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically
        Me.dgvTaches.Name = "dgvTaches"
        Me.dgvTaches.TabIndex = 2
        '
        'lblLegende
        '
        Me.lblLegende.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.lblLegende.Location = New System.Drawing.Point(20, 664)
        Me.lblLegende.Size = New System.Drawing.Size(450, 36)
        Me.lblLegende.Text = "Rouge : en retard   •   Orange : pour aujourd'hui   •   Gris : terminée"
        Me.lblLegende.AutoSize = False
        Me.lblLegende.ForeColor = System.Drawing.Color.Gray
        Me.lblLegende.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Italic)
        Me.lblLegende.Name = "lblLegende"
        '
        'btnAjouter
        '
        Me.btnAjouter.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnAjouter.Location = New System.Drawing.Point(490, 660)
        Me.btnAjouter.Size = New System.Drawing.Size(120, 38)
        Me.btnAjouter.Text = "Ajouter"
        Me.btnAjouter.UseVisualStyleBackColor = False
        Me.btnAjouter.Name = "btnAjouter"
        Me.btnAjouter.TabIndex = 3
        '
        'btnModifier
        '
        Me.btnModifier.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnModifier.Location = New System.Drawing.Point(620, 660)
        Me.btnModifier.Size = New System.Drawing.Size(120, 38)
        Me.btnModifier.Text = "Modifier"
        Me.btnModifier.UseVisualStyleBackColor = False
        Me.btnModifier.Name = "btnModifier"
        Me.btnModifier.TabIndex = 4
        '
        'btnTerminer
        '
        Me.btnTerminer.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnTerminer.Location = New System.Drawing.Point(750, 660)
        Me.btnTerminer.Size = New System.Drawing.Size(150, 38)
        Me.btnTerminer.Text = "Terminée / À faire"
        Me.btnTerminer.UseVisualStyleBackColor = False
        Me.btnTerminer.Name = "btnTerminer"
        Me.btnTerminer.TabIndex = 5
        '
        'btnSupprimer
        '
        Me.btnSupprimer.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnSupprimer.Location = New System.Drawing.Point(910, 660)
        Me.btnSupprimer.Size = New System.Drawing.Size(120, 38)
        Me.btnSupprimer.Text = "Supprimer"
        Me.btnSupprimer.UseVisualStyleBackColor = False
        Me.btnSupprimer.Name = "btnSupprimer"
        Me.btnSupprimer.TabIndex = 6
        '
        'btnFermer
        '
        Me.btnFermer.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnFermer.Location = New System.Drawing.Point(1040, 660)
        Me.btnFermer.Size = New System.Drawing.Size(120, 38)
        Me.btnFermer.Text = "Fermer"
        Me.btnFermer.UseVisualStyleBackColor = False
        Me.btnFermer.Name = "btnFermer"
        Me.btnFermer.TabIndex = 7
        '
        'FrmTaches
        '
        Me.CancelButton = Me.btnFermer
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 17.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1180, 720)
        Me.Controls.Add(Me.lblFiltre)
        Me.Controls.Add(Me.cboFiltre)
        Me.Controls.Add(Me.lblRecherche)
        Me.Controls.Add(Me.txtRecherche)
        Me.Controls.Add(Me.lblStatistiques)
        Me.Controls.Add(Me.dgvTaches)
        Me.Controls.Add(Me.lblLegende)
        Me.Controls.Add(Me.btnAjouter)
        Me.Controls.Add(Me.btnModifier)
        Me.Controls.Add(Me.btnTerminer)
        Me.Controls.Add(Me.btnSupprimer)
        Me.Controls.Add(Me.btnFermer)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.75!)
        Me.MinimumSize = New System.Drawing.Size(1000, 600)
        Me.Name = "FrmTaches"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.SymboleFenetre = MonCampusISGE.SymboleAkan.DameDame
        Me.TitreFenetre = "Devoirs et examens"
        Me.Text = "Devoirs et examens - MonCampus ISGE"
        CType(Me.dgvTaches, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblFiltre As System.Windows.Forms.Label
    Friend WithEvents cboFiltre As System.Windows.Forms.ComboBox
    Friend WithEvents lblRecherche As System.Windows.Forms.Label
    Friend WithEvents txtRecherche As System.Windows.Forms.TextBox
    Friend WithEvents lblStatistiques As System.Windows.Forms.Label
    Friend WithEvents dgvTaches As System.Windows.Forms.DataGridView
    Friend WithEvents lblLegende As System.Windows.Forms.Label
    Friend WithEvents btnAjouter As System.Windows.Forms.Button
    Friend WithEvents btnModifier As System.Windows.Forms.Button
    Friend WithEvents btnTerminer As System.Windows.Forms.Button
    Friend WithEvents btnSupprimer As System.Windows.Forms.Button
    Friend WithEvents btnFermer As System.Windows.Forms.Button

End Class
