''' <summary>M7 — À propos (F7.3) : nom, version, binôme, année.</summary>
Public Class FrmAPropos

    ' >>> À COMPLÉTER par le binôme <<<
    Private Const MEMBRE_A As String = "NOM Prénom (Membre A - Données et logique)"
    Private Const MEMBRE_B As String = "NOM Prénom (Membre B - Interface et expérience)"
    Private Const ANNEE As String = "2026-2027"

    Private Sub FrmAPropos_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        picLogo.Image = SymbolesAkan.CreerImage(SymboleAkan.Adinkrahene, 160, Theme.Dore)
        Dim version As Version = Reflection.Assembly.GetExecutingAssembly().GetName().Version
        lblVersion.Text = $"Version {version.Major}.{version.Minor}.{version.Build}  •  .NET {Environment.Version.Major}  •  SQLite"
        lblBinome.Text = $"Réalisé par :{Environment.NewLine}{MEMBRE_A}  et  {MEMBRE_B}"
        lblEncadrement.Text = $"Projet de fin de module « Initiation à VB.NET » - IC3 - ISGE-BF{Environment.NewLine}" &
                              $"Enseignant : M. SAGA Soumaila  •  Année académique {ANNEE}"
        lblAkan.Text = "La décoration s'inspire des tissus Kente et des symboles Adinkra du peuple akan. " &
                       "Chaque module a son symbole : Eban (la clôture) protège la connexion, Mate Masie (la sagesse) " &
                       "veille sur les notes, Bese Saka (l'abondance) sur le budget, Nkonsonkonson (l'unité) sur l'annuaire."
    End Sub

    Private Sub lnkLexique_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lnkLexique.LinkClicked
        Using f As New FrmSymboles()
            f.ShowDialog(Me)
        End Using
    End Sub

    Private Sub btnFermer_Click(sender As Object, e As EventArgs) Handles btnFermer.Click
        Close()
    End Sub

End Class
