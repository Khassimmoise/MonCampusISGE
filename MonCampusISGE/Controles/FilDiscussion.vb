Imports System.ComponentModel
Imports System.Drawing.Drawing2D

''' <summary>
''' Fil de discussion façon messagerie : bulles de l'étudiant à droite (vert), de l'assistant à gauche,
''' indicateur « l'assistant écrit… » animé. Tout est dessiné (OnPaint), comme les graphiques du projet.
''' Clic droit sur une bulle : copier son texte.
''' </summary>
Public Class FilDiscussion
    Inherits Panel

    Private Class MessageFil
        Public Property DeLEtudiant As Boolean
        Public Property Texte As String = ""
        Public Property Heure As Date
        Public Property Zone As Rectangle      ' position calculée (coordonnées du contenu)
    End Class

    Private ReadOnly messages As New List(Of MessageFil)
    Private ReadOnly minuterie As New Timer() With {.Interval = 350}
    Private _enTrainDEcrire As Boolean
    Private etapeAnimation As Integer
    Private hauteurMessages As Integer     ' hauteur cumulée des messages déjà positionnés (mise à jour message par message)
    Private hauteurContenu As Integer      ' hauteur totale affichée (messages + indicateur « en train d'écrire »)
    Private ReadOnly menu As New ContextMenuStrip()
    Private messageSousSouris As MessageFil
    Private ReadOnly avatar As Bitmap

    Private Const MARGE As Integer = 16
    Private Const RAYON As Integer = 12
    Private Const TAILLE_AVATAR As Integer = 34

    Public Sub New()
        SetStyle(ControlStyles.OptimizedDoubleBuffer Or ControlStyles.AllPaintingInWmPaint Or
                 ControlStyles.UserPaint Or ControlStyles.ResizeRedraw, True)
        AutoScroll = True
        Font = New Font("Segoe UI", 10.5F)
        hauteurMessages = MARGE
        hauteurContenu = MARGE
        AddHandler minuterie.Tick, Sub(s, e)
                                       etapeAnimation = (etapeAnimation + 1) Mod 4
                                       Invalidate()
                                   End Sub
        menu.Items.Add("Copier ce message", Nothing, Sub(s, e) CopierMessage())
        menu.Items.Add("Copier toute la discussion", Nothing, Sub(s, e) CopierTout())
        ContextMenuStrip = menu
        Try
            avatar = SymbolesAkan.CreerImage(SymboleAkan.Nsoromma, TAILLE_AVATAR - 10, Theme.Dore)
        Catch ex As Exception
            avatar = Nothing
        End Try
    End Sub

    ''' <summary>Affiche les trois petits points animés pendant que l'assistant prépare sa réponse.</summary>
    <Browsable(False), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property EnTrainDEcrire As Boolean
        Get
            Return _enTrainDEcrire
        End Get
        Set(value As Boolean)
            _enTrainDEcrire = value
            If value Then minuterie.Start() Else minuterie.Stop()
            MettreAJourHauteurTotale()     ' seule la place réservée en bas change, aucun message ne bouge
            DefilerEnBas()
        End Set
    End Property

    Public Sub AjouterMessage(texte As String, deLEtudiant As Boolean)
        Dim m As New MessageFil With {.Texte = If(texte, ""), .DeLEtudiant = deLEtudiant, .Heure = Date.Now}
        messages.Add(m)
        PositionnerNouveauMessage(m)        ' ne mesure/positionne QUE ce nouveau message
        MettreAJourHauteurTotale()
        DefilerEnBas()
    End Sub

    Public Sub Effacer()
        messages.Clear()
        hauteurMessages = MARGE
        MettreAJourHauteurTotale()
    End Sub

    Public ReadOnly Property NombreMessages As Integer
        Get
            Return messages.Count
        End Get
    End Property

    ' ------------------------------------------------------------------
    '  Mise en page : chaque bulle prend la hauteur de son texte
    ' ------------------------------------------------------------------

    ''' <summary>
    ''' Largeur réservée à la barre de défilement verticale, QU'ELLE SOIT VISIBLE OU NON à l'instant T.
    ''' Avant ce correctif, cette propriété se basait sur ClientSize.Width tel quel ; dès que la conversation
    ''' devenait assez longue pour faire apparaître la barre, ClientSize.Width rétrécissait, ce qui déclenchait
    ''' un nouveau passage dans OnResize -> Recalculer juste après celui en cours, avec une largeur de bulle
    ''' différente : toutes les bulles étaient repositionnées deux fois de suite avec deux largeurs différentes,
    ''' ce qui donnait l'impression que les bulles restaient figées ou se chevauchaient une fois la conversation
    ''' longue. En réservant toujours cette largeur, l'apparition de la barre ne change plus rien au calcul.
    ''' </summary>
    Private ReadOnly Property LargeurMaxBulle As Integer
        Get
            Dim largeurBarre As Integer = SystemInformation.VerticalScrollBarWidth
            Return Math.Max(200, CInt((ClientSize.Width - largeurBarre - 2 * MARGE - TAILLE_AVATAR) * 0.78))
        End Get
    End Property

    Private Const FORMAT_TEXTE As TextFormatFlags = TextFormatFlags.WordBreak Or TextFormatFlags.TextBoxControl Or TextFormatFlags.NoPrefix

    ''' <summary>Mesure et positionne UNIQUEMENT le message passé en paramètre, à la suite des précédents.</summary>
    Private Sub PositionnerNouveauMessage(m As MessageFil)
        Dim largeurMax As Integer = LargeurMaxBulle
        Using g As Graphics = CreateGraphics()
            Dim taille As Size = TextRenderer.MeasureText(g, m.Texte, Font, New Size(largeurMax - 24, Integer.MaxValue), FORMAT_TEXTE)
            Dim l As Integer = Math.Min(largeurMax, taille.Width + 24)
            Dim h As Integer = taille.Height + 34                      ' texte + heure
            Dim x As Integer = If(m.DeLEtudiant, ClientSize.Width - MARGE - l, MARGE + TAILLE_AVATAR + 8)
            m.Zone = New Rectangle(x, hauteurMessages, l, h)
            hauteurMessages += h + 12
        End Using
    End Sub

    ''' <summary>
    ''' Repositionne TOUS les messages. Seulement nécessaire quand la largeur disponible change (redimensionnement) :
    ''' avant ce correctif, cette méthode était aussi appelée à CHAQUE message ajouté, ce qui remesurait tout
    ''' l'historique à chaque réponse de l'assistant (coût qui grandit avec le nombre de messages). Sur une
    ''' conversation longue, ce recalcul complet finissait par bloquer un instant le thread d'interface : les
    ''' bulles semblaient figées pendant ce calcul, puis plusieurs mises à jour en attente (dont l'animation
    ''' « en train d'écrire ») s'affichaient d'un coup, d'où l'impression de bulles mélangées.
    ''' </summary>
    Private Sub Recalculer()
        Dim y As Integer = MARGE
        Dim largeurMax As Integer = LargeurMaxBulle
        Using g As Graphics = CreateGraphics()
            For Each m As MessageFil In messages
                Dim taille As Size = TextRenderer.MeasureText(g, m.Texte, Font, New Size(largeurMax - 24, Integer.MaxValue), FORMAT_TEXTE)
                Dim l As Integer = Math.Min(largeurMax, taille.Width + 24)
                Dim h As Integer = taille.Height + 34                      ' texte + heure
                Dim x As Integer = If(m.DeLEtudiant, ClientSize.Width - MARGE - l, MARGE + TAILLE_AVATAR + 8)
                m.Zone = New Rectangle(x, y, l, h)
                y += h + 12
            Next
        End Using
        hauteurMessages = y
        MettreAJourHauteurTotale()
    End Sub

    Private Sub MettreAJourHauteurTotale()
        hauteurContenu = hauteurMessages + If(_enTrainDEcrire, 50, 0)
        AutoScrollMinSize = New Size(0, hauteurContenu)
        Invalidate()
    End Sub

    Private Sub DefilerEnBas()
        AutoScrollPosition = New Point(0, Math.Max(0, hauteurContenu - ClientSize.Height))
        Invalidate()
    End Sub

    Protected Overrides Sub OnResize(eventargs As EventArgs)
        MyBase.OnResize(eventargs)
        If IsHandleCreated Then Recalculer()
    End Sub

    ' ------------------------------------------------------------------
    '  Dessin
    ' ------------------------------------------------------------------

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g As Graphics = e.Graphics
        g.Clear(Theme.FondCarte)
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.TranslateTransform(0, AutoScrollPosition.Y)
        Dim policeHeure As New Font(Font.FontFamily, 7.5F)
        ' Ne dessine que les bulles présentes dans la zone visible : sur une conversation de plusieurs
        ' centaines de messages, redessiner tout l'historique à chaque Invalidate() (y compris l'animation
        ' « en train d'écrire », qui invalide 3 fois par seconde) devenait de plus en plus coûteux.
        Dim hautVisible As Integer = -AutoScrollPosition.Y
        Dim basVisible As Integer = hautVisible + ClientSize.Height
        Try
            If messages.Count = 0 AndAlso Not _enTrainDEcrire Then
                TextRenderer.DrawText(g, "Posez une question à votre assistant…", Font, ClientRectangle, Theme.TexteDiscret,
                                      TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter)
            End If
            For Each m As MessageFil In messages
                Dim zone As Rectangle = m.Zone
                If zone.Bottom < hautVisible OrElse zone.Top > basVisible Then Continue For
                Dim fond As Color = If(m.DeLEtudiant, Theme.Vert, If(Theme.Sombre, Color.FromArgb(56, 56, 56), Color.FromArgb(246, 241, 230)))
                Dim texte As Color = If(m.DeLEtudiant, Color.White, Theme.Texte)
                Using chemin As GraphicsPath = Theme.CheminArrondi(zone, RAYON), pinceau As New SolidBrush(fond)
                    g.FillPath(pinceau, chemin)
                End Using
                If Not m.DeLEtudiant Then
                    ' Petite barre dorée à gauche + avatar Adinkra (Nsoromma, « l'étoile qui guide »)
                    Using p As New SolidBrush(Theme.Dore)
                        g.FillRectangle(p, zone.X, zone.Y + RAYON, 3, zone.Height - 2 * RAYON)
                    End Using
                    Dim av As New Rectangle(MARGE, zone.Y, TAILLE_AVATAR, TAILLE_AVATAR)
                    Using p As New SolidBrush(Theme.Noir)
                        g.FillEllipse(p, av)
                    End Using
                    If avatar IsNot Nothing Then g.DrawImage(avatar, av.X + 5, av.Y + 5, TAILLE_AVATAR - 10, TAILLE_AVATAR - 10)
                End If
                TextRenderer.DrawText(g, m.Texte, Font, New Rectangle(zone.X + 12, zone.Y + 9, zone.Width - 24, zone.Height - 30), texte, FORMAT_TEXTE)
                TextRenderer.DrawText(g, m.Heure.ToString("HH:mm"), policeHeure, New Rectangle(zone.X + 12, zone.Bottom - 20, zone.Width - 24, 16),
                                      If(m.DeLEtudiant, Color.FromArgb(210, 235, 215), Theme.TexteDiscret), TextFormatFlags.Right)
            Next
            If _enTrainDEcrire Then
                Dim y As Integer = hauteurContenu - 50
                Dim bulle As New Rectangle(MARGE + TAILLE_AVATAR + 8, y, 74, 36)
                Using chemin As GraphicsPath = Theme.CheminArrondi(bulle, RAYON),
                      pinceau As New SolidBrush(If(Theme.Sombre, Color.FromArgb(56, 56, 56), Color.FromArgb(246, 241, 230)))
                    g.FillPath(pinceau, chemin)
                End Using
                For i As Integer = 0 To 2
                    Dim actif As Boolean = (i = etapeAnimation Mod 3)
                    Using p As New SolidBrush(If(actif, Theme.Dore, Theme.Gris))
                        g.FillEllipse(p, bulle.X + 16 + i * 16, bulle.Y + If(actif, 12, 15), 9, 9)
                    End Using
                Next
            End If
        Finally
            policeHeure.Dispose()
        End Try
    End Sub

    ' ------------------------------------------------------------------
    '  Copier (clic droit)
    ' ------------------------------------------------------------------

    Protected Overrides Sub OnMouseDown(e As MouseEventArgs)
        MyBase.OnMouseDown(e)
        Focus()
        Dim p As New Point(e.X, e.Y - AutoScrollPosition.Y)
        messageSousSouris = messages.LastOrDefault(Function(m) m.Zone.Contains(p))
    End Sub

    Private Sub CopierMessage()
        Dim m As MessageFil = If(messageSousSouris, messages.LastOrDefault())
        If m IsNot Nothing Then Clipboard.SetText(m.Texte)
    End Sub

    Private Sub CopierTout()
        If messages.Count = 0 Then Return
        Clipboard.SetText(String.Join(Environment.NewLine & Environment.NewLine,
                                      messages.Select(Function(m) $"[{m.Heure:HH:mm}] {If(m.DeLEtudiant, "Moi", "Assistant")} : {m.Texte}")))
    End Sub

    Protected Overrides Sub Dispose(disposing As Boolean)
        If disposing Then
            minuterie.Dispose()
            menu.Dispose()
            avatar?.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

End Class
