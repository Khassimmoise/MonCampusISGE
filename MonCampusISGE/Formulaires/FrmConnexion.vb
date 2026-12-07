''' <summary>
''' M0 — Connexion (F0.3) : identifiant + mot de passe, 3 essais maximum.
''' Si la connexion réussit, l'utilisateur est mémorisé dans Session (F0.4)
''' et la fenêtre renvoie DialogResult.OK au programme principal.
''' </summary>
Public Class FrmConnexion

    Private Const NB_ESSAIS_MAX As Integer = 3
    Private tentatives As Integer = 0

    ''' <summary>L'écran de connexion garde sa taille (les autres fenêtres de saisie sont agrandissables).</summary>
    Protected Overrides ReadOnly Property PermettreAgrandissement As Boolean
        Get
            Return False
        End Get
    End Property

    Private Sub FrmConnexion_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        picLogo.Image = SymbolesAkan.CreerImage(SymboleAkan.Adinkrahene, 200, Theme.Dore)
        lblDemo.Text = $"Démonstration : {DonneesDemo.IDENTIFIANT_DEMO} / {DonneesDemo.MOT_DE_PASSE_DEMO}"
    End Sub

    Private Sub btnConnexion_Click(sender As Object, e As EventArgs) Handles btnConnexion.Click
        If String.IsNullOrWhiteSpace(txtIdentifiant.Text) OrElse txtMotDePasse.Text = "" Then
            lblMessage.Text = "Saisissez votre identifiant et votre mot de passe."
            Return
        End If

        Dim utilisateur As Utilisateur
        Try
            utilisateur = UtilisateurRepository.Authentifier(txtIdentifiant.Text, txtMotDePasse.Text)
        Catch ex As Exception
            Journal.Signaler(ex, "Impossible de vérifier vos identifiants.")
            Return
        End Try

        If utilisateur IsNot Nothing Then
            Session.Ouvrir(utilisateur)
            DialogResult = DialogResult.OK     ' ferme la fenêtre et prévient Programme.Main
            Return
        End If

        tentatives += 1
        If tentatives < NB_ESSAIS_MAX Then
            lblMessage.Text = $"Identifiant ou mot de passe incorrect. Il reste {NB_ESSAIS_MAX - tentatives} essai(s)."
            txtMotDePasse.Clear()
            txtMotDePasse.Focus()
        Else
            MessageBox.Show("Trop de tentatives. L'application va se fermer.", "Connexion",
                            MessageBoxButtons.OK, MessageBoxIcon.Stop)
            DialogResult = DialogResult.Abort
        End If
    End Sub

    Private Sub chkAfficherMdp_CheckedChanged(sender As Object, e As EventArgs) Handles chkAfficherMdp.CheckedChanged
        txtMotDePasse.UseSystemPasswordChar = Not chkAfficherMdp.Checked
    End Sub

    Private Sub lnkInscription_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lnkInscription.LinkClicked
        Using f As New FrmInscription()
            If f.ShowDialog(Me) = DialogResult.OK Then
                txtIdentifiant.Text = f.IdentifiantCree
                txtMotDePasse.Clear()
                lblMessage.ForeColor = Theme.Vert
                lblMessage.Text = "Compte créé : connectez-vous avec votre mot de passe."
                txtMotDePasse.Focus()
            End If
        End Using
    End Sub

    Private Sub Saisie_TextChanged(sender As Object, e As EventArgs) Handles txtIdentifiant.TextChanged, txtMotDePasse.TextChanged
        lblMessage.ForeColor = Color.Firebrick
        If tentatives = 0 Then lblMessage.Text = ""
    End Sub

End Class
