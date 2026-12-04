''' <summary>Graphique en anneau avec légende (ex. dépenses du mois par catégorie).</summary>
Public Class GraphiqueAnneau
    Inherits GraphiqueBase

    <DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)>
    Public Property TexteCentre As String = ""

    Protected Overrides Sub DessinerDonnees(g As Graphics, zone As Rectangle)
        Dim total As Double = elements.Sum(Function(el) Math.Max(0, el.Valeur))
        If total <= 0 Then Return
        Dim diametre As Integer = Math.Min(zone.Height, zone.Width \ 2) - 8
        If diametre < 40 Then Return
        Dim cercle As New Rectangle(zone.Left + 4, zone.Top + (zone.Height - diametre) \ 2, diametre, diametre)

        ' Les parts
        Dim angle As Single = -90
        For Each el As ElementGraphique In elements
            Dim balayage As Single = CSng(Math.Max(0, el.Valeur) / total * 360)
            Using pinceau As New SolidBrush(el.Couleur)
                g.FillPie(pinceau, cercle, angle, balayage)
            End Using
            angle += balayage
        Next
        ' Le trou de l'anneau
        Dim trou As Integer = CInt(diametre * 0.56)
        Dim centre As New Rectangle(cercle.Left + (diametre - trou) \ 2, cercle.Top + (diametre - trou) \ 2, trou, trou)
        Using fond As New SolidBrush(Theme.FondCarte)
            g.FillEllipse(fond, centre)
        End Using
        Using police As New Font("Segoe UI", 9.0F, FontStyle.Bold), pinceau As New SolidBrush(Theme.Texte)
            Dim format As New StringFormat With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
            Dim texte As String = If(TexteCentre <> "", TexteCentre, total.ToString(FormatValeur))
            g.DrawString(texte, police, pinceau, centre, format)
        End Using

        ' La légende
        Dim xLegende As Integer = cercle.Right + 18
        Dim hauteurLigne As Integer = Math.Max(16, Math.Min(24, zone.Height \ Math.Max(1, elements.Count)))
        Dim yLegende As Integer = zone.Top + Math.Max(0, (zone.Height - hauteurLigne * elements.Count) \ 2)
        Using police As New Font("Segoe UI", 9.0F), pinceauTexte As New SolidBrush(Theme.Texte)
            Dim format As New StringFormat With {.LineAlignment = StringAlignment.Center, .Trimming = StringTrimming.EllipsisCharacter,
                                                 .FormatFlags = StringFormatFlags.NoWrap}
            For Each el As ElementGraphique In elements
                Using pinceau As New SolidBrush(el.Couleur)
                    g.FillRectangle(pinceau, xLegende, yLegende + hauteurLigne \ 2 - 5, 10, 10)
                End Using
                Dim texte As String = $"{el.Libelle} : {el.Valeur.ToString(FormatValeur)} ({el.Valeur / total:P0})"
                g.DrawString(texte, police, pinceauTexte, New RectangleF(xLegende + 16, yLegende, zone.Right - xLegende - 16, hauteurLigne), format)
                yLegende += hauteurLigne
            Next
        End Using
    End Sub

End Class
