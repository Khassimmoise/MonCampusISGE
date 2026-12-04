''' <summary>Lexique des symboles Adinkra utilisés dans l'application (originalité / bonus).</summary>
Public Class FrmSymboles

    Private Sub FrmSymboles_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        For Each symbole As SymboleAkan In [Enum].GetValues(GetType(SymboleAkan))
            flpSymboles.Controls.Add(CreerFiche(symbole))
        Next
    End Sub

    ''' <summary>Une « fiche » : le symbole dessiné, son nom, sa traduction, sa signification et son module.</summary>
    Private Function CreerFiche(symbole As SymboleAkan) As Panel
        Dim fiche As New Panel With {.Size = New Size(405, 104), .Margin = New Padding(6), .BackColor = Theme.FondCarte, .Tag = "garder"}
        Dim dessin As New SymboleAdinkra With {.Symbole = symbole, .Location = New Point(10, 12), .Size = New Size(78, 78),
                                               .CouleurSymbole = If(Theme.Sombre, Theme.Dore, Theme.Noir)}
        Dim lblNom As New Label With {.Text = SymbolesAkan.Nom(symbole), .Location = New Point(100, 8), .AutoSize = True,
                                      .Font = New Font("Segoe UI Semibold", 12.0F), .ForeColor = Theme.Texte}
        Dim lblTraduction As New Label With {.Text = $"« {SymbolesAkan.Traduction(symbole)} »", .Location = New Point(102, 34),
                                             .Size = New Size(295, 20), .Font = New Font("Segoe UI", 9.0F, FontStyle.Italic),
                                             .ForeColor = Theme.TexteDiscret}
        Dim lblSens As New Label With {.Text = SymbolesAkan.Signification(symbole), .Location = New Point(102, 54),
                                       .Size = New Size(295, 20), .ForeColor = Theme.Texte}
        Dim lblModule As New Label With {.Text = $"Dans MonCampus : {ModuleDe(symbole)}", .Location = New Point(102, 76),
                                         .Size = New Size(295, 20), .Font = New Font("Segoe UI", 8.5F, FontStyle.Bold),
                                         .ForeColor = If(Theme.Sombre, Theme.Dore, Theme.VertFonce)}
        fiche.Controls.AddRange({dessin, lblNom, lblTraduction, lblSens, lblModule})
        Return fiche
    End Function

    Private Function ModuleDe(symbole As SymboleAkan) As String
        Select Case symbole
            Case SymboleAkan.Adinkrahene : Return "tableau de bord, logo"
            Case SymboleAkan.Eban : Return "connexion et sécurité"
            Case SymboleAkan.Akoma : Return "profil"
            Case SymboleAkan.Nsoromma : Return "inscription, rappels"
            Case SymboleAkan.MateMasie : Return "matières et notes"
            Case SymboleAkan.Aya : Return "simulateur d'objectif"
            Case SymboleAkan.Nkyinkyim : Return "emploi du temps"
            Case SymboleAkan.DameDame : Return "devoirs et examens"
            Case SymboleAkan.BeseSaka : Return "budget"
            Case SymboleAkan.Nkonsonkonson : Return "annuaire de la promotion"
            Case SymboleAkan.Sankofa : Return "sauvegarde, actualiser"
            Case SymboleAkan.OsramNeNsoromma : Return "à propos (le binôme)"
            Case Else : Return "-"
        End Select
    End Function

    Private Sub btnFermer_Click(sender As Object, e As EventArgs) Handles btnFermer.Click
        Close()
    End Sub

End Class
