''' <summary>F4.5 : liste des tâches à rendre dans les 48 heures (affichée à la connexion).</summary>
Public Class FrmRappel

    ''' <summary>À appeler avant ShowDialog.</summary>
    Public Sub Remplir(taches As List(Of Tache))
        Dim enRetard As Integer = taches.Where(Function(t) t.EstEnRetard).Count()
        lblIntro.Text = $"{taches.Count} tâche(s) à rendre très bientôt" &
                        If(enRetard > 0, $", dont {enRetard} déjà en retard.", ".")
        lstRappels.Items.Clear()
        For Each t As Tache In taches.OrderBy(Function(x) x.DateLimite)
            Dim matiere As String = If(t.LibelleMatiere = "", "", $" [{t.LibelleMatiere}]")
            lstRappels.Items.Add($"{t.DateLimite:ddd dd/MM}  •  {t.Titre}{matiere}  •  {t.Statut}")
        Next
    End Sub

    Private Sub btnCompris_Click(sender As Object, e As EventArgs) Handles btnCompris.Click
        Close()
    End Sub

End Class
