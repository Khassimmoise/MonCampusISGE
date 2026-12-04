Imports System.Drawing.Drawing2D

''' <summary>
''' Les symboles Adinkra du peuple akan (Ghana, Côte d'Ivoire) utilisés comme décoration.
''' Chaque module de l'application a son symbole, choisi pour sa signification.
''' Les dessins sont des versions stylisées, tracées avec GDI+ (aucune image externe).
''' </summary>
Public Enum SymboleAkan
    Adinkrahene       ' Accueil
    Eban              ' Connexion / sécurité
    Akoma             ' Profil
    Nsoromma          ' Inscription
    MateMasie         ' Matières et notes
    Aya               ' Simulateur
    Nkyinkyim         ' Emploi du temps
    DameDame          ' Devoirs et examens
    BeseSaka          ' Budget
    Nkonsonkonson     ' Annuaire
    Sankofa           ' Sauvegarde
    OsramNeNsoromma   ' À propos
End Enum

Public Module SymbolesAkan

    ''' <summary>Nom akan, traduction et signification (affichés dans le bandeau et le lexique).</summary>
    Public Function Nom(symbole As SymboleAkan) As String
        Select Case symbole
            Case SymboleAkan.Adinkrahene : Return "Adinkrahene"
            Case SymboleAkan.Eban : Return "Eban"
            Case SymboleAkan.Akoma : Return "Akoma"
            Case SymboleAkan.Nsoromma : Return "Nsoromma"
            Case SymboleAkan.MateMasie : Return "Mate Masie"
            Case SymboleAkan.Aya : Return "Aya"
            Case SymboleAkan.Nkyinkyim : Return "Nkyinkyim"
            Case SymboleAkan.DameDame : Return "Dame-Dame"
            Case SymboleAkan.BeseSaka : Return "Bese Saka"
            Case SymboleAkan.Nkonsonkonson : Return "Nkonsonkonson"
            Case SymboleAkan.Sankofa : Return "Sankofa"
            Case SymboleAkan.OsramNeNsoromma : Return "Osram ne Nsoromma"
            Case Else : Return symbole.ToString()
        End Select
    End Function

    Public Function Traduction(symbole As SymboleAkan) As String
        Select Case symbole
            Case SymboleAkan.Adinkrahene : Return "le roi des symboles Adinkra"
            Case SymboleAkan.Eban : Return "la clôture"
            Case SymboleAkan.Akoma : Return "le cœur"
            Case SymboleAkan.Nsoromma : Return "l'enfant des cieux (l'étoile)"
            Case SymboleAkan.MateMasie : Return "ce que j'entends, je le garde"
            Case SymboleAkan.Aya : Return "la fougère"
            Case SymboleAkan.Nkyinkyim : Return "les torsades"
            Case SymboleAkan.DameDame : Return "le jeu de dames"
            Case SymboleAkan.BeseSaka : Return "le sac de noix de cola"
            Case SymboleAkan.Nkonsonkonson : Return "les maillons de la chaîne"
            Case SymboleAkan.Sankofa : Return "retourne et va le chercher"
            Case SymboleAkan.OsramNeNsoromma : Return "la lune et l'étoile"
            Case Else : Return ""
        End Select
    End Function

    Public Function Signification(symbole As SymboleAkan) As String
        Select Case symbole
            Case SymboleAkan.Adinkrahene : Return "Grandeur, charisme et leadership"
            Case SymboleAkan.Eban : Return "Sécurité, protection du foyer"
            Case SymboleAkan.Akoma : Return "Patience et tolérance"
            Case SymboleAkan.Nsoromma : Return "Protection, confiance, guide"
            Case SymboleAkan.MateMasie : Return "Sagesse, connaissance et prudence"
            Case SymboleAkan.Aya : Return "Endurance et persévérance"
            Case SymboleAkan.Nkyinkyim : Return "Initiative, dynamisme, adaptabilité"
            Case SymboleAkan.DameDame : Return "Intelligence et stratégie"
            Case SymboleAkan.BeseSaka : Return "Abondance et prospérité"
            Case SymboleAkan.Nkonsonkonson : Return "Unité et relations humaines"
            Case SymboleAkan.Sankofa : Return "Apprendre du passé, ne rien perdre"
            Case SymboleAkan.OsramNeNsoromma : Return "Fidélité, harmonie, amour"
            Case Else : Return ""
        End Select
    End Function

    Public Function Description(symbole As SymboleAkan) As String
        Return $"{Nom(symbole)} : « {Traduction(symbole)} » - {Signification(symbole)}"
    End Function

    ''' <summary>Crée une image (icône de menu, logo…) contenant le symbole.</summary>
    Public Function CreerImage(symbole As SymboleAkan, taille As Integer, couleur As Color) As Bitmap
        Dim image As New Bitmap(taille, taille)
        Using g As Graphics = Graphics.FromImage(image)
            g.SmoothingMode = SmoothingMode.AntiAlias
            Dessiner(g, symbole, New RectangleF(0, 0, taille, taille), couleur)
        End Using
        Return image
    End Function

    ''' <summary>
    ''' Dessine le symbole dans le rectangle donné. Les coordonnées sont pensées dans un
    ''' carré de 100 × 100 : on « zoome » ce carré pour qu'il remplisse le rectangle.
    ''' </summary>
    Public Sub Dessiner(g As Graphics, symbole As SymboleAkan, zone As RectangleF, couleur As Color)
        If zone.Width <= 0 OrElse zone.Height <= 0 Then Return
        Dim cote As Single = Math.Min(zone.Width, zone.Height)
        Dim etat As GraphicsState = g.Save()
        Try
            g.SmoothingMode = SmoothingMode.AntiAlias
            g.TranslateTransform(zone.X + (zone.Width - cote) / 2, zone.Y + (zone.Height - cote) / 2)
            g.ScaleTransform(cote / 100.0F, cote / 100.0F)
            Using crayon As New Pen(couleur, 7.0F), pinceau As New SolidBrush(couleur)
                crayon.StartCap = LineCap.Round
                crayon.EndCap = LineCap.Round
                crayon.LineJoin = LineJoin.Round
                Select Case symbole
                    Case SymboleAkan.Adinkrahene : DessinerAdinkrahene(g, crayon)
                    Case SymboleAkan.Eban : DessinerEban(g, crayon)
                    Case SymboleAkan.Akoma : g.FillPath(pinceau, CheminCoeur(10))
                    Case SymboleAkan.Nsoromma : DessinerNsoromma(g, pinceau)
                    Case SymboleAkan.MateMasie : DessinerMateMasie(g, crayon, pinceau)
                    Case SymboleAkan.Aya : DessinerAya(g, crayon)
                    Case SymboleAkan.Nkyinkyim : DessinerNkyinkyim(g, crayon)
                    Case SymboleAkan.DameDame : DessinerDameDame(g, crayon, pinceau)
                    Case SymboleAkan.BeseSaka : DessinerBeseSaka(g, pinceau)
                    Case SymboleAkan.Nkonsonkonson : DessinerNkonsonkonson(g, crayon)
                    Case SymboleAkan.Sankofa : DessinerSankofa(g, crayon)
                    Case SymboleAkan.OsramNeNsoromma : DessinerOsramNeNsoromma(g, pinceau)
                End Select
            End Using
        Finally
            g.Restore(etat)
        End Try
    End Sub

    ' ---------------------------------------------------------------
    '  Un sous-programme par symbole (repère : carré 100 × 100)
    ' ---------------------------------------------------------------

    Private Sub DessinerAdinkrahene(g As Graphics, crayon As Pen)
        ' Trois cercles concentriques
        For Each rayon As Single In {44.0F, 29.0F, 14.0F}
            g.DrawEllipse(crayon, 50 - rayon, 50 - rayon, rayon * 2, rayon * 2)
        Next
    End Sub

    Private Sub DessinerEban(g As Graphics, crayon As Pen)
        ' Une clôture (carré extérieur) protégeant la maison (carré intérieur)
        g.DrawRectangle(crayon, 8, 8, 84, 84)
        g.DrawRectangle(crayon, 32, 32, 36, 36)
        g.DrawLine(crayon, 50, 8, 50, 32)
        g.DrawLine(crayon, 50, 68, 50, 92)
        g.DrawLine(crayon, 8, 50, 32, 50)
        g.DrawLine(crayon, 68, 50, 92, 50)
    End Sub

    Private Function CheminCoeur(marge As Single) As GraphicsPath
        Dim chemin As New GraphicsPath()
        Dim h As Single = 100 - marge * 2
        Dim f As Func(Of Single, Single) = Function(v) marge + v * h / 100
        chemin.AddBezier(f(50), f(95), f(20), f(72), f(0), f(50), f(4), f(26))
        chemin.AddBezier(f(4), f(26), f(10), f(4), f(42), f(0), f(50), f(22))
        chemin.AddBezier(f(50), f(22), f(58), f(0), f(90), f(4), f(96), f(26))
        chemin.AddBezier(f(96), f(26), f(100), f(50), f(80), f(72), f(50), f(95))
        chemin.CloseFigure()
        Return chemin
    End Function

    Private Function CheminEtoile(cx As Single, cy As Single, rayonExt As Single, rayonInt As Single, branches As Integer) As GraphicsPath
        Dim points As New List(Of PointF)
        For i As Integer = 0 To branches * 2 - 1
            Dim rayon As Single = If(i Mod 2 = 0, rayonExt, rayonInt)
            Dim angle As Double = Math.PI * i / branches - Math.PI / 2
            points.Add(New PointF(cx + CSng(rayon * Math.Cos(angle)), cy + CSng(rayon * Math.Sin(angle))))
        Next
        Dim chemin As New GraphicsPath(FillMode.Alternate)
        chemin.AddPolygon(points.ToArray())
        Return chemin
    End Function

    Private Sub DessinerNsoromma(g As Graphics, pinceau As Brush)
        ' Étoile à 8 branches percée d'un cercle
        Using chemin As GraphicsPath = CheminEtoile(50, 50, 47, 22, 8)
            chemin.AddEllipse(38, 38, 24, 24)
            g.FillPath(pinceau, chemin)
        End Using
    End Sub

    Private Sub DessinerMateMasie(g As Graphics, crayon As Pen, pinceau As Brush)
        ' Quatre « oreilles » liées : ce que l'on entend, on le garde
        For Each centre As PointF In {New PointF(28, 28), New PointF(72, 28), New PointF(28, 72), New PointF(72, 72)}
            g.DrawEllipse(crayon, centre.X - 18, centre.Y - 18, 36, 36)
            g.FillEllipse(pinceau, centre.X - 6, centre.Y - 6, 12, 12)
        Next
        g.FillPolygon(pinceau, {New PointF(50, 40), New PointF(60, 50), New PointF(50, 60), New PointF(40, 50)})
    End Sub

    Private Sub DessinerAya(g As Graphics, crayon As Pen)
        ' La fougère : une tige et des feuilles qui montent
        g.DrawLine(crayon, 50, 6, 50, 94)
        For i As Integer = 0 To 4
            Dim y As Single = 14 + i * 16
            Dim largeur As Single = 34 - i * 3
            g.DrawLine(crayon, 50, y + 12, 50 - largeur, y)
            g.DrawLine(crayon, 50, y + 12, 50 + largeur, y)
        Next
    End Sub

    Private Sub DessinerNkyinkyim(g As Graphics, crayon As Pen)
        ' Le chemin sinueux de la vie
        Using epais As New Pen(crayon.Color, 11.0F)
            epais.LineJoin = LineJoin.Round
            epais.StartCap = LineCap.Round
            epais.EndCap = LineCap.Round
            g.DrawLines(epais, {New PointF(30, 6), New PointF(70, 23), New PointF(30, 40), New PointF(70, 57),
                                New PointF(30, 74), New PointF(70, 94)})
        End Using
        g.DrawLine(crayon, 12, 6, 12, 94)
        g.DrawLine(crayon, 88, 6, 88, 94)
    End Sub

    Private Sub DessinerDameDame(g As Graphics, crayon As Pen, pinceau As Brush)
        ' Damier : intelligence et stratégie
        For ligne As Integer = 0 To 3
            For colonne As Integer = 0 To 3
                If (ligne + colonne) Mod 2 = 0 Then g.FillRectangle(pinceau, 10 + colonne * 20, 10 + ligne * 20, 20, 20)
            Next
        Next
        g.DrawRectangle(crayon, 6, 6, 88, 88)
    End Sub

    Private Sub DessinerBeseSaka(g As Graphics, pinceau As Brush)
        ' Noix de cola autour d'un centre : abondance
        g.FillEllipse(pinceau, 37, 2, 26, 34)
        g.FillEllipse(pinceau, 37, 64, 26, 34)
        g.FillEllipse(pinceau, 2, 37, 34, 26)
        g.FillEllipse(pinceau, 64, 37, 34, 26)
        g.FillPolygon(pinceau, {New PointF(50, 36), New PointF(64, 50), New PointF(50, 64), New PointF(36, 50)})
    End Sub

    Private Sub DessinerNkonsonkonson(g As Graphics, crayon As Pen)
        ' Maillons d'une chaîne : unité
        g.DrawEllipse(crayon, 4, 30, 40, 40)
        g.DrawEllipse(crayon, 30, 38, 40, 24)
        g.DrawEllipse(crayon, 56, 30, 40, 40)
    End Sub

    Private Sub DessinerSankofa(g As Graphics, crayon As Pen)
        ' Forme du cœur avec spirales : revenir chercher ce que l'on a laissé
        Using coeur As GraphicsPath = CheminCoeur(8)
            g.DrawPath(crayon, coeur)
        End Using
        g.DrawBezier(crayon, 50, 28, 50, 50, 26, 52, 28, 38)
        g.DrawBezier(crayon, 50, 28, 50, 50, 74, 52, 72, 38)
        g.DrawLine(crayon, 50, 60, 50, 76)
    End Sub

    Private Sub DessinerOsramNeNsoromma(g As Graphics, pinceau As Brush)
        ' Un croissant de lune et une étoile
        Using lune As New GraphicsPath(), ombre As New GraphicsPath()
            lune.AddEllipse(6, 10, 72, 72)
            ombre.AddEllipse(26, 2, 72, 72)
            Using region As New Region(lune)
                region.Exclude(ombre)
                g.FillRegion(pinceau, region)
            End Using
        End Using
        Using etoile As GraphicsPath = CheminEtoile(72, 66, 20, 8, 5)
            g.FillPath(pinceau, etoile)
        End Using
    End Sub

    ' ---------------------------------------------------------------
    '  Le motif Kente (tissu tissé akan) pour les bandeaux
    ' ---------------------------------------------------------------

    ''' <summary>Dessine une bande de motif Kente : blocs or, vert, rouge et noir avec des rayures.</summary>
    Public Sub DessinerKente(g As Graphics, zone As Rectangle)
        If zone.Width <= 0 OrElse zone.Height <= 0 Then Return
        Dim couleurs As Color() = {Theme.Dore, Theme.Vert, Theme.Rouge, Theme.Noir}
        Dim largeurBloc As Integer = 28
        Dim indice As Integer = 0
        For x As Integer = zone.Left To zone.Right Step largeurBloc
            Dim fond As Color = couleurs(indice Mod couleurs.Length)
            Dim rayure As Color = If(fond = Theme.Dore, Theme.Noir, Theme.Dore)
            Using pinceauFond As New SolidBrush(fond), pinceauRayure As New SolidBrush(rayure)
                g.FillRectangle(pinceauFond, x, zone.Top, largeurBloc, zone.Height)
                ' deux fines rayures verticales
                g.FillRectangle(pinceauRayure, x + 6, zone.Top, 3, zone.Height)
                g.FillRectangle(pinceauRayure, x + largeurBloc - 9, zone.Top, 3, zone.Height)
                ' petit damier au centre si la bande est assez haute
                If zone.Height >= 8 Then
                    Dim cote As Integer = Math.Max(2, zone.Height \ 4)
                    For y As Integer = zone.Top + cote To zone.Bottom - cote * 2 Step cote * 2
                        g.FillRectangle(pinceauRayure, x + largeurBloc \ 2 - cote \ 2, y, cote, cote)
                    Next
                End If
            End Using
            indice += 1
        Next
    End Sub

End Module
