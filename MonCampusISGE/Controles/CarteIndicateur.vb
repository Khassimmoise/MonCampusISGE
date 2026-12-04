Imports System.ComponentModel
Imports System.Drawing.Drawing2D

''' <summary>
''' Carte du tableau de bord : un titre, une grande valeur, un détail, une barre de couleur
''' à gauche et un symbole Adinkra en haut à droite. Hérite de Panel : on peut y poser
''' d'autres contrôles (ex. la ProgressBar de la carte Budget).
''' </summary>
Public Class CarteIndicateur
    Inherits Panel

    Private _titre As String = "Titre"
    Private _valeur As String = "-"
    Private _detail As String = ""
    Private _couleurAccent As Color = Theme.Vert
    Private _couleurValeur As Color = Color.Empty
    Private _symbole As SymboleAkan = SymboleAkan.Adinkrahene

    Public Sub New()
        SetStyle(ControlStyles.OptimizedDoubleBuffer Or ControlStyles.AllPaintingInWmPaint Or
                 ControlStyles.UserPaint Or ControlStyles.ResizeRedraw, True)
        Size = New Size(260, 150)
        Padding = New Padding(18, 12, 12, 12)
    End Sub

    <Category("MonCampus"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)>
    Public Property Titre As String
        Get
            Return _titre
        End Get
        Set(value As String)
            _titre = value : Invalidate()
        End Set
    End Property

    <Category("MonCampus"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)>
    Public Property Valeur As String
        Get
            Return _valeur
        End Get
        Set(value As String)
            _valeur = value : Invalidate()
        End Set
    End Property

    <Category("MonCampus"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)>
    Public Property Detail As String
        Get
            Return _detail
        End Get
        Set(value As String)
            _detail = value : Invalidate()
        End Set
    End Property

    <Category("MonCampus"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)>
    Public Property CouleurAccent As Color
        Get
            Return _couleurAccent
        End Get
        Set(value As Color)
            _couleurAccent = value : Invalidate()
        End Set
    End Property

    ''' <summary>Couleur de la grande valeur (Color.Empty = couleur du texte).</summary>
    <Category("MonCampus"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)>
    Public Property CouleurValeur As Color
        Get
            Return _couleurValeur
        End Get
        Set(value As Color)
            _couleurValeur = value : Invalidate()
        End Set
    End Property

    <Category("MonCampus"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)>
    Public Property Symbole As SymboleAkan
        Get
            Return _symbole
        End Get
        Set(value As SymboleAkan)
            _symbole = value : Invalidate()
        End Set
    End Property

    Protected Overrides Sub OnPaintBackground(e As PaintEventArgs)
        Dim parent As Control = Me.Parent
        Using fondParent As New SolidBrush(If(parent IsNot Nothing, parent.BackColor, Theme.Fond))
            e.Graphics.FillRectangle(fondParent, ClientRectangle)
        End Using
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.TextRenderingHint = Drawing.Text.TextRenderingHint.ClearTypeGridFit
        Dim zone As New RectangleF(1, 1, Width - 3, Height - 3)

        ' Fond arrondi + bordure
        Using chemin As GraphicsPath = Theme.CheminArrondi(zone, 12)
            Using fond As New SolidBrush(Theme.FondCarte), bord As New Pen(Theme.Bordure)
                g.FillPath(fond, chemin)
                g.DrawPath(bord, chemin)
            End Using
            ' Barre d'accent à gauche (découpée par l'arrondi)
            Dim ancienneZone As Region = g.Clip
            g.SetClip(chemin)
            Using accent As New SolidBrush(CouleurAccent)
                g.FillRectangle(accent, 0, 0, 7, Height)
            End Using
            g.Clip = ancienneZone
        End Using

        ' Symbole Adinkra discret en haut à droite
        SymbolesAkan.Dessiner(g, Symbole, New RectangleF(Width - 50, 12, 36, 36), Color.FromArgb(150, CouleurAccent))

        Dim x As Single = Padding.Left
        Dim largeurTexte As Single = Width - x - 56
        Using pinceauTitre As New SolidBrush(Theme.TexteDiscret),
              pinceauValeur As New SolidBrush(If(CouleurValeur.IsEmpty, Theme.Texte, CouleurValeur)),
              pinceauDetail As New SolidBrush(Theme.TexteDiscret),
              policeTitre As New Font("Segoe UI Semibold", 10.0F),
              policeValeur As New Font("Segoe UI", 19.0F, FontStyle.Bold),
              policeDetail As New Font("Segoe UI", 9.0F)
            Dim format As New StringFormat With {.Trimming = StringTrimming.EllipsisCharacter}
            g.DrawString(Titre.ToUpper(), policeTitre, pinceauTitre, New RectangleF(x, Padding.Top, largeurTexte, 22), format)
            g.DrawString(Valeur, policeValeur, pinceauValeur, New RectangleF(x, Padding.Top + 24, Width - x - 12, 40), format)
            g.DrawString(Detail, policeDetail, pinceauDetail,
                         New RectangleF(x, Padding.Top + 66, Width - x - 12, Height - Padding.Top - 70), format)
        End Using
    End Sub

End Class
