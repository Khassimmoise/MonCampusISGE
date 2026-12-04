<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmBaseCampus
    Inherits System.Windows.Forms.Form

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
        Me.pnlBandeau = New MonCampusISGE.BandeauKente()
        Me.symEntete = New MonCampusISGE.SymboleAdinkra()
        Me.lblNomApp = New System.Windows.Forms.Label()
        Me.lblTitreFenetre = New System.Windows.Forms.Label()
        Me.lblSymbole = New System.Windows.Forms.Label()
        Me.pnlBandeau.SuspendLayout()
        Me.SuspendLayout()
        '
        'pnlBandeau
        '
        Me.pnlBandeau.Size = New System.Drawing.Size(800, 72)
        Me.pnlBandeau.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlBandeau.Controls.Add(Me.symEntete)
        Me.pnlBandeau.Controls.Add(Me.lblNomApp)
        Me.pnlBandeau.Controls.Add(Me.lblTitreFenetre)
        Me.pnlBandeau.Controls.Add(Me.lblSymbole)
        Me.pnlBandeau.Name = "pnlBandeau"
        '
        'symEntete
        '
        Me.symEntete.Location = New System.Drawing.Point(14, 12)
        Me.symEntete.Size = New System.Drawing.Size(46, 46)
        Me.symEntete.Name = "symEntete"
        '
        'lblNomApp
        '
        Me.lblNomApp.Location = New System.Drawing.Point(70, 10)
        Me.lblNomApp.Text = "MONCAMPUS ISGE"
        Me.lblNomApp.AutoSize = True
        Me.lblNomApp.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.lblNomApp.ForeColor = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(160, Byte), Integer), CType(CType(23, Byte), Integer))
        Me.lblNomApp.Tag = "garder"
        Me.lblNomApp.Name = "lblNomApp"
        '
        'lblTitreFenetre
        '
        Me.lblTitreFenetre.Location = New System.Drawing.Point(68, 26)
        Me.lblTitreFenetre.Text = "Titre de la fenêtre"
        Me.lblTitreFenetre.AutoSize = True
        Me.lblTitreFenetre.Font = New System.Drawing.Font("Segoe UI Semibold", 15.75!)
        Me.lblTitreFenetre.ForeColor = System.Drawing.Color.White
        Me.lblTitreFenetre.Tag = "garder"
        Me.lblTitreFenetre.Name = "lblTitreFenetre"
        '
        'lblSymbole
        '
        Me.lblSymbole.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblSymbole.Location = New System.Drawing.Point(440, 10)
        Me.lblSymbole.Size = New System.Drawing.Size(346, 48)
        Me.lblSymbole.Text = "Symbole"
        Me.lblSymbole.AutoSize = False
        Me.lblSymbole.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Italic)
        Me.lblSymbole.ForeColor = System.Drawing.Color.Gainsboro
        Me.lblSymbole.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lblSymbole.Tag = "garder"
        Me.lblSymbole.Name = "lblSymbole"
        '
        'FrmBaseCampus
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 17.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 500)
        Me.Controls.Add(Me.pnlBandeau)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.75!)
        Me.Name = "FrmBaseCampus"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Fenêtre de base - MonCampus ISGE"
        Me.pnlBandeau.ResumeLayout(False)
        Me.pnlBandeau.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents pnlBandeau As MonCampusISGE.BandeauKente
    Friend WithEvents symEntete As MonCampusISGE.SymboleAdinkra
    Friend WithEvents lblNomApp As System.Windows.Forms.Label
    Friend WithEvents lblTitreFenetre As System.Windows.Forms.Label
    Friend WithEvents lblSymbole As System.Windows.Forms.Label

End Class
