<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmAssistant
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
        Me.lblMoteur = New System.Windows.Forms.Label()
        Me.cboMoteur = New System.Windows.Forms.ComboBox()
        Me.lblModele = New System.Windows.Forms.Label()
        Me.txtModele = New System.Windows.Forms.TextBox()
        Me.lblEtatMoteur = New System.Windows.Forms.Label()
        Me.btnEffacer = New System.Windows.Forms.Button()
        Me.filDiscussion = New MonCampusISGE.FilDiscussion()
        Me.flpSuggestions = New System.Windows.Forms.FlowLayoutPanel()
        Me.txtQuestion = New System.Windows.Forms.TextBox()
        Me.btnEnvoyer = New System.Windows.Forms.Button()
        Me.lblAvertissement = New System.Windows.Forms.Label()
        Me.tipAide = New System.Windows.Forms.ToolTip(Me.components)
        Me.SuspendLayout()
        '
        'lblMoteur
        '
        Me.lblMoteur.AutoSize = True
        Me.lblMoteur.Location = New System.Drawing.Point(20, 89)
        Me.lblMoteur.Name = "lblMoteur"
        Me.lblMoteur.Text = "Moteur :"
        '
        'cboMoteur
        '
        Me.cboMoteur.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboMoteur.FormattingEnabled = True
        Me.cboMoteur.Location = New System.Drawing.Point(86, 85)
        Me.cboMoteur.Name = "cboMoteur"
        Me.cboMoteur.Size = New System.Drawing.Size(250, 25)
        Me.cboMoteur.TabIndex = 3
        Me.tipAide.SetToolTip(Me.cboMoteur, "Local : intégré, instantané, sans internet." & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Ollama : un grand modèle de langage installé sur ce PC (optionnel).")
        '
        'lblModele
        '
        Me.lblModele.AutoSize = True
        Me.lblModele.Location = New System.Drawing.Point(352, 89)
        Me.lblModele.Name = "lblModele"
        Me.lblModele.Text = "Modèle :"
        '
        'txtModele
        '
        Me.txtModele.Location = New System.Drawing.Point(418, 85)
        Me.txtModele.Name = "txtModele"
        Me.txtModele.Size = New System.Drawing.Size(130, 25)
        Me.txtModele.TabIndex = 4
        Me.tipAide.SetToolTip(Me.txtModele, "Nom du modèle Ollama (ex. llama3.2, mistral, qwen2.5)")
        '
        'lblEtatMoteur
        '
        Me.lblEtatMoteur.AutoSize = True
        Me.lblEtatMoteur.Font = New System.Drawing.Font("Segoe UI", 8.25!)
        Me.lblEtatMoteur.ForeColor = System.Drawing.Color.Gray
        Me.lblEtatMoteur.Location = New System.Drawing.Point(560, 90)
        Me.lblEtatMoteur.Name = "lblEtatMoteur"
        Me.lblEtatMoteur.Text = ""
        '
        'btnEffacer
        '
        Me.btnEffacer.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnEffacer.Location = New System.Drawing.Point(744, 82)
        Me.btnEffacer.Name = "btnEffacer"
        Me.btnEffacer.Size = New System.Drawing.Size(156, 32)
        Me.btnEffacer.TabIndex = 5
        Me.btnEffacer.Text = "Nouvelle discussion"
        Me.btnEffacer.UseVisualStyleBackColor = False
        '
        'filDiscussion
        '
        Me.filDiscussion.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.filDiscussion.Location = New System.Drawing.Point(20, 124)
        Me.filDiscussion.Name = "filDiscussion"
        Me.filDiscussion.Size = New System.Drawing.Size(880, 398)
        Me.filDiscussion.TabIndex = 6
        '
        'flpSuggestions
        '
        Me.flpSuggestions.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.flpSuggestions.Location = New System.Drawing.Point(20, 530)
        Me.flpSuggestions.Name = "flpSuggestions"
        Me.flpSuggestions.Size = New System.Drawing.Size(880, 36)
        Me.flpSuggestions.TabIndex = 2
        Me.flpSuggestions.WrapContents = False
        '
        'txtQuestion
        '
        Me.txtQuestion.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtQuestion.Font = New System.Drawing.Font("Segoe UI", 11.25!)
        Me.txtQuestion.Location = New System.Drawing.Point(20, 575)
        Me.txtQuestion.MaxLength = 500
        Me.txtQuestion.Name = "txtQuestion"
        Me.txtQuestion.PlaceholderText = "Posez votre question… (ex. combien faut-il en Électronique pour avoir 12 ?)"
        Me.txtQuestion.Size = New System.Drawing.Size(750, 27)
        Me.txtQuestion.TabIndex = 0
        '
        'btnEnvoyer
        '
        Me.btnEnvoyer.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnEnvoyer.Location = New System.Drawing.Point(780, 571)
        Me.btnEnvoyer.Name = "btnEnvoyer"
        Me.btnEnvoyer.Size = New System.Drawing.Size(120, 36)
        Me.btnEnvoyer.TabIndex = 1
        Me.btnEnvoyer.Text = "Envoyer"
        Me.btnEnvoyer.UseVisualStyleBackColor = False
        '
        'lblAvertissement
        '
        Me.lblAvertissement.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.lblAvertissement.AutoSize = True
        Me.lblAvertissement.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Italic)
        Me.lblAvertissement.ForeColor = System.Drawing.Color.Gray
        Me.lblAvertissement.Location = New System.Drawing.Point(20, 614)
        Me.lblAvertissement.Name = "lblAvertissement"
        Me.lblAvertissement.Text = "L'assistant utilise uniquement vos données, sur cet ordinateur, sans internet. Vérifiez toujours les conseils importants."
        '
        'FrmAssistant
        '
        Me.AcceptButton = Me.btnEnvoyer
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 17.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(920, 640)
        Me.Controls.Add(Me.lblMoteur)
        Me.Controls.Add(Me.cboMoteur)
        Me.Controls.Add(Me.lblModele)
        Me.Controls.Add(Me.txtModele)
        Me.Controls.Add(Me.lblEtatMoteur)
        Me.Controls.Add(Me.btnEffacer)
        Me.Controls.Add(Me.filDiscussion)
        Me.Controls.Add(Me.flpSuggestions)
        Me.Controls.Add(Me.txtQuestion)
        Me.Controls.Add(Me.btnEnvoyer)
        Me.Controls.Add(Me.lblAvertissement)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.75!)
        Me.MinimumSize = New System.Drawing.Size(760, 540)
        Me.Name = "FrmAssistant"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.SymboleFenetre = MonCampusISGE.SymboleAkan.Nsoromma
        Me.TitreFenetre = "Assistant IA"
        Me.Text = "Assistant IA - MonCampus ISGE"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblMoteur As System.Windows.Forms.Label
    Friend WithEvents cboMoteur As System.Windows.Forms.ComboBox
    Friend WithEvents lblModele As System.Windows.Forms.Label
    Friend WithEvents txtModele As System.Windows.Forms.TextBox
    Friend WithEvents lblEtatMoteur As System.Windows.Forms.Label
    Friend WithEvents btnEffacer As System.Windows.Forms.Button
    Friend WithEvents filDiscussion As MonCampusISGE.FilDiscussion
    Friend WithEvents flpSuggestions As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents txtQuestion As System.Windows.Forms.TextBox
    Friend WithEvents btnEnvoyer As System.Windows.Forms.Button
    Friend WithEvents lblAvertissement As System.Windows.Forms.Label
    Friend WithEvents tipAide As System.Windows.Forms.ToolTip

End Class
