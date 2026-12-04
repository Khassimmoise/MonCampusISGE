<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmEmploiDuTemps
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
        Me.dgvEmploiDuTemps = New System.Windows.Forms.DataGridView()
        Me.lblLegende = New System.Windows.Forms.Label()
        Me.btnAjouterCours = New System.Windows.Forms.Button()
        Me.btnModifierCours = New System.Windows.Forms.Button()
        Me.btnSupprimerCours = New System.Windows.Forms.Button()
        Me.btnImprimer = New System.Windows.Forms.Button()
        Me.btnFermer = New System.Windows.Forms.Button()
        CType(Me.dgvEmploiDuTemps, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'dgvEmploiDuTemps
        '
        Me.dgvEmploiDuTemps.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvEmploiDuTemps.Location = New System.Drawing.Point(20, 86)
        Me.dgvEmploiDuTemps.Size = New System.Drawing.Size(1140, 600)
        Me.dgvEmploiDuTemps.AllowUserToAddRows = False
        Me.dgvEmploiDuTemps.AllowUserToDeleteRows = False
        Me.dgvEmploiDuTemps.AllowUserToResizeRows = False
        Me.dgvEmploiDuTemps.ReadOnly = True
        Me.dgvEmploiDuTemps.RowHeadersVisible = False
        Me.dgvEmploiDuTemps.MultiSelect = False
        Me.dgvEmploiDuTemps.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect
        Me.dgvEmploiDuTemps.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvEmploiDuTemps.Name = "dgvEmploiDuTemps"
        Me.dgvEmploiDuTemps.TabIndex = 0
        '
        'lblLegende
        '
        Me.lblLegende.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.lblLegende.Location = New System.Drawing.Point(20, 700)
        Me.lblLegende.Size = New System.Drawing.Size(460, 44)
        Me.lblLegende.Text = "Double-cliquez sur un cours pour le modifier. La colonne du jour est surlignée en or."
        Me.lblLegende.AutoSize = False
        Me.lblLegende.ForeColor = System.Drawing.Color.Gray
        Me.lblLegende.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Italic)
        Me.lblLegende.Name = "lblLegende"
        '
        'btnAjouterCours
        '
        Me.btnAjouterCours.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnAjouterCours.Location = New System.Drawing.Point(500, 700)
        Me.btnAjouterCours.Size = New System.Drawing.Size(120, 38)
        Me.btnAjouterCours.Text = "Ajouter"
        Me.btnAjouterCours.UseVisualStyleBackColor = False
        Me.btnAjouterCours.Name = "btnAjouterCours"
        Me.btnAjouterCours.TabIndex = 1
        '
        'btnModifierCours
        '
        Me.btnModifierCours.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnModifierCours.Location = New System.Drawing.Point(630, 700)
        Me.btnModifierCours.Size = New System.Drawing.Size(120, 38)
        Me.btnModifierCours.Text = "Modifier"
        Me.btnModifierCours.UseVisualStyleBackColor = False
        Me.btnModifierCours.Name = "btnModifierCours"
        Me.btnModifierCours.TabIndex = 2
        '
        'btnSupprimerCours
        '
        Me.btnSupprimerCours.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnSupprimerCours.Location = New System.Drawing.Point(760, 700)
        Me.btnSupprimerCours.Size = New System.Drawing.Size(120, 38)
        Me.btnSupprimerCours.Text = "Supprimer"
        Me.btnSupprimerCours.UseVisualStyleBackColor = False
        Me.btnSupprimerCours.Name = "btnSupprimerCours"
        Me.btnSupprimerCours.TabIndex = 3
        '
        'btnImprimer
        '
        Me.btnImprimer.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnImprimer.Location = New System.Drawing.Point(890, 700)
        Me.btnImprimer.Size = New System.Drawing.Size(140, 38)
        Me.btnImprimer.Text = "Imprimer..."
        Me.btnImprimer.UseVisualStyleBackColor = False
        Me.btnImprimer.Name = "btnImprimer"
        Me.btnImprimer.TabIndex = 4
        '
        'btnFermer
        '
        Me.btnFermer.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnFermer.Location = New System.Drawing.Point(1040, 700)
        Me.btnFermer.Size = New System.Drawing.Size(120, 38)
        Me.btnFermer.Text = "Fermer"
        Me.btnFermer.UseVisualStyleBackColor = False
        Me.btnFermer.Name = "btnFermer"
        Me.btnFermer.TabIndex = 5
        '
        'FrmEmploiDuTemps
        '
        Me.CancelButton = Me.btnFermer
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 17.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1180, 760)
        Me.Controls.Add(Me.dgvEmploiDuTemps)
        Me.Controls.Add(Me.lblLegende)
        Me.Controls.Add(Me.btnAjouterCours)
        Me.Controls.Add(Me.btnModifierCours)
        Me.Controls.Add(Me.btnSupprimerCours)
        Me.Controls.Add(Me.btnImprimer)
        Me.Controls.Add(Me.btnFermer)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.75!)
        Me.MinimumSize = New System.Drawing.Size(1000, 650)
        Me.Name = "FrmEmploiDuTemps"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.SymboleFenetre = MonCampusISGE.SymboleAkan.Nkyinkyim
        Me.TitreFenetre = "Emploi du temps"
        Me.Text = "Emploi du temps - MonCampus ISGE"
        CType(Me.dgvEmploiDuTemps, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents dgvEmploiDuTemps As System.Windows.Forms.DataGridView
    Friend WithEvents lblLegende As System.Windows.Forms.Label
    Friend WithEvents btnAjouterCours As System.Windows.Forms.Button
    Friend WithEvents btnModifierCours As System.Windows.Forms.Button
    Friend WithEvents btnSupprimerCours As System.Windows.Forms.Button
    Friend WithEvents btnImprimer As System.Windows.Forms.Button
    Friend WithEvents btnFermer As System.Windows.Forms.Button

End Class
