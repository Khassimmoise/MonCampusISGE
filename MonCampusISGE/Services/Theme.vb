Imports System.Drawing.Drawing2D

''' <summary>
''' Charte graphique « Kente » : or, vert, rouge et noir, les couleurs du tissu akan.
''' Appliquer(Me) parcourt tous les contrôles d'une fenêtre et leur donne le même style :
''' c'est ce qui assure la cohérence visuelle sans régler chaque contrôle à la main.
''' </summary>
Public Module Theme

    ' --- Couleurs Kente ---
    Public ReadOnly Dore As Color = Color.FromArgb(212, 160, 23)
    Public ReadOnly DoreClair As Color = Color.FromArgb(246, 232, 190)
    Public ReadOnly Vert As Color = Color.FromArgb(27, 127, 59)
    Public ReadOnly VertFonce As Color = Color.FromArgb(18, 92, 42)
    Public ReadOnly Rouge As Color = Color.FromArgb(178, 34, 34)
    Public ReadOnly Orange As Color = Color.FromArgb(224, 123, 36)
    Public ReadOnly Noir As Color = Color.FromArgb(28, 28, 28)
    Public ReadOnly Gris As Color = Color.FromArgb(140, 140, 140)

    ''' <summary>Palette des graphiques (une couleur par catégorie).</summary>
    Public ReadOnly PaletteGraphique As Color() = {
        Color.FromArgb(212, 160, 23), Color.FromArgb(27, 127, 59), Color.FromArgb(178, 34, 34),
        Color.FromArgb(46, 74, 139), Color.FromArgb(224, 123, 36), Color.FromArgb(122, 31, 61),
        Color.FromArgb(46, 139, 139), Color.FromArgb(139, 90, 43), Color.FromArgb(90, 90, 90)}

    ''' <summary>Bonus F7.5 : thème sombre.</summary>
    Public Property Sombre As Boolean

    Public ReadOnly Property Fond As Color
        Get
            Return If(Sombre, Color.FromArgb(30, 30, 30), Color.FromArgb(251, 247, 239))
        End Get
    End Property

    Public ReadOnly Property FondCarte As Color
        Get
            Return If(Sombre, Color.FromArgb(44, 44, 44), Color.White)
        End Get
    End Property

    Public ReadOnly Property Texte As Color
        Get
            Return If(Sombre, Color.FromArgb(235, 235, 235), Color.FromArgb(33, 33, 33))
        End Get
    End Property

    Public ReadOnly Property TexteDiscret As Color
        Get
            Return If(Sombre, Color.FromArgb(170, 170, 170), Color.FromArgb(110, 110, 110))
        End Get
    End Property

    Public ReadOnly Property Bordure As Color
        Get
            Return If(Sombre, Color.FromArgb(70, 70, 70), Color.FromArgb(225, 215, 195))
        End Get
    End Property

    Public ReadOnly Property LigneAlternee As Color
        Get
            Return If(Sombre, Color.FromArgb(38, 38, 38), Color.FromArgb(253, 249, 240))
        End Get
    End Property

    Public ReadOnly PoliceNormale As New Font("Segoe UI", 9.75F)
    Public ReadOnly PoliceGras As New Font("Segoe UI", 9.75F, FontStyle.Bold)
    Public ReadOnly PoliceTitre As New Font("Segoe UI Semibold", 15.0F)
    Public ReadOnly PoliceGrande As New Font("Segoe UI", 20.0F, FontStyle.Bold)

    ''' <summary>Noir ou blanc selon la luminosité du fond (lisibilité sur les cases colorées).</summary>
    Public Function CouleurTexteSur(fond As Color) As Color
        Dim luminosite As Double = 0.299 * fond.R + 0.587 * fond.G + 0.114 * fond.B
        Return If(luminosite > 150, Color.FromArgb(33, 33, 33), Color.White)
    End Function

    Public Function CheminArrondi(zone As RectangleF, rayon As Single) As GraphicsPath
        Dim chemin As New GraphicsPath()
        Dim d As Single = Math.Min(rayon * 2, Math.Min(zone.Width, zone.Height))
        If d <= 0 Then
            chemin.AddRectangle(zone)
            Return chemin
        End If
        chemin.AddArc(zone.X, zone.Y, d, d, 180, 90)
        chemin.AddArc(zone.Right - d, zone.Y, d, d, 270, 90)
        chemin.AddArc(zone.Right - d, zone.Bottom - d, d, d, 0, 90)
        chemin.AddArc(zone.X, zone.Bottom - d, d, d, 90, 90)
        chemin.CloseFigure()
        Return chemin
    End Function

    ' ------------------------------------------------------------------
    '  Application du thème à une fenêtre entière
    ' ------------------------------------------------------------------

    Public Sub Appliquer(racine As Control)
        If TypeOf racine Is Form Then
            racine.BackColor = Fond
            racine.ForeColor = Texte
        End If
        For Each ctrl As Control In racine.Controls
            AppliquerA(ctrl)
            If ctrl.HasChildren AndAlso Not TypeOf ctrl Is DataGridView Then Appliquer(ctrl)
        Next
    End Sub

    Private Sub AppliquerA(ctrl As Control)
        ' Le Tag « garder » permet d'exclure un contrôle du thème.
        If TypeOf ctrl.Tag Is String AndAlso CStr(ctrl.Tag) = "garder" Then Return

        If TypeOf ctrl Is Button Then
            StyliserBouton(DirectCast(ctrl, Button))
        ElseIf TypeOf ctrl Is DataGridView Then
            StyliserGrille(DirectCast(ctrl, DataGridView))
        ElseIf TypeOf ctrl Is TextBox Then
            Dim txt = DirectCast(ctrl, TextBox)
            txt.BorderStyle = BorderStyle.FixedSingle
            txt.BackColor = If(txt.ReadOnly, Fond, FondCarte)
            txt.ForeColor = Texte
            ' Longueur raisonnable pour les champs d'une ligne (nom, libellé…) : évite les saisies démesurées.
            If Not txt.Multiline AndAlso txt.MaxLength = 32767 Then txt.MaxLength = 120
            BrancherSurbrillance(ctrl)
        ElseIf TypeOf ctrl Is ComboBox OrElse TypeOf ctrl Is NumericUpDown OrElse TypeOf ctrl Is ListBox Then
            ctrl.BackColor = FondCarte
            ctrl.ForeColor = Texte
            If TypeOf ctrl Is NumericUpDown Then
                Dim nud = DirectCast(ctrl, NumericUpDown)
                ' Chiffres seulement dès la frappe (voir Saisie.FiltrerNumericUpDown)
                RemoveHandler nud.KeyPress, AddressOf Saisie.FiltrerNumericUpDown
                AddHandler nud.KeyPress, AddressOf Saisie.FiltrerNumericUpDown
                If nud.Maximum >= 10000D Then nud.ThousandsSeparator = True     ' 60 000 plutôt que 60000
                nud.TextAlign = HorizontalAlignment.Right
            End If
            If Not TypeOf ctrl Is ListBox Then BrancherSurbrillance(ctrl)
        ElseIf TypeOf ctrl Is GroupBox Then
            ' Titre du cadre en vert (or en sombre) ; ses libellés reprennent la couleur du texte plus bas.
            ctrl.ForeColor = If(Sombre, Dore, VertFonce)
        ElseIf TypeOf ctrl Is MenuStrip OrElse TypeOf ctrl Is ToolStrip OrElse TypeOf ctrl Is StatusStrip Then
            Dim barre = DirectCast(ctrl, ToolStrip)
            barre.Renderer = New ToolStripProfessionalRenderer(New CouleursMenus())
            barre.ForeColor = Texte
            barre.BackColor = FondCarte
            ' La barre d'état est noire : texte clair.
            Dim couleurTexte As Color = If(TypeOf ctrl Is StatusStrip, Color.WhiteSmoke, Texte)
            For Each element As ToolStripItem In barre.Items
                If Not (TypeOf element.Tag Is String AndAlso CStr(element.Tag) = "garder") Then element.ForeColor = couleurTexte
                If TypeOf element Is ToolStripMenuItem Then ColorerSousMenus(DirectCast(element, ToolStripMenuItem))
            Next
        ElseIf TypeOf ctrl Is Label OrElse TypeOf ctrl Is CheckBox OrElse TypeOf ctrl Is RadioButton Then
            ' Les libellés colorés volontairement (messages, alertes) gardent leur couleur.
            ' (Un libellé posé dans un GroupBox hériterait sinon de la couleur du cadre.)
            Dim heriteDuCadre As Boolean = TypeOf ctrl.Parent Is GroupBox AndAlso ctrl.ForeColor = ctrl.Parent.ForeColor
            If EstCouleurDeTexte(ctrl.ForeColor) OrElse heriteDuCadre Then ctrl.ForeColor = Texte
        ElseIf TypeOf ctrl Is Panel AndAlso Not TypeOf ctrl Is CarteIndicateur AndAlso ctrl.Name <> "pnlBandeau" Then
            ctrl.BackColor = Fond
        End If
        If TypeOf ctrl Is LinkLabel Then
            Dim lien = DirectCast(ctrl, LinkLabel)
            lien.LinkColor = If(Sombre, Dore, Vert)
            lien.ActiveLinkColor = Rouge
        End If
    End Sub

    ' ------------------------------------------------------------------
    '  Surbrillance du champ actif : l'utilisateur voit toujours où il tape
    ' ------------------------------------------------------------------

    Public ReadOnly Property FondChampActif As Color
        Get
            Return If(Sombre, Color.FromArgb(58, 52, 36), Color.FromArgb(255, 247, 222))
        End Get
    End Property

    Private Sub BrancherSurbrillance(ctrl As Control)
        RemoveHandler ctrl.Enter, AddressOf Champ_Enter
        RemoveHandler ctrl.Leave, AddressOf Champ_Leave
        AddHandler ctrl.Enter, AddressOf Champ_Enter
        AddHandler ctrl.Leave, AddressOf Champ_Leave
    End Sub

    Private Sub Champ_Enter(sender As Object, e As EventArgs)
        Dim ctrl = DirectCast(sender, Control)
        If TypeOf ctrl Is TextBox AndAlso DirectCast(ctrl, TextBox).ReadOnly Then Return
        ctrl.BackColor = FondChampActif
    End Sub

    Private Sub Champ_Leave(sender As Object, e As EventArgs)
        Dim ctrl = DirectCast(sender, Control)
        ctrl.BackColor = If(TypeOf ctrl Is TextBox AndAlso DirectCast(ctrl, TextBox).ReadOnly, Fond, FondCarte)
    End Sub

    Private Sub ColorerSousMenus(menu As ToolStripMenuItem)
        For Each sousElement As ToolStripItem In menu.DropDownItems
            sousElement.ForeColor = Texte
            If TypeOf sousElement Is ToolStripMenuItem Then ColorerSousMenus(DirectCast(sousElement, ToolStripMenuItem))
        Next
    End Sub

    Private Function EstCouleurDeTexte(c As Color) As Boolean
        Dim argb As Integer = c.ToArgb()
        Return argb = SystemColors.ControlText.ToArgb() OrElse argb = Color.Black.ToArgb() OrElse
               argb = Color.FromArgb(33, 33, 33).ToArgb() OrElse argb = Color.FromArgb(235, 235, 235).ToArgb()
    End Function

    Public Sub StyliserBouton(btn As Button)
        btn.FlatStyle = FlatStyle.Flat
        btn.FlatAppearance.BorderSize = 0
        btn.Cursor = Cursors.Hand
        btn.Font = PoliceGras
        Dim nom As String = btn.Name
        If nom.StartsWith("btnSupprimer") Then
            btn.BackColor = Rouge
            btn.ForeColor = Color.White
        ElseIf nom.StartsWith("btnAnnuler") OrElse nom.StartsWith("btnFermer") OrElse nom.StartsWith("btnMois") Then
            btn.BackColor = If(Sombre, Color.FromArgb(70, 70, 70), Color.FromArgb(230, 224, 212))
            btn.ForeColor = Texte
        ElseIf nom.StartsWith("btnExporter") OrElse nom.StartsWith("btnImprimer") OrElse nom.StartsWith("btnImporter") OrElse
               nom.StartsWith("btnCouleur") OrElse nom.StartsWith("btnSimulateur") Then
            btn.BackColor = Dore
            btn.ForeColor = Noir
        Else
            btn.BackColor = Vert
            btn.ForeColor = Color.White
        End If
        btn.FlatAppearance.MouseOverBackColor = ControlPaint.Light(btn.BackColor, 0.25F)
    End Sub

    Public Sub StyliserGrille(dgv As DataGridView)
        dgv.BackgroundColor = FondCarte
        dgv.BorderStyle = BorderStyle.None
        dgv.GridColor = Bordure
        dgv.EnableHeadersVisualStyles = False
        dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None
        dgv.ColumnHeadersHeight = 34
        dgv.ColumnHeadersDefaultCellStyle.BackColor = Noir
        dgv.ColumnHeadersDefaultCellStyle.ForeColor = Dore
        dgv.ColumnHeadersDefaultCellStyle.Font = PoliceGras
        dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = Noir
        dgv.RowHeadersDefaultCellStyle.BackColor = Noir
        dgv.RowHeadersDefaultCellStyle.ForeColor = Dore
        dgv.DefaultCellStyle.BackColor = FondCarte
        dgv.DefaultCellStyle.ForeColor = Texte
        dgv.DefaultCellStyle.SelectionBackColor = DoreClair
        dgv.DefaultCellStyle.SelectionForeColor = Noir
        dgv.DefaultCellStyle.Font = PoliceNormale
        dgv.AlternatingRowsDefaultCellStyle.BackColor = LigneAlternee
        dgv.RowTemplate.Height = 28
    End Sub

    ''' <summary>Couleurs des menus et barres d'outils (MenuStrip, ToolStrip, StatusStrip).</summary>
    Private Class CouleursMenus
        Inherits ProfessionalColorTable

        Public Overrides ReadOnly Property MenuItemSelected As Color
            Get
                Return DoreClair
            End Get
        End Property
        Public Overrides ReadOnly Property MenuItemBorder As Color
            Get
                Return Dore
            End Get
        End Property
        Public Overrides ReadOnly Property MenuItemSelectedGradientBegin As Color
            Get
                Return DoreClair
            End Get
        End Property
        Public Overrides ReadOnly Property MenuItemSelectedGradientEnd As Color
            Get
                Return DoreClair
            End Get
        End Property
        Public Overrides ReadOnly Property MenuItemPressedGradientBegin As Color
            Get
                Return Dore
            End Get
        End Property
        Public Overrides ReadOnly Property MenuItemPressedGradientEnd As Color
            Get
                Return Dore
            End Get
        End Property
        Public Overrides ReadOnly Property MenuStripGradientBegin As Color
            Get
                Return FondCarte
            End Get
        End Property
        Public Overrides ReadOnly Property MenuStripGradientEnd As Color
            Get
                Return FondCarte
            End Get
        End Property
        Public Overrides ReadOnly Property ToolStripGradientBegin As Color
            Get
                Return FondCarte
            End Get
        End Property
        Public Overrides ReadOnly Property ToolStripGradientMiddle As Color
            Get
                Return FondCarte
            End Get
        End Property
        Public Overrides ReadOnly Property ToolStripGradientEnd As Color
            Get
                Return FondCarte
            End Get
        End Property
        Public Overrides ReadOnly Property ToolStripDropDownBackground As Color
            Get
                Return FondCarte
            End Get
        End Property
        Public Overrides ReadOnly Property ImageMarginGradientBegin As Color
            Get
                Return FondCarte
            End Get
        End Property
        Public Overrides ReadOnly Property ImageMarginGradientMiddle As Color
            Get
                Return FondCarte
            End Get
        End Property
        Public Overrides ReadOnly Property ImageMarginGradientEnd As Color
            Get
                Return FondCarte
            End Get
        End Property
        Public Overrides ReadOnly Property ButtonSelectedHighlight As Color
            Get
                Return DoreClair
            End Get
        End Property
        Public Overrides ReadOnly Property ButtonSelectedGradientBegin As Color
            Get
                Return DoreClair
            End Get
        End Property
        Public Overrides ReadOnly Property ButtonSelectedGradientEnd As Color
            Get
                Return DoreClair
            End Get
        End Property
        Public Overrides ReadOnly Property ButtonSelectedBorder As Color
            Get
                Return Dore
            End Get
        End Property
        Public Overrides ReadOnly Property StatusStripGradientBegin As Color
            Get
                Return Noir
            End Get
        End Property
        Public Overrides ReadOnly Property StatusStripGradientEnd As Color
            Get
                Return Noir
            End Get
        End Property
        Public Overrides ReadOnly Property ToolStripBorder As Color
            Get
                Return Bordure
            End Get
        End Property
    End Class

End Module
