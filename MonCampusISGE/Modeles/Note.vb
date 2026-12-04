''' <summary>Une note de devoir ou d'examen (table Note).</summary>
Public Class Note

    Public Const TYPE_DEVOIR As String = "Devoir"
    Public Const TYPE_EXAMEN As String = "Examen"

    Public Property Id As Integer
    Public Property MatiereId As Integer
    Public Property DateNote As Date = Date.Today
    Public Property Commentaire As String = ""

    Private _typeNote As String = TYPE_DEVOIR
    Private _valeur As Double

    Public Property TypeNote As String
        Get
            Return _typeNote
        End Get
        Set(value As String)
            If value <> TYPE_DEVOIR AndAlso value <> TYPE_EXAMEN Then
                Throw New ArgumentException("Le type de note doit être Devoir ou Examen.", NameOf(TypeNote))
            End If
            _typeNote = value
        End Set
    End Property

    ''' <summary>RG3.1 : une note est comprise entre 0 et 20.</summary>
    Public Property Valeur As Double
        Get
            Return _valeur
        End Get
        Set(value As Double)
            If value < 0 OrElse value > 20 Then
                Throw New ArgumentOutOfRangeException(NameOf(Valeur), "Une note doit être comprise entre 0 et 20.")
            End If
            _valeur = value
        End Set
    End Property

    Public ReadOnly Property EstExamen As Boolean
        Get
            Return TypeNote = TYPE_EXAMEN
        End Get
    End Property

    Public Overrides Function ToString() As String
        Return $"{TypeNote} : {Valeur:F2} ({DateNote:dd/MM/yyyy})"
    End Function

End Class
