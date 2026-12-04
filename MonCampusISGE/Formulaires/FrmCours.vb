Imports System.Globalization

''' <summary>
''' M2 — Saisie d'un cours (F2.1) avec contrôle des horaires (RG2.1, RG2.3)
''' et du chevauchement (RG2.2). Enregistre lui-même et renvoie DialogResult.OK.
''' </summary>
Public Class FrmCours

    ''' <summary>Nothing = nouveau cours ; sinon le cours à modifier.</summary>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property CoursAModifier As Cours
    ''' <summary>Jour (1 à 6) et heure proposés pour un nouveau cours (0 = aucun).</summary>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property JourInitial As Integer
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property HeureInitiale As Integer

    Private Sub FrmCours_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim matieres As List(Of Matiere) = MatiereRepository.ListerTout()
        cboMatiere.Items.AddRange(matieres.ToArray())
        For jour As Integer = 1 To 6
            cboJour.Items.Add(Cours.NOMS_JOURS(jour))
        Next

        If CoursAModifier Is Nothing Then
            TitreFenetre = "Nouveau cours"
            cboJour.SelectedIndex = If(JourInitial >= 1, JourInitial - 1, 0)
            Dim heure As Integer = If(HeureInitiale >= 7 AndAlso HeureInitiale <= 18, HeureInitiale, 8)
            dtpDebut.Value = Date.Today.AddHours(heure)
            dtpFin.Value = Date.Today.AddHours(heure + 2)
            If matieres.Count > 0 Then cboMatiere.SelectedIndex = 0
        Else
            TitreFenetre = "Modifier le cours"
            cboMatiere.SelectedIndex = matieres.FindIndex(Function(m) m.Id = CoursAModifier.MatiereId)
            cboJour.SelectedIndex = CoursAModifier.Jour - 1
            dtpDebut.Value = Date.Today.Add(TimeSpan.ParseExact(CoursAModifier.HeureDebut, "hh\:mm", CultureInfo.InvariantCulture))
            dtpFin.Value = Date.Today.Add(TimeSpan.ParseExact(CoursAModifier.HeureFin, "hh\:mm", CultureInfo.InvariantCulture))
            txtSalle.Text = CoursAModifier.Salle
        End If

        If matieres.Count = 0 Then
            btnEnregistrer.Enabled = False
            errSaisie.SetError(cboMatiere, "Ajoutez d'abord vos matières (menu Études > Matières).")
        End If
    End Sub

    Private Sub btnEnregistrer_Click(sender As Object, e As EventArgs) Handles btnEnregistrer.Click
        errSaisie.Clear()
        Dim matiere = TryCast(cboMatiere.SelectedItem, Matiere)
        If matiere Is Nothing Then
            errSaisie.SetError(cboMatiere, "Choisissez une matière.")
            Return
        End If

        Dim c As New Cours With {
            .MatiereId = matiere.Id,
            .Jour = cboJour.SelectedIndex + 1,
            .HeureDebut = dtpDebut.Value.ToString("HH:mm", CultureInfo.InvariantCulture),    ' RG2.3 : texte « HH:mm »
            .HeureFin = dtpFin.Value.ToString("HH:mm", CultureInfo.InvariantCulture),
            .Salle = txtSalle.Text.Trim()}
        If CoursAModifier IsNot Nothing Then c.Id = CoursAModifier.Id

        ' RG2.1
        If Not c.HorairesValides() Then
            errSaisie.SetError(dtpFin, "La fin doit être après le début, entre 07:00 et 20:00.")
            Return
        End If

        Try
            ' RG2.2 : aucun chevauchement avec un autre cours du même jour
            Dim conflit As String = CoursRepository.TrouverChevauchement(c.Jour, c.HeureDebut, c.HeureFin, c.Id)
            If conflit IsNot Nothing Then
                MessageBox.Show($"Ce créneau chevauche le cours de {conflit}.", "Chevauchement",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If
            If CoursAModifier Is Nothing Then
                CoursRepository.Ajouter(c)
            Else
                CoursRepository.Modifier(c)
            End If
            DialogResult = DialogResult.OK
        Catch ex As Exception
            Journal.Signaler(ex, "Le cours n'a pas pu être enregistré.")
        End Try
    End Sub

    Private Sub btnAnnuler_Click(sender As Object, e As EventArgs) Handles btnAnnuler.Click
        DialogResult = DialogResult.Cancel
    End Sub

End Class
