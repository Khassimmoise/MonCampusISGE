''' <summary>
''' M0 — Inscription (F0.2) avec validation par ErrorProvider (RG0.1, RG0.2, RG0.5)
''' et indicateur de force du mot de passe (bonus F0.7).
''' </summary>
Public Class FrmInscription

    ''' <summary>Identifiant du compte créé, relu par FrmConnexion.</summary>
    Public ReadOnly Property IdentifiantCree As String
        Get
            Return txtIdentifiant.Text.Trim()
        End Get
    End Property

    Private Sub FrmInscription_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cboFiliere.Items.AddRange(Referentiels.FILIERES)
        cboNiveau.Items.AddRange(Referentiels.NIVEAUX)
        cboFiliere.SelectedIndex = 0
        cboNiveau.SelectedIndex = Array.IndexOf(Referentiels.NIVEAUX, "IC3")
    End Sub

    ''' <summary>Filtrage dès la frappe : lettres pour les noms, pas d'espace dans l'identifiant.</summary>
    Private Sub Noms_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtNom.KeyPress, txtPrenom.KeyPress
        Saisie.LettresSeulement(sender, e)
    End Sub

    Private Sub txtIdentifiant_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtIdentifiant.KeyPress
        Saisie.SansEspace(sender, e)
    End Sub

    Private Function FormulaireValide() As Boolean
        errSaisie.Clear()
        Dim ok As Boolean = True
        If String.IsNullOrWhiteSpace(txtNom.Text) Then
            errSaisie.SetError(txtNom, "Le nom est obligatoire.") : ok = False
        End If
        If String.IsNullOrWhiteSpace(txtPrenom.Text) Then
            errSaisie.SetError(txtPrenom, "Le prénom est obligatoire.") : ok = False
        End If
        If String.IsNullOrWhiteSpace(txtIdentifiant.Text) OrElse txtIdentifiant.Text.Trim().Contains(" ") Then
            errSaisie.SetError(txtIdentifiant, "Identifiant obligatoire, sans espace.") : ok = False
        ElseIf UtilisateurRepository.IdentifiantExiste(txtIdentifiant.Text) Then
            errSaisie.SetError(txtIdentifiant, "Cet identifiant existe déjà.") : ok = False     ' RG0.1
        End If
        If Not Securite.MotDePasseValide(txtMotDePasse.Text) Then
            errSaisie.SetError(txtMotDePasse, "8 caractères minimum, dont au moins un chiffre.") : ok = False   ' RG0.2
        End If
        If txtConfirmation.Text <> txtMotDePasse.Text Then
            errSaisie.SetError(txtConfirmation, "La confirmation est différente du mot de passe.") : ok = False
        End If
        Return ok
    End Function

    Private Sub btnCreer_Click(sender As Object, e As EventArgs) Handles btnCreer.Click
        Try
            If Not FormulaireValide() Then
                If errSaisie.GetError(txtIdentifiant) = "Cet identifiant existe déjà." Then
                    MessageBox.Show("Cet identifiant existe déjà. Choisissez-en un autre.", "Inscription",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If
                Return
            End If
            Dim nouveau As New Utilisateur With {
                .Nom = txtNom.Text, .Prenom = txtPrenom.Text,
                .Filiere = cboFiliere.Text, .Niveau = cboNiveau.Text,
                .Identifiant = txtIdentifiant.Text.Trim(),
                .MotDePasseHache = Securite.Hacher(txtMotDePasse.Text),    ' RG0.3 : jamais en clair
                .BudgetMensuel = CInt(nudBudget.Value)}
            UtilisateurRepository.Ajouter(nouveau)
            MessageBox.Show($"Bienvenue {nouveau.Prenom} ! Votre compte a été créé.", "Inscription",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
            DialogResult = DialogResult.OK
        Catch ex As ArgumentException
            MessageBox.Show(ex.Message, "Inscription", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Catch ex As Exception
            Journal.Signaler(ex, "Le compte n'a pas pu être créé.")
        End Try
    End Sub

    Private Sub btnAnnuler_Click(sender As Object, e As EventArgs) Handles btnAnnuler.Click
        DialogResult = DialogResult.Cancel
    End Sub

    Private Sub chkAfficherMdp_CheckedChanged(sender As Object, e As EventArgs) Handles chkAfficherMdp.CheckedChanged
        txtMotDePasse.UseSystemPasswordChar = Not chkAfficherMdp.Checked
        txtConfirmation.UseSystemPasswordChar = Not chkAfficherMdp.Checked
    End Sub

    ''' <summary>Bonus F0.7 : la barre et le texte de force suivent la frappe.</summary>
    Private Sub txtMotDePasse_TextChanged(sender As Object, e As EventArgs) Handles txtMotDePasse.TextChanged
        Dim force As Integer = Securite.ForceMotDePasse(txtMotDePasse.Text)
        prgForce.Value = force
        lblForce.Text = Securite.TexteForce(force)
        Select Case force
            Case 1 : lblForce.ForeColor = Theme.Rouge
            Case 2 : lblForce.ForeColor = Theme.Orange
            Case Else : lblForce.ForeColor = Theme.Vert
        End Select
    End Sub

End Class
