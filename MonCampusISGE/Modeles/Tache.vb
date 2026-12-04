''' <summary>Un devoir, examen, exposé ou projet à rendre (table Tache).</summary>
Public Class Tache
    Implements IExportableCsv

    Public Shared ReadOnly TYPES As String() = {"Devoir", "Examen", "Exposé", "Projet", "Autre"}
    Public Shared ReadOnly PRIORITES As String() = {"", "Basse", "Normale", "Haute"}

    Public Property Id As Integer
    Public Property UtilisateurId As Integer
    ''' <summary>Matière facultative : Nothing = aucune.</summary>
    Public Property MatiereId As Integer?
    Public Property LibelleMatiere As String = ""
    Public Property DateLimite As Date = Date.Today
    Public Property EstTerminee As Boolean

    Private _titre As String = ""
    Private _typeTache As String = "Devoir"
    Private _priorite As Integer = 2

    ''' <summary>RG4.1 : le titre est obligatoire.</summary>
    Public Property Titre As String
        Get
            Return _titre
        End Get
        Set(value As String)
            If String.IsNullOrWhiteSpace(value) Then
                Throw New ArgumentException("Le titre est obligatoire.", NameOf(Titre))
            End If
            _titre = value.Trim()
        End Set
    End Property

    Public Property TypeTache As String
        Get
            Return _typeTache
        End Get
        Set(value As String)
            If Not TYPES.Contains(value) Then
                Throw New ArgumentException("Type de tâche inconnu.", NameOf(TypeTache))
            End If
            _typeTache = value
        End Set
    End Property

    ''' <summary>1 = Basse, 2 = Normale, 3 = Haute.</summary>
    Public Property Priorite As Integer
        Get
            Return _priorite
        End Get
        Set(value As Integer)
            If value < 1 OrElse value > 3 Then
                Throw New ArgumentOutOfRangeException(NameOf(Priorite), "La priorité doit valoir 1, 2 ou 3.")
            End If
            _priorite = value
        End Set
    End Property

    Public ReadOnly Property PrioriteTexte As String
        Get
            Return PRIORITES(Priorite)
        End Get
    End Property

    ''' <summary>RG4.2 : non terminée et date limite passée.</summary>
    Public ReadOnly Property EstEnRetard As Boolean
        Get
            Return Not EstTerminee AndAlso DateLimite.Date < Date.Today
        End Get
    End Property

    Public ReadOnly Property EstPourAujourdhui As Boolean
        Get
            Return Not EstTerminee AndAlso DateLimite.Date = Date.Today
        End Get
    End Property

    ''' <summary>RG4.3 : date limite entre aujourd'hui et aujourd'hui + 7 jours.</summary>
    Public ReadOnly Property EstCetteSemaine As Boolean
        Get
            Return DateLimite.Date >= Date.Today AndAlso DateLimite.Date <= Date.Today.AddDays(7)
        End Get
    End Property

    Public ReadOnly Property Statut As String
        Get
            If EstTerminee Then Return "Terminée"
            If EstEnRetard Then Return $"En retard ({(Date.Today - DateLimite.Date).Days} j)"
            If EstPourAujourdhui Then Return "Pour aujourd'hui"
            Return $"Dans {(DateLimite.Date - Date.Today).Days} j"
        End Get
    End Property

    Public Function VersLigneCsv() As String Implements IExportableCsv.VersLigneCsv
        Return String.Join(";", ExportCsv.Proteger(Titre), TypeTache, ExportCsv.Proteger(LibelleMatiere),
                           DateLimite.ToString("yyyy-MM-dd"), PrioriteTexte, If(EstTerminee, "Oui", "Non"))
    End Function

    Public Overrides Function ToString() As String
        Return $"{DateLimite:ddd dd/MM} - {Titre} ({TypeTache})"
    End Function

End Class
