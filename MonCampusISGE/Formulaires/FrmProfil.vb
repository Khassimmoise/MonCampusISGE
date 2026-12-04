''' <summary>M0 — Profil (F0.5) : filière, niveau, budget ; changement du mot de passe (ancien exigé).</summary>
Public Class FrmProfil

    Private Sub FrmProfil_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim u As Utilisateur = Session.UtilisateurConnecte
        cboFiliere.Items.AddRange(Referentiels.FILIERES)
        cboNiveau.Items.AddRange(Referentiels.NIVEAUX)
        lblNomComplet.Text = u.NomComplet
        lblIdentifiant.Text = $"Identifiant : {u.Identifiant}   •   inscrit(e) le {u.DateCreation:dd/MM/yyyy}"
        cboFiliere.SelectedItem = u.Filiere
        If cboFiliere.SelectedIndex < 0 Then cboFiliere.SelectedIndex = 0
        cboNiveau.SelectedItem = u.Niveau
        If cboNiveau.SelectedIndex < 0 Then cboNiveau.SelectedIndex = 0
        nudBudget.Value = Math.Min(nudBudget.Maximum, u.BudgetMensuel)
    End Sub

    Private Sub btnEnregistrerProfil_Click(sender As Object, e As EventArgs) Handles btnEnregistrerProfil.Click
        Try
            Dim u As Utilisateur = Session.UtilisateurConnecte
            u.Filiere = cboFiliere.Text
            u.Niveau = cboNiveau.Text
            u.BudgetMensuel = CInt(nudBudget.Value)
            UtilisateurRepository.Modifier(u)
            MessageBox.Show("Profil enregistré.", "Mon profil", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            Journal.Signaler(ex, "Le profil n'a pas pu être enregistré.")
        End Try
    End Sub

    Private Sub btnChangerMdp_Click(sender As Object, e As EventArgs) Handles btnChangerMdp.Click
        errSaisie.Clear()
        Dim u As Utilisateur = Session.UtilisateurConnecte
        Dim ok As Boolean = True
        If Not Securite.VerifierMotDePasse(txtAncienMdp.Text, u.MotDePasseHache) Then
            errSaisie.SetError(txtAncienMdp, "Mot de passe actuel incorrect.") : ok = False
        End If
        If Not Securite.MotDePasseValide(txtNouveauMdp.Text) Then
            errSaisie.SetError(txtNouveauMdp, "8 caractères minimum, dont au moins un chiffre.") : ok = False
        End If
        If txtConfirmation.Text <> txtNouveauMdp.Text Then
            errSaisie.SetError(txtConfirmation, "La confirmation est différente.") : ok = False
        End If
        If Not ok Then Return

        Try
            Dim empreinte As String = Securite.Hacher(txtNouveauMdp.Text)
            UtilisateurRepository.ChangerMotDePasse(empreinte)
            u.MotDePasseHache = empreinte
            txtAncienMdp.Clear() : txtNouveauMdp.Clear() : txtConfirmation.Clear()
            MessageBox.Show("Mot de passe modifié.", "Mon profil", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            Journal.Signaler(ex, "Le mot de passe n'a pas pu être modifié.")
        End Try
    End Sub

    Private Sub btnFermer_Click(sender As Object, e As EventArgs) Handles btnFermer.Click
        Close()
    End Sub

End Class
