<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmRappel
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
        Me.lstRappels = New System.Windows.Forms.ListBox()
        Me.btnCompris = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'lblIntro
        '
        Me.lblIntro.Location = New System.Drawing.Point(24, 86)
        Me.lblIntro.Size = New System.Drawing.Size(510, 40)
        Me.lblIntro.Text = ""
        Me.lblIntro.AutoSize = False
        Me.lblIntro.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold)
        Me.lblIntro.Name = "lblIntro"
        '
        'lstRappels
        '
        Me.lstRappels.Location = New System.Drawing.Point(24, 130)
        Me.lstRappels.Size = New System.Drawing.Size(510, 214)
        Me.lstRappels.FormattingEnabled = True
        Me.lstRappels.ItemHeight = 17
        Me.lstRappels.Name = "lstRappels"
        Me.lstRappels.TabIndex = 0
        '
        'btnCompris
        '
        Me.btnCompris.Location = New System.Drawing.Point(414, 356)
        Me.btnCompris.Size = New System.Drawing.Size(120, 38)
        Me.btnCompris.Text = "Compris"
        Me.btnCompris.UseVisualStyleBackColor = False
        Me.btnCompris.Name = "btnCompris"
        Me.btnCompris.TabIndex = 1
        '
        'FrmRappel
        '
        Me.AcceptButton = Me.btnCompris
        Me.CancelButton = Me.btnCompris
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 17.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(560, 410)
        Me.Controls.Add(Me.lblIntro)
        Me.Controls.Add(Me.lstRappels)
        Me.Controls.Add(Me.btnCompris)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.75!)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmRappel"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.SymboleFenetre = MonCampusISGE.SymboleAkan.Nsoromma
        Me.TitreFenetre = "Rappel : à rendre sous 48 h"
        Me.Text = "Rappel : à rendre sous 48 h - MonCampus ISGE"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblIntro As System.Windows.Forms.Label
    Friend WithEvents lstRappels As System.Windows.Forms.ListBox
    Friend WithEvents btnCompris As System.Windows.Forms.Button

End Class
