<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmSymboles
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
        Me.lblIntro = New System.Windows.Forms.Label()
        Me.flpSymboles = New System.Windows.Forms.FlowLayoutPanel()
        Me.btnFermer = New System.Windows.Forms.Button()
        Me.flpSymboles.SuspendLayout()
        Me.SuspendLayout()
        '
        'lblIntro
        '
        Me.lblIntro.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblIntro.Location = New System.Drawing.Point(20, 84)
        Me.lblIntro.Size = New System.Drawing.Size(860, 40)
        Me.lblIntro.Text = "Les symboles Adinkra viennent du peuple akan (Ghana, Côte d'Ivoire). Chacun porte une idée ; MonCampus en associe un à chaque module."
        Me.lblIntro.AutoSize = False
        Me.lblIntro.Name = "lblIntro"
        '
        'flpSymboles
        '
        Me.flpSymboles.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.flpSymboles.Location = New System.Drawing.Point(20, 128)
        Me.flpSymboles.Size = New System.Drawing.Size(860, 452)
        Me.flpSymboles.AutoScroll = True
        Me.flpSymboles.Name = "flpSymboles"
        Me.flpSymboles.TabIndex = 0
        '
        'btnFermer
        '
        Me.btnFermer.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnFermer.Location = New System.Drawing.Point(780, 590)
        Me.btnFermer.Size = New System.Drawing.Size(100, 38)
        Me.btnFermer.Text = "Fermer"
        Me.btnFermer.UseVisualStyleBackColor = False
        Me.btnFermer.Name = "btnFermer"
        Me.btnFermer.TabIndex = 1
        '
        'FrmSymboles
        '
        Me.CancelButton = Me.btnFermer
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 17.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(900, 640)
        Me.Controls.Add(Me.lblIntro)
        Me.Controls.Add(Me.flpSymboles)
        Me.Controls.Add(Me.btnFermer)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.75!)
        Me.MinimumSize = New System.Drawing.Size(700, 500)
        Me.Name = "FrmSymboles"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.SymboleFenetre = MonCampusISGE.SymboleAkan.Adinkrahene
        Me.TitreFenetre = "Lexique des symboles Adinkra"
        Me.Text = "Lexique des symboles Adinkra - MonCampus ISGE"
        Me.flpSymboles.ResumeLayout(False)
        Me.flpSymboles.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblIntro As System.Windows.Forms.Label
    Friend WithEvents flpSymboles As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents btnFermer As System.Windows.Forms.Button

End Class
