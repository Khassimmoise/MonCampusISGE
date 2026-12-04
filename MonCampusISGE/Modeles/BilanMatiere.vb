''' <summary>
''' Résultat calculé pour une matière (ligne du tableau récapitulatif F3.4).
''' Les propriétés « ...Texte » servent à l'affichage dans le DataGridView.
''' </summary>
Public Class BilanMatiere

    Public Const STATUT_VALIDEE As String = "Validée"
    Public Const STATUT_NON_VALIDEE As String = "Non validée"
    Public Const STATUT_PROVISOIRE As String = "Provisoire"
    Public Const STATUT_SANS_NOTE As String = "Aucune note"

    Public Property Matiere As Matiere
    Public Property NotesDevoirs As New List(Of Double)
    Public Property NoteExamen As Double?
    Public Property Moyenne As Double?

    Public Sub New(matiere As Matiere)
        Me.Matiere = matiere
    End Sub

    Public ReadOnly Property MoyenneDevoirs As Double?
        Get
            If NotesDevoirs.Count = 0 Then Return Nothing
            Return NotesDevoirs.Average()
        End Get
    End Property

    Public ReadOnly Property ANotes As Boolean
        Get
            Return Moyenne.HasValue
        End Get
    End Property

    Public ReadOnly Property EstValidee As Boolean
        Get
            Return Moyenne.HasValue AndAlso Moyenne.Value >= 10
        End Get
    End Property

    ''' <summary>Validée / Non validée / Provisoire (pas encore d'examen).</summary>
    Public ReadOnly Property Statut As String
        Get
            If Not Moyenne.HasValue Then Return STATUT_SANS_NOTE
            If Not NoteExamen.HasValue Then Return STATUT_PROVISOIRE
            Return If(EstValidee, STATUT_VALIDEE, STATUT_NON_VALIDEE)
        End Get
    End Property

    ' --- Colonnes du tableau récapitulatif ---
    Public ReadOnly Property Libelle As String
        Get
            Return Matiere.Libelle
        End Get
    End Property

    Public ReadOnly Property Coefficient As Integer
        Get
            Return Matiere.Coefficient
        End Get
    End Property

    Public ReadOnly Property DevoirsTexte As String
        Get
            Return If(MoyenneDevoirs.HasValue, $"{MoyenneDevoirs.Value:F2}", "-")
        End Get
    End Property

    Public ReadOnly Property ExamenTexte As String
        Get
            Return If(NoteExamen.HasValue, $"{NoteExamen.Value:F2}", "-")
        End Get
    End Property

    Public ReadOnly Property MoyenneTexte As String
        Get
            Return If(Moyenne.HasValue, $"{Moyenne.Value:F2}", "-")
        End Get
    End Property

End Class
