''' <summary>
''' Tous les calculs de notes (RG3.3 à RG3.6). Aucun accès à la base ici :
''' on reçoit des listes, on renvoie des résultats. C'est ce qui rend ces calculs faciles à tester.
''' </summary>
Public Module CalculNotes

    ' Moyenne d'une matière (RG3.3) ; renvoie Nothing s'il n'y a aucune note
    Public Function MoyenneMatiere(devoirs As List(Of Double), examen As Double?, poidsExamen As Double) As Double?
        If devoirs.Count = 0 AndAlso Not examen.HasValue Then Return Nothing
        If Not examen.HasValue Then Return devoirs.Average()      ' moyenne provisoire
        If devoirs.Count = 0 Then Return examen.Value
        Return (1 - poidsExamen) * devoirs.Average() + poidsExamen * examen.Value
    End Function

    ' Note nécessaire à l'examen pour atteindre l'objectif (RG3.6)
    Public Function NoteNecessaireExamen(moyenneDevoirs As Double, objectif As Double, poidsExamen As Double) As Double
        If poidsExamen <= 0 Then Throw New ArgumentException("Le poids de l'examen doit être supérieur à 0.")
        Return (objectif - (1 - poidsExamen) * moyenneDevoirs) / poidsExamen
    End Function

    ' Mention (RG3.5)
    Public Function Mention(moyenne As Double) As String
        Select Case moyenne
            Case Is >= 16 : Return "Très bien"
            Case Is >= 14 : Return "Bien"
            Case Is >= 12 : Return "Assez bien"
            Case Is >= 10 : Return "Passable"
            Case Else : Return "Insuffisant"
        End Select
    End Function

    ''' <summary>Construit le bilan (devoirs, examen, moyenne) de chaque matière.</summary>
    Public Function CalculerBilans(matieres As List(Of Matiere), notes As List(Of Note)) As List(Of BilanMatiere)
        Dim bilans As New List(Of BilanMatiere)
        For Each m As Matiere In matieres
            Dim bilan As New BilanMatiere(m)
            Dim notesMatiere = notes.Where(Function(n) n.MatiereId = m.Id).ToList()
            bilan.NotesDevoirs = notesMatiere.Where(Function(n) Not n.EstExamen).Select(Function(n) n.Valeur).ToList()
            Dim examen As Note = notesMatiere.FirstOrDefault(Function(n) n.EstExamen)
            If examen IsNot Nothing Then bilan.NoteExamen = examen.Valeur
            bilan.Moyenne = MoyenneMatiere(bilan.NotesDevoirs, bilan.NoteExamen, m.PoidsExamen)
            bilans.Add(bilan)
        Next
        Return bilans
    End Function

    ''' <summary>
    ''' RG3.4 : Σ (moyenne × coefficient) ÷ Σ coefficients, uniquement sur les matières notées.
    ''' Renvoie Nothing si aucune matière n'a de note.
    ''' </summary>
    Public Function MoyenneGenerale(bilans As List(Of BilanMatiere)) As Double?
        Dim notees = bilans.Where(Function(b) b.ANotes).ToList()
        If notees.Count = 0 Then Return Nothing
        Dim sommeCoef As Integer = notees.Sum(Function(b) b.Coefficient)
        Return notees.Sum(Function(b) b.Moyenne.Value * b.Coefficient) / sommeCoef
    End Function

    ''' <summary>Simulateur d'une matière (F3.5).</summary>
    Public Function SimulerObjectif(bilan As BilanMatiere, objectif As Double) As ResultatSimulation
        Dim resultat As New ResultatSimulation()
        Dim poids As Double = bilan.Matiere.PoidsExamen

        If bilan.NoteExamen.HasValue Then
            resultat.Etat = EtatObjectif.ExamenDejaNote
            resultat.MeilleureMoyenne = bilan.Moyenne.GetValueOrDefault()
            resultat.Message = $"L'examen est déjà noté : la moyenne définitive est {resultat.MeilleureMoyenne:F2}."
            Return resultat
        End If

        If poids <= 0 Then
            resultat.Etat = If(bilan.MoyenneDevoirs.GetValueOrDefault() >= objectif, EtatObjectif.DejaAssure, EtatObjectif.Impossible)
            resultat.MeilleureMoyenne = bilan.MoyenneDevoirs.GetValueOrDefault()
            resultat.Message = "L'examen ne compte pas dans cette matière (poids 0 %) : seuls les devoirs comptent."
            Return resultat
        End If

        ' Sans devoir, l'examen fait toute la moyenne.
        Dim moyenneDevoirs As Double = bilan.MoyenneDevoirs.GetValueOrDefault()
        Dim poidsEffectif As Double = If(bilan.MoyenneDevoirs.HasValue, poids, 1.0)
        Dim note As Double = NoteNecessaireExamen(moyenneDevoirs, objectif, poidsEffectif)
        resultat.NoteNecessaire = note
        resultat.MeilleureMoyenne = (1 - poidsEffectif) * moyenneDevoirs + poidsEffectif * 20

        If note <= 0 Then
            resultat.Etat = EtatObjectif.DejaAssure
            resultat.Message = "Objectif déjà assuré, même avec 0 à l'examen."
        ElseIf note > 20 Then
            resultat.Etat = EtatObjectif.Impossible
            resultat.Message = $"Objectif impossible : il faudrait {note:F2} à l'examen. " &
                               $"Meilleure moyenne atteignable (20 à l'examen) : {resultat.MeilleureMoyenne:F2}."
        Else
            resultat.Etat = EtatObjectif.Atteignable
            resultat.Message = $"Il vous faut au moins {note:F2} / 20 à l'examen."
        End If
        Return resultat
    End Function

    ''' <summary>
    ''' Bonus F3.8 : note moyenne à obtenir à TOUS les examens restants pour atteindre
    ''' une moyenne générale donnée. On résout une équation du 1er degré :
    ''' Σ c × (a + b × x) = objectif × Σ c   →   x = (objectif × Σc − Σ c×a) ÷ Σ c×b
    ''' </summary>
    Public Function SimulerObjectifGeneral(bilans As List(Of BilanMatiere), objectif As Double) As ResultatSimulation
        Dim resultat As New ResultatSimulation()
        Dim sommeCoef, sommeA, sommeB As Double
        For Each b As BilanMatiere In bilans
            Dim a, coefX As Double
            Dim p As Double = b.Matiere.PoidsExamen
            If b.NoteExamen.HasValue Then
                a = b.Moyenne.GetValueOrDefault() : coefX = 0           ' moyenne définitive
            ElseIf b.MoyenneDevoirs.HasValue Then
                a = (1 - p) * b.MoyenneDevoirs.Value : coefX = p         ' examen à venir
            Else
                a = 0 : coefX = 1                                        ' rien encore : l'examen fera tout
            End If
            sommeCoef += b.Coefficient
            sommeA += b.Coefficient * a
            sommeB += b.Coefficient * coefX
        Next

        If sommeCoef = 0 Then
            resultat.Etat = EtatObjectif.Impossible
            resultat.Message = "Ajoutez d'abord vos matières."
            Return resultat
        End If
        If sommeB = 0 Then
            resultat.Etat = EtatObjectif.ExamenDejaNote
            resultat.MeilleureMoyenne = sommeA / sommeCoef
            resultat.Message = $"Tous les examens sont notés : moyenne générale définitive {resultat.MeilleureMoyenne:F2}."
            Return resultat
        End If

        Dim x As Double = (objectif * sommeCoef - sommeA) / sommeB
        resultat.NoteNecessaire = x
        resultat.MeilleureMoyenne = (sommeA + sommeB * 20) / sommeCoef
        If x <= 0 Then
            resultat.Etat = EtatObjectif.DejaAssure
            resultat.Message = "Objectif général déjà assuré."
        ElseIf x > 20 Then
            resultat.Etat = EtatObjectif.Impossible
            resultat.Message = $"Objectif impossible : il faudrait {x:F2} de moyenne aux examens restants. " &
                               $"Meilleure moyenne générale atteignable : {resultat.MeilleureMoyenne:F2}."
        Else
            resultat.Etat = EtatObjectif.Atteignable
            resultat.Message = $"Il vous faut en moyenne {x:F2} / 20 à chacun des examens restants."
        End If
        Return resultat
    End Function

End Module
