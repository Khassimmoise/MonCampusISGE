Imports System.Drawing.Printing

''' <summary>
''' Impressions avec PrintDocument + PrintPreviewDialog :
''' relevé de notes (F3.7) et emploi du temps (bonus F2.6).
''' Astuce : choisir l'imprimante « Microsoft Print to PDF » pour obtenir un PDF.
''' </summary>
Public Module Impression

    ' ------------------------------------------------------------------
    '  Relevé de notes
    ' ------------------------------------------------------------------

    Public Sub ApercuReleve(proprietaire As IWin32Window, bilans As List(Of BilanMatiere))
        Using doc As New PrintDocument(), apercu As New PrintPreviewDialog()
            doc.DocumentName = "Relevé de notes - MonCampus ISGE"
            AddHandler doc.PrintPage, Sub(sender, e) DessinerReleve(e, bilans)
            apercu.Document = doc
            apercu.Width = 900
            apercu.Height = 1000
            apercu.ShowDialog(proprietaire)
        End Using
    End Sub

    Private Sub DessinerReleve(e As PrintPageEventArgs, bilans As List(Of BilanMatiere))
        Dim g As Graphics = e.Graphics
        Dim marge As Rectangle = e.MarginBounds
        Dim y As Single = DessinerEntete(g, marge, "Relevé de notes personnel", SymboleAkan.MateMasie)

        Dim etudiant As Utilisateur = Session.UtilisateurConnecte
        Using police As New Font("Segoe UI", 10.0F), gras As New Font("Segoe UI", 10.0F, FontStyle.Bold)
            g.DrawString($"Étudiant : {etudiant.NomComplet}", gras, Brushes.Black, marge.Left, y)
            g.DrawString($"Filière : {etudiant.Filiere}    Niveau : {etudiant.Niveau}", police, Brushes.Black, marge.Left, y + 20)
            g.DrawString($"Édité le {Date.Now:dd/MM/yyyy à HH:mm}", police, Brushes.Black, marge.Left, y + 40)
            y += 75

            ' Tableau
            Dim colonnes As (Titre As String, Largeur As Single)() = {
                ("Matière", 0.34F), ("Coef.", 0.08F), ("Moy. devoirs", 0.14F), ("Examen", 0.12F), ("Moyenne", 0.12F), ("Statut", 0.2F)}
            Dim hauteurLigne As Single = 26
            Dim x As Single = marge.Left
            Using fondEntete As New SolidBrush(Theme.Noir), texteEntete As New SolidBrush(Theme.Dore)
                g.FillRectangle(fondEntete, marge.Left, y, marge.Width, hauteurLigne)
                For Each col In colonnes
                    g.DrawString(col.Titre, gras, texteEntete, x + 4, y + 4)
                    x += col.Largeur * marge.Width
                Next
            End Using
            y += hauteurLigne

            Dim numero As Integer = 0
            For Each b As BilanMatiere In bilans
                If numero Mod 2 = 1 Then
                    Using fond As New SolidBrush(Color.FromArgb(250, 245, 232))
                        g.FillRectangle(fond, marge.Left, y, marge.Width, hauteurLigne)
                    End Using
                End If
                Dim valeurs As String() = {b.Libelle, b.Coefficient.ToString(), b.DevoirsTexte, b.ExamenTexte, b.MoyenneTexte, b.Statut}
                x = marge.Left
                For i As Integer = 0 To colonnes.Length - 1
                    Dim pinceau As Brush = Brushes.Black
                    If i = 5 AndAlso b.Statut = BilanMatiere.STATUT_NON_VALIDEE Then pinceau = Brushes.Firebrick
                    g.DrawString(valeurs(i), police, pinceau, New RectangleF(x + 4, y + 4, colonnes(i).Largeur * marge.Width - 6, hauteurLigne))
                    x += colonnes(i).Largeur * marge.Width
                Next
                y += hauteurLigne
                numero += 1
            Next
            g.DrawLine(Pens.Gray, marge.Left, y, marge.Right, y)
            y += 20

            ' Synthèse
            Dim moyenne As Double? = CalculNotes.MoyenneGenerale(bilans)
            Using grand As New Font("Segoe UI", 13.0F, FontStyle.Bold)
                If moyenne.HasValue Then
                    g.DrawString($"Moyenne générale : {moyenne.Value:F2} / 20  -  Mention : {CalculNotes.Mention(moyenne.Value)}",
                                 grand, Brushes.Black, marge.Left, y)
                Else
                    g.DrawString("Aucune note enregistrée.", grand, Brushes.Black, marge.Left, y)
                End If
            End Using
            y += 34
            g.DrawString("Moyenne d'une matière = (1 - poids) × moyenne des devoirs + poids × examen. « Provisoire » : examen pas encore passé.",
                         New Font("Segoe UI", 8.0F, FontStyle.Italic), Brushes.DimGray, New RectangleF(marge.Left, y, marge.Width, 40))
        End Using
        DessinerPied(g, e.PageBounds, marge, SymboleAkan.MateMasie)
        e.HasMorePages = False
    End Sub

    ' ------------------------------------------------------------------
    '  Emploi du temps (bonus F2.6)
    ' ------------------------------------------------------------------

    Public Sub ApercuEmploiDuTemps(proprietaire As IWin32Window, listeCours As List(Of Cours))
        Using doc As New PrintDocument(), apercu As New PrintPreviewDialog()
            doc.DocumentName = "Emploi du temps - MonCampus ISGE"
            doc.DefaultPageSettings.Landscape = True
            AddHandler doc.PrintPage, Sub(sender, e) DessinerEmploiDuTemps(e, listeCours)
            apercu.Document = doc
            apercu.Width = 1100
            apercu.Height = 850
            apercu.ShowDialog(proprietaire)
        End Using
    End Sub

    Private Sub DessinerEmploiDuTemps(e As PrintPageEventArgs, listeCours As List(Of Cours))
        Dim g As Graphics = e.Graphics
        Dim marge As Rectangle = e.MarginBounds
        Dim y As Single = DessinerEntete(g, marge, "Emploi du temps de la semaine", SymboleAkan.Nkyinkyim)
        Dim largeurHeure As Single = 60
        Dim largeurJour As Single = (marge.Width - largeurHeure) / 6
        Dim nbCreneaux As Integer = 13   ' 07:00 → 20:00
        Dim hauteurCreneau As Single = (marge.Bottom - y - 50) / (nbCreneaux + 1)

        Using police As New Font("Segoe UI", 8.0F), gras As New Font("Segoe UI", 9.0F, FontStyle.Bold)
            For j As Integer = 1 To 6
                g.DrawString(Cours.NOMS_JOURS(j), gras, Brushes.Black, marge.Left + largeurHeure + (j - 1) * largeurJour + 4, y + 4)
            Next
            For h As Integer = 0 To nbCreneaux - 1
                Dim yLigne As Single = y + (h + 1) * hauteurCreneau
                g.DrawString($"{7 + h:00}:00", police, Brushes.Black, marge.Left, yLigne + 2)
                g.DrawLine(Pens.LightGray, marge.Left, yLigne, marge.Right, yLigne)
            Next
            For Each c As Cours In listeCours
                Dim debut As Double = HeureEnNombre(c.HeureDebut) - 7
                Dim fin As Double = HeureEnNombre(c.HeureFin) - 7
                Dim zone As New RectangleF(marge.Left + largeurHeure + (c.Jour - 1) * largeurJour + 2,
                                           CSng(y + (debut + 1) * hauteurCreneau + 1),
                                           largeurJour - 4, CSng((fin - debut) * hauteurCreneau - 2))
                Dim couleur As Color = ColorTranslator.FromHtml(c.CouleurMatiere)
                Using fond As New SolidBrush(couleur), texte As New SolidBrush(Theme.CouleurTexteSur(couleur))
                    g.FillRectangle(fond, zone)
                    g.DrawString($"{c.LibelleMatiere}{Environment.NewLine}{c.HeureDebut}-{c.HeureFin}{Environment.NewLine}{c.Salle}",
                                 police, texte, zone)
                End Using
            Next
        End Using
        DessinerPied(g, e.PageBounds, marge, SymboleAkan.Nkyinkyim)
        e.HasMorePages = False
    End Sub

    Private Function HeureEnNombre(heure As String) As Double
        Dim morceaux As String() = heure.Split(":"c)
        Return CInt(morceaux(0)) + CInt(morceaux(1)) / 60.0
    End Function

    ' ------------------------------------------------------------------
    '  En-tête et pied de page communs (bande Kente + symbole)
    ' ------------------------------------------------------------------

    Private Function DessinerEntete(g As Graphics, marge As Rectangle, titre As String, symbole As SymboleAkan) As Single
        SymbolesAkan.DessinerKente(g, New Rectangle(marge.Left, marge.Top, marge.Width, 10))
        SymbolesAkan.Dessiner(g, symbole, New RectangleF(marge.Right - 50, marge.Top + 18, 46, 46), Theme.Noir)
        Using policeApp As New Font("Segoe UI", 9.0F), policeTitre As New Font("Segoe UI", 18.0F, FontStyle.Bold)
            g.DrawString("ISGE-BF  •  MonCampus ISGE", policeApp, Brushes.DimGray, marge.Left, marge.Top + 18)
            g.DrawString(titre, policeTitre, Brushes.Black, marge.Left, marge.Top + 34)
        End Using
        Return marge.Top + 85
    End Function

    Private Sub DessinerPied(g As Graphics, page As Rectangle, marge As Rectangle, symbole As SymboleAkan)
        Dim y As Single = marge.Bottom + 10
        SymbolesAkan.DessinerKente(g, New Rectangle(marge.Left, CInt(y), marge.Width, 5))
        Using police As New Font("Segoe UI", 8.0F, FontStyle.Italic)
            g.DrawString($"Symbole {SymbolesAkan.Description(symbole)}", police, Brushes.DimGray, marge.Left, y + 8)
        End Using
    End Sub

End Module
