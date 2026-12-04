Imports System.ComponentModel
Imports System.Drawing.Drawing2D

''' <summary>Une valeur à représenter : un libellé, un nombre, une couleur.</summary>
Public Class ElementGraphique
    Public Property Libelle As String = ""
    Public Property Valeur As Double
    Public Property Couleur As Color = Color.Empty

    Public Sub New(libelle As String, valeur As Double, Optional couleur As Color = Nothing)
        Me.Libelle = libelle
        Me.Valeur = valeur
        Me.Couleur = couleur
    End Sub
End Class

''' <summary>
''' Classe mère des graphiques (héritage) : elle dessine le fond, le titre et le message
''' « aucune donnée ». Chaque graphique fille ne dessine que ses données
''' (méthode MustOverride DessinerDonnees : polymorphisme).
''' </summary>
Public MustInherit Class GraphiqueBase
    Inherits Control

    Private _titre As String = "Graphique"
    Protected elements As New List(Of ElementGraphique)

    Public Sub New()
        SetStyle(ControlStyles.OptimizedDoubleBuffer Or ControlStyles.AllPaintingInWmPaint Or
                 ControlStyles.UserPaint Or ControlStyles.ResizeRedraw, True)
        Size = New Size(400, 280)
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
    Public Property MessageVide As String = "Aucune donnée à afficher pour l'instant."

    <Category("MonCampus"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)>
    Public Property FormatValeur As String = "N0"

    Public Sub DefinirDonnees(donnees As IEnumerable(Of ElementGraphique))
        elements = donnees.ToList()
        ' Couleur automatique depuis la palette Kente si aucune n'est donnée
        For i As Integer = 0 To elements.Count - 1
            If elements(i).Couleur.IsEmpty OrElse elements(i).Couleur.A = 0 Then
                elements(i).Couleur = Theme.PaletteGraphique(i Mod Theme.PaletteGraphique.Length)
            End If
        Next
        Invalidate()
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.TextRenderingHint = Drawing.Text.TextRenderingHint.ClearTypeGridFit
        Using fondParent As New SolidBrush(If(Parent IsNot Nothing, Parent.BackColor, Theme.Fond))
            g.FillRectangle(fondParent, ClientRectangle)
        End Using
        Using chemin As GraphicsPath = Theme.CheminArrondi(New RectangleF(1, 1, Width - 3, Height - 3), 12),
              fond As New SolidBrush(Theme.FondCarte), bord As New Pen(Theme.Bordure)
            g.FillPath(fond, chemin)
            g.DrawPath(bord, chemin)
        End Using
        Using policeTitre As New Font("Segoe UI Semibold", 11.0F), pinceau As New SolidBrush(Theme.Texte)
            g.DrawString(Titre, policeTitre, pinceau, 16, 12)
        End Using
        SymbolesAkan.DessinerKente(g, New Rectangle(16, 36, 60, 4))

        Dim zone As New Rectangle(16, 50, Width - 32, Height - 64)
        If elements.Count = 0 OrElse elements.All(Function(el) el.Valeur = 0) Then
            Using police As New Font("Segoe UI", 10.0F, FontStyle.Italic), pinceau As New SolidBrush(Theme.TexteDiscret)
                Dim format As New StringFormat With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
                g.DrawString(MessageVide, police, pinceau, zone, format)
            End Using
            Return
        End If
        If zone.Width > 20 AndAlso zone.Height > 20 Then DessinerDonnees(g, zone)
    End Sub

    Protected MustOverride Sub DessinerDonnees(g As Graphics, zone As Rectangle)

End Class
