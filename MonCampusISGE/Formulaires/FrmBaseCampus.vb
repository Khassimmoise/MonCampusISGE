Imports System.ComponentModel

''' <summary>
''' Formulaire de base dont HÉRITENT toutes les fenêtres de l'application :
''' bandeau noir avec motif Kente, nom de l'application, titre de la fenêtre
''' et symbole Adinkra du module (avec sa signification).
''' Dans une fenêtre fille, il suffit de régler TitreFenetre et SymboleFenetre.
''' </summary>
Public Class FrmBaseCampus

    Private _titreFenetre As String = "Titre de la fenêtre"
    Private _symboleFenetre As SymboleAkan = SymboleAkan.Adinkrahene

    <Category("MonCampus"), Description("Titre affiché dans le bandeau et la barre de titre."), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)>
    Public Property TitreFenetre As String
        Get
            Return _titreFenetre
        End Get
        Set(value As String)
            _titreFenetre = value
            lblTitreFenetre.Text = value
            Text = $"{value} - MonCampus ISGE"
        End Set
    End Property

    <Category("MonCampus"), Description("Symbole Adinkra du module."), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)>
    Public Property SymboleFenetre As SymboleAkan
        Get
            Return _symboleFenetre
        End Get
        Set(value As SymboleAkan)
            _symboleFenetre = value
            symEntete.Symbole = value
            lblSymbole.Text = $"{SymbolesAkan.Nom(value)} : « {SymbolesAkan.Traduction(value)} »{Environment.NewLine}{SymbolesAkan.Signification(value)}"
        End Set
    End Property

    ''' <summary>Vrai quand la fenêtre est ouverte dans le Concepteur de Visual Studio.</summary>
    Protected ReadOnly Property EnConception As Boolean
        Get
            Return LicenseManager.UsageMode = LicenseUsageMode.Designtime OrElse DesignMode
        End Get
    End Property

    ''' <summary>
    ''' Faux pour une fenêtre qui doit garder sa taille (ex. la connexion).
    ''' Une fenêtre fille peut le redéfinir : Protected Overrides ReadOnly Property PermettreAgrandissement As Boolean.
    ''' </summary>
    Protected Overridable ReadOnly Property PermettreAgrandissement As Boolean
        Get
            Return True
        End Get
    End Property

    ''' <summary>
    ''' Vrai : si l'écran est plus petit que la fenêtre dessinée, des barres de défilement apparaissent.
    ''' Le tableau de bord (FrmAccueil) le redéfinit à Faux : il fait défiler son propre panneau de contenu.
    ''' </summary>
    Protected Overridable ReadOnly Property DefilerSiTropPetit As Boolean
        Get
            Return True
        End Get
    End Property

    Protected Overrides Sub OnLoad(e As EventArgs)
        If Not EnConception Then
            Try
                Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath)
            Catch ex As Exception
                ' pas d'icône : sans importance
            End Try
            ' Le thème est appliqué AVANT l'événement Load des fenêtres filles :
            ' leurs réglages de couleur particuliers restent donc prioritaires.
            Theme.Appliquer(Me)
            Try
                AdapterALEcran()
            Catch ex As Exception
                Journal.Ecrire(ex, $"Adaptation de la taille de {Name}")   ' jamais bloquant
            End Try
        End If
        MyBase.OnLoad(e)
    End Sub

    ' ==================================================================
    '  Taille « moyenne » à l'ouverture, et fenêtre agrandissable
    ' ==================================================================

    ''' <summary>
    ''' Appelée à l'ouverture de CHAQUE fenêtre (grâce à l'héritage, une seule fois dans le code) :
    '''  • fenêtre de saisie (bordure fixe) : elle devient redimensionnable ; ses zones de texte
    '''    s'élargissent et ses boutons restent collés en bas à droite (ancrage automatique) ;
    '''  • fenêtre de module : taille moyenne (au plus 85 % de l'écran), barres de défilement si l'écran
    '''    est trop petit, bouton Agrandir et touche F11 pour passer en plein écran.
    ''' </summary>
    Private Sub AdapterALEcran()
        Dim ecran As Rectangle = Screen.FromPoint(Cursor.Position).WorkingArea
        If Owner IsNot Nothing Then ecran = Screen.FromControl(Owner).WorkingArea
        Dim bordure As Size = Size - ClientSize            ' épaisseur des bords + barre de titre

        Dim estDialogue As Boolean = FormBorderStyle = FormBorderStyle.FixedDialog OrElse
                                     FormBorderStyle = FormBorderStyle.FixedSingle OrElse
                                     FormBorderStyle = FormBorderStyle.Fixed3D
        If estDialogue Then
            If Not PermettreAgrandissement Then Return
            Dim clientConception As Size = ClientSize
            AncrerAutomatiquement(Me)
            FormBorderStyle = FormBorderStyle.Sizable
            MaximizeBox = True
            MinimizeBox = False
            SizeGripStyle = SizeGripStyle.Show
            ClientSize = clientConception
            MinimumSize = Size                              ' jamais plus petite que prévu : rien n'est caché
        Else
            ' Fenêtre de module : la taille dessinée si elle tient, sinon 85 % de l'écran.
            Dim clientConception As Size = ClientSize
            Dim largeur As Integer = Math.Min(Width, CInt(ecran.Width * 0.85))
            Dim hauteur As Integer = Math.Min(Height, CInt(ecran.Height * 0.85))
            MinimumSize = New Size(Math.Min(If(MinimumSize.IsEmpty, 640, MinimumSize.Width), largeur),
                                   Math.Min(If(MinimumSize.IsEmpty, 480, MinimumSize.Height), hauteur))
            Size = New Size(largeur, hauteur)
            MaximizeBox = True
            ' Écran trop petit : on fait défiler plutôt que de couper des contrôles.
            If DefilerSiTropPetit AndAlso (ClientSize.Width < clientConception.Width OrElse ClientSize.Height < clientConception.Height) Then
                AutoScroll = True
                ' Seulement dans la direction trop petite (souvent la hauteur sur un portable 1366 × 768)
                AutoScrollMinSize = New Size(If(ClientSize.Width < clientConception.Width, clientConception.Width, 0),
                                             If(ClientSize.Height < clientConception.Height, clientConception.Height, 0))
            End If
        End If

        ' Centrage (sur la fenêtre parente si elle existe, sinon sur l'écran)
        If StartPosition = FormStartPosition.CenterParent AndAlso Owner IsNot Nothing Then
            Location = New Point(Owner.Left + (Owner.Width - Width) \ 2, Owner.Top + (Owner.Height - Height) \ 2)
        Else
            Location = New Point(ecran.Left + (ecran.Width - Width) \ 2, ecran.Top + (ecran.Height - Height) \ 2)
        End If
        ' Toujours entièrement visible
        Location = New Point(Math.Max(ecran.Left, Math.Min(Left, ecran.Right - Width)),
                             Math.Max(ecran.Top, Math.Min(Top, ecran.Bottom - Height)))
        StartPosition = FormStartPosition.Manual
    End Sub

    ''' <summary>
    ''' Règle l'ancrage (Anchor) des contrôles qui n'en ont pas, pour que la fenêtre s'agrandisse proprement :
    '''  • zone de texte, liste, grille, cadre sans voisin à droite → s'élargit (gauche + droite) ;
    '''  • bouton de la dernière ligne → reste en bas (à droite ou à gauche selon sa place) ;
    '''  • élément centré (logo, titre) → reste centré ;
    '''  • liste ou grille au-dessus des boutons → grandit aussi en hauteur.
    ''' </summary>
    Private Sub AncrerAutomatiquement(conteneur As Control)
        Dim enfants As List(Of Control) = conteneur.Controls.Cast(Of Control)().
            Where(Function(c) c.Dock = DockStyle.None).ToList()
        Dim hauteur As Integer = conteneur.ClientSize.Height
        Dim largeur As Integer = conteneur.ClientSize.Width
        Dim hautBoutonsBas As Integer = hauteur
        If conteneur Is Me Then
            For Each b As Control In enfants.Where(Function(c) TypeOf c Is Button AndAlso c.Top > hauteur - 90)
                hautBoutonsBas = Math.Min(hautBoutonsBas, b.Top)
            Next
        End If

        ' Bord droit commun des champs : seuls les champs qui l'atteignent s'élargissent (les champs courts restent courts)
        Dim bordDroit As Integer = enfants.Where(Function(c) EstExtensible(c)).Select(Function(c) c.Right).DefaultIfEmpty(0).Max()

        For Each c As Control In enfants
            If c.Anchor <> (AnchorStyles.Top Or AnchorStyles.Left) Then Continue For   ' déjà réglé dans le Concepteur
            Dim courant As Control = c
            Dim voisinsADroite = enfants.Where(Function(v) v IsNot courant AndAlso v.Left >= courant.Right - 2 AndAlso
                                                   v.Top < courant.Bottom AndAlso v.Bottom > courant.Top).ToList()
            Dim centre As Integer = c.Left + c.Width \ 2

            If conteneur Is Me AndAlso TypeOf c Is Button AndAlso c.Top >= hautBoutonsBas Then
                c.Anchor = AnchorStyles.Bottom Or If(c.Right > largeur \ 2, AnchorStyles.Right, AnchorStyles.Left)
            ElseIf EstExtensible(c) AndAlso c.Right >= bordDroit - 30 Then
                If voisinsADroite.All(Function(v) Not EstExtensible(v) AndAlso Not TypeOf v Is ZoneNumerique) Then
                    c.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
                    For Each v As Control In voisinsADroite
                        If v.Anchor = (AnchorStyles.Top Or AnchorStyles.Left) Then v.Anchor = AnchorStyles.Top Or AnchorStyles.Right
                    Next
                    ' Liste / grille / zone multiligne juste au-dessus des boutons : grandit aussi vers le bas
                    If conteneur Is Me AndAlso EstExtensibleEnHauteur(c) AndAlso c.Bottom <= hautBoutonsBas AndAlso
                       Not enfants.Any(Function(v) v IsNot courant AndAlso v.Top >= courant.Bottom AndAlso v.Top < hautBoutonsBas) Then
                        c.Anchor = c.Anchor Or AnchorStyles.Bottom
                    End If
                End If
            ElseIf (TypeOf c Is PictureBox OrElse (TypeOf c Is Label AndAlso DirectCast(c, Label).TextAlign.ToString().Contains("Center"))) AndAlso
                   Math.Abs(centre - largeur \ 2) <= 6 AndAlso c.Width < largeur - 40 Then
                c.Anchor = AnchorStyles.Top                      ' centré : reste centré
            End If

            If (TypeOf c Is GroupBox OrElse TypeOf c Is Panel) AndAlso c.HasChildren Then AncrerAutomatiquement(c)
        Next
    End Sub

    Private Shared Function EstExtensible(c As Control) As Boolean
        If TypeOf c Is ZoneNumerique Then Return False
        If TypeOf c Is Label Then Return Not DirectCast(c, Label).AutoSize AndAlso Not TypeOf c Is LinkLabel
        Return TypeOf c Is TextBox OrElse TypeOf c Is ComboBox OrElse TypeOf c Is ListBox OrElse
               TypeOf c Is DataGridView OrElse TypeOf c Is GroupBox OrElse TypeOf c Is ProgressBar OrElse
               (TypeOf c Is Panel AndAlso c.Name <> "pnlBandeau")
    End Function

    Private Shared Function EstExtensibleEnHauteur(c As Control) As Boolean
        Return TypeOf c Is ListBox OrElse TypeOf c Is DataGridView OrElse
               (TypeOf c Is TextBox AndAlso DirectCast(c, TextBox).Multiline)
    End Function

    ''' <summary>F11 : plein écran / taille normale, dans toutes les fenêtres.</summary>
    Protected Overrides Function ProcessCmdKey(ByRef msg As Message, keyData As Keys) As Boolean
        If keyData = Keys.F11 AndAlso MaximizeBox AndAlso Not EnConception Then
            BasculerPleinEcran()
            Return True
        End If
        Return MyBase.ProcessCmdKey(msg, keyData)
    End Function

    Public Sub BasculerPleinEcran()
        WindowState = If(WindowState = FormWindowState.Maximized, FormWindowState.Normal, FormWindowState.Maximized)
    End Sub

    ''' <summary>Double-clic sur le bandeau : comme sur la barre de titre, la fenêtre s'agrandit.</summary>
    Private Sub Bandeau_DoubleClick(sender As Object, e As EventArgs) Handles pnlBandeau.DoubleClick, lblTitreFenetre.DoubleClick, lblNomApp.DoubleClick
        If MaximizeBox Then BasculerPleinEcran()
    End Sub

    ''' <summary>Masque la signification du symbole si la fenêtre est trop étroite pour l'afficher à côté du titre.</summary>
    Private Sub AjusterBandeau()
        If lblSymbole Is Nothing OrElse lblTitreFenetre Is Nothing Then Return
        Dim largeurTexte As Integer = 0
        For Each ligne As String In lblSymbole.Text.Split(CChar(vbLf))
            largeurTexte = Math.Max(largeurTexte, TextRenderer.MeasureText(ligne.Trim(), lblSymbole.Font).Width)
        Next
        lblSymbole.Visible = lblTitreFenetre.Right + 16 < lblSymbole.Right - largeurTexte
    End Sub

    Protected Overrides Sub OnResize(e As EventArgs)
        MyBase.OnResize(e)
        AjusterBandeau()
    End Sub

    Protected Overrides Sub OnShown(e As EventArgs)
        MyBase.OnShown(e)
        AjusterBandeau()
    End Sub

    ''' <summary>Réapplique le thème (après un changement clair / sombre).</summary>
    Public Sub AppliquerTheme()
        Theme.Appliquer(Me)
        Invalidate(True)
    End Sub

End Class
