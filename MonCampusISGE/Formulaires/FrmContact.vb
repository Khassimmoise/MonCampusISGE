''' <summary>M6 — Saisie d'un contact (F6.1). Règles RG6.1 (nom, 8 chiffres, e-mail) et RG6.2 (pas de doublon).</summary>
Public Class FrmContact

    ''' <summary>Nothing = nouveau contact.</summary>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property ContactAModifier As Contact

    Private Sub FrmContact_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cboFiliere.Items.AddRange(Referentiels.FILIERES)
        If ContactAModifier Is Nothing Then
            TitreFenetre = "Nouveau contact"
            cboFiliere.Text = Session.UtilisateurConnecte.Filiere
        Else
            TitreFenetre = "Modifier le contact"
            txtNom.Text = ContactAModifier.Nom
            txtPrenom.Text = ContactAModifier.Prenom
            txtTelephone.Text = ContactAModifier.Telephone
            txtEmail.Text = ContactAModifier.Email
            cboFiliere.Text = ContactAModifier.Filiere
        End If
    End Sub

    ''' <summary>
    ''' Le téléphone est une ZoneNumerique (Controles\ZoneNumerique.vb) : chiffres seulement, au clavier ET au collage.
    ''' Ici on filtre aussi le nom et le prénom : pas de chiffres ni de symboles.
    ''' </summary>
    Private Sub Noms_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtNom.KeyPress, txtPrenom.KeyPress
        Saisie.LettresSeulement(sender, e)
    End Sub

    Private Function FormulaireValide() As Boolean
        errSaisie.Clear()
        Dim ok As Boolean = True
        Dim idExclu As Integer = If(ContactAModifier Is Nothing, 0, ContactAModifier.Id)
        If String.IsNullOrWhiteSpace(txtNom.Text) Then
            errSaisie.SetError(txtNom, "Le nom est obligatoire.") : ok = False
        End If
        If Not Saisie.EstTelephoneValide(txtTelephone.Text) Then
            errSaisie.SetError(txtTelephone, "8 chiffres attendus.") : ok = False
        ElseIf ContactRepository.TelephoneExiste(txtTelephone.Text, idExclu) Then
            errSaisie.SetError(txtTelephone, "Ce numéro est déjà dans votre annuaire.") : ok = False
        End If
        If txtEmail.Text.Trim() <> "" AndAlso Not Saisie.EstEmailValide(txtEmail.Text.Trim()) Then
            errSaisie.SetError(txtEmail, "E-mail invalide (il faut un « @ » et un « . »).") : ok = False
        End If
        Return ok
    End Function

    Private Sub btnEnregistrer_Click(sender As Object, e As EventArgs) Handles btnEnregistrer.Click
        Try
            If Not FormulaireValide() Then Return
            Dim c As New Contact With {
                .Nom = txtNom.Text, .Prenom = txtPrenom.Text.Trim(), .Telephone = txtTelephone.Text,
                .Email = txtEmail.Text, .Filiere = cboFiliere.Text.Trim()}
            If ContactAModifier Is Nothing Then
                ContactRepository.Ajouter(c)
            Else
                c.Id = ContactAModifier.Id
                ContactRepository.Modifier(c)
            End If
            DialogResult = DialogResult.OK
        Catch ex As ArgumentException
            MessageBox.Show(ex.Message, "Contact", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Catch ex As Exception
            Journal.Signaler(ex, "Le contact n'a pas pu être enregistré.")
        End Try
    End Sub

    Private Sub btnAnnuler_Click(sender As Object, e As EventArgs) Handles btnAnnuler.Click
        DialogResult = DialogResult.Cancel
    End Sub

End Class
