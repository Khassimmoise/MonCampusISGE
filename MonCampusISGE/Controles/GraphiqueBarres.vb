Imports System.ComponentModel

''' <summary>Graphique en barres horizontales (ex. moyennes par matière).</summary>
Public Class GraphiqueBarres
    Inherits GraphiqueBase

    ''' <summary>Valeur maximale de l'axe (ex. 20 pour des notes). 0 = automatique.</summary>
    <Category("MonCampus"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)>
    Public Property Maximum As Double = 0

    ''' <summary>Ligne de référence en pointillés (ex. 10 = moyenne de validation). 0 = aucune.</summary>
    <Category("MonCampus"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)>
    Public Property LigneReference As Double = 0

    Protected Overrides Sub DessinerDonnees(g As Graphics, zone As Rectangle)
        Dim max As Double = If(Maximum > 0, Maximum, elements.Max(Function(el) el.Valeur))
        If max <= 0 Then max = 1
        Dim largeurLibelle As Integer = Math.Min(170, zone.Width \ 3)
        Dim largeurValeur As Integer = 70
        Dim largeurBarres As Integer = zone.Width - largeurLibelle - largeurValeur
        Dim hauteurLigne As Single = Math.Min(30.0F, CSng(zone.Height) / elements.Count)
        Dim epaisseur As Single = hauteurLigne * 0.62F

        Using police As New Font("Segoe UI", 9.0F), pinceauTexte As New SolidBrush(Theme.Texte),
              fondBarre As New SolidBrush(Theme.LigneAlternee)
            Dim formatDroite As New StringFormat With {.Alignment = StringAlignment.Far, .LineAlignment = StringAlignment.Center,
                                                       .Trimming = StringTrimming.EllipsisCharacter, .FormatFlags = StringFormatFlags.NoWrap}
            Dim formatGauche As New StringFormat With {.LineAlignment = StringAlignment.Center}
            For i As Integer = 0 To elements.Count - 1
                Dim el As ElementGraphique = elements(i)
                Dim y As Single = zone.Top + i * hauteurLigne
                g.DrawString(el.Libelle, police, pinceauTexte, New RectangleF(zone.Left, y, largeurLibelle - 8, hauteurLigne), formatDroite)
                Dim xBarre As Single = zone.Left + largeurLibelle
                Dim yBarre As Single = y + (hauteurLigne - epaisseur) / 2
                g.FillRectangle(fondBarre, xBarre, yBarre, largeurBarres, epaisseur)
                Dim longueur As Single = CSng(Math.Max(0, Math.Min(el.Valeur, max)) / max * largeurBarres)
                Using pinceauBarre As New SolidBrush(el.Couleur)
                    g.FillRectangle(pinceauBarre, xBarre, yBarre, longueur, epaisseur)
                End Using
                g.DrawString(el.Valeur.ToString(FormatValeur), police, pinceauTexte,
                             New RectangleF(xBarre + largeurBarres + 6, y, largeurValeur, hauteurLigne), formatGauche)
            Next
        End Using

        If LigneReference > 0 AndAlso LigneReference <= max Then
            Dim xRef As Single = CSng(zone.Left + largeurLibelle + LigneReference / max * largeurBarres)
            Using crayon As New Pen(Theme.Rouge, 1.5F) With {.DashStyle = Drawing2D.DashStyle.Dash}
                g.DrawLine(crayon, xRef, zone.Top, xRef, zone.Top + elements.Count * hauteurLigne)
            End Using
        End If
    End Sub

End Class
