''' <summary>Un créneau de l'emploi du temps (table Cours).</summary>
Public Class Cours

    Public Shared ReadOnly NOMS_JOURS As String() = {"", "Lundi", "Mardi", "Mercredi", "Jeudi", "Vendredi", "Samedi"}
    Public Const HEURE_MIN As String = "07:00"
    Public Const HEURE_MAX As String = "20:00"

    Public Property Id As Integer
    Public Property MatiereId As Integer
    Public Property Salle As String = ""
    ''' <summary>Rempli par la jointure avec Matiere (affichage seulement).</summary>
    Public Property LibelleMatiere As String = ""
    Public Property CouleurMatiere As String = Matiere.COULEUR_DEFAUT

    Private _jour As Integer = 1
    Private _heureDebut As String = "08:00"
    Private _heureFin As String = "10:00"

    ''' <summary>1 = lundi … 6 = samedi.</summary>
    Public Property Jour As Integer
        Get
            Return _jour
        End Get
        Set(value As Integer)
            If value < 1 OrElse value > 6 Then
                Throw New ArgumentOutOfRangeException(NameOf(Jour), "Le jour doit être compris entre lundi et samedi.")
            End If
            _jour = value
        End Set
    End Property

    ''' <summary>Heure au format texte « HH:mm » (RG2.3).</summary>
    Public Property HeureDebut As String
        Get
            Return _heureDebut
        End Get
        Set(value As String)
            _heureDebut = value
        End Set
    End Property

    Public Property HeureFin As String
        Get
            Return _heureFin
        End Get
        Set(value As String)
            _heureFin = value
        End Set
    End Property

    Public ReadOnly Property NomJour As String
        Get
            Return NOMS_JOURS(Jour)
        End Get
    End Property

    ''' <summary>RG2.1 : fin strictement après le début, et entre 07:00 et 20:00.</summary>
    Public Function HorairesValides() As Boolean
        ' Les heures « HH:mm » se comparent correctement comme du texte.
        Return String.CompareOrdinal(HeureFin, HeureDebut) > 0 AndAlso
               String.CompareOrdinal(HeureDebut, HEURE_MIN) >= 0 AndAlso
               String.CompareOrdinal(HeureFin, HEURE_MAX) <= 0
    End Function

    ''' <summary>
    ''' Prochaine date/heure de début de ce cours à partir de « maintenant » (RG1.1).
    ''' Si le créneau de cette semaine est passé, on prend celui de la semaine suivante.
    ''' </summary>
    Public Function ProchaineOccurrence(maintenant As Date) As Date
        ' DayOfWeek : dimanche = 0, lundi = 1 … samedi = 6 : même numérotation que la table.
        Dim jourActuel As Integer = CInt(maintenant.DayOfWeek)
        Dim ecart As Integer = (Jour - jourActuel + 7) Mod 7
        Dim heure As TimeSpan = TimeSpan.ParseExact(HeureDebut, "hh\:mm", Globalization.CultureInfo.InvariantCulture)
        Dim occurrence As Date = maintenant.Date.AddDays(ecart).Add(heure)
        If occurrence <= maintenant Then occurrence = occurrence.AddDays(7)
        Return occurrence
    End Function

    Public Overrides Function ToString() As String
        Return $"{LibelleMatiere} - {NomJour} {HeureDebut}-{HeureFin} ({Salle})"
    End Function

End Class
