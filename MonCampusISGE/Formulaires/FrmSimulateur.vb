''' <summary>
''' M3 — Simulateur (F3.5) : quelle note viser à l'examen pour atteindre un objectif (RG3.6) ?
''' Bonus F3.8 : quelle moyenne aux examens restants pour une moyenne générale visée ?
''' </summary>
Public Class FrmSimulateur

    Private bilans As New List(Of BilanMatiere)

    ''' <summary>Matière à présélectionner (0 = la première).</summary>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property MatiereInitialeId As Integer

    Private ReadOnly Property BilanCourant As BilanMatiere
        Get
            Dim m = TryCast(cboMatiere.SelectedItem, Matiere)
            If m Is Nothing Then Return Nothing
            Return bilans.FirstOrDefault(Function(b) b.Matiere.Id = m.Id)
        End Get
    End Property

    Private Sub FrmSimulateur_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            bilans = CalculNotes.CalculerBilans(MatiereRepository.ListerTout(), NoteRepository.ListerToutes())
        Catch ex As Exception
            Journal.Signaler(ex, "Impossible de charger les notes.")
        End Try
        If bilans.Count = 0 Then
            grpMatiere.Enabled = False
            grpGeneral.Enabled = False
            lblResultat.Text = "Ajoutez d'abord vos matières."
            Return
        End If
        cboMatiere.Items.AddRange(bilans.Select(Function(b) b.Matiere).ToArray())
        Dim indice As Integer = bilans.FindIndex(Function(b) b.Matiere.Id = MatiereInitialeId)
        cboMatiere.SelectedIndex = Math.Max(0, indice)

        Dim moyenne As Double? = CalculNotes.MoyenneGenerale(bilans)
        lblMoyenneActuelle.Text = If(moyenne.HasValue,
            $"Moyenne générale actuelle : {moyenne.Value:F2} / 20 (matières notées uniquement)",
            "Aucune note pour l'instant.")
    End Sub

    Private Sub cboMatiere_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboMatiere.SelectedIndexChanged
        Dim b As BilanMatiere = BilanCourant
        If b Is Nothing Then Return
        lblInfoMatiere.Text = $"Moyenne des devoirs : {b.DevoirsTexte}   •   Poids de l'examen : {b.Matiere.PoidsExamen:P0}   •   Coef. {b.Coefficient}" &
                              Environment.NewLine &
                              If(b.NoteExamen.HasValue, $"Examen déjà noté : {b.ExamenTexte}", "Examen pas encore passé")
        lblResultat.Text = ""
        lblDetail.Text = ""
    End Sub

    Private Sub btnCalculer_Click(sender As Object, e As EventArgs) Handles btnCalculer.Click
        Dim b As BilanMatiere = BilanCourant
        If b Is Nothing Then Return
        Dim resultat As ResultatSimulation = CalculNotes.SimulerObjectif(b, CDbl(nudObjectif.Value))
        Select Case resultat.Etat
            Case EtatObjectif.Atteignable
                lblResultat.Text = $"{resultat.NoteNecessaire:F2} / 20 à l'examen"
                lblResultat.ForeColor = If(resultat.NoteNecessaire <= 14, Theme.Vert, Theme.Orange)
            Case EtatObjectif.DejaAssure
                lblResultat.Text = "Objectif déjà assuré"
                lblResultat.ForeColor = Theme.Vert
            Case EtatObjectif.Impossible
                lblResultat.Text = "Objectif impossible"
                lblResultat.ForeColor = Theme.Rouge
            Case Else
                lblResultat.Text = "Examen déjà noté"
                lblResultat.ForeColor = Theme.TexteDiscret
        End Select
        lblDetail.Text = resultat.Message
    End Sub

    Private Sub btnCalculerGeneral_Click(sender As Object, e As EventArgs) Handles btnCalculerGeneral.Click
        Dim resultat As ResultatSimulation = CalculNotes.SimulerObjectifGeneral(bilans, CDbl(nudObjectifGeneral.Value))
        lblResultatGeneral.Text = resultat.Message
        Select Case resultat.Etat
            Case EtatObjectif.Atteignable, EtatObjectif.DejaAssure : lblResultatGeneral.ForeColor = Theme.Vert
            Case EtatObjectif.Impossible : lblResultatGeneral.ForeColor = Theme.Rouge
            Case Else : lblResultatGeneral.ForeColor = Theme.Texte
        End Select
    End Sub

    Private Sub btnFermer_Click(sender As Object, e As EventArgs) Handles btnFermer.Click
        Close()
    End Sub

End Class
