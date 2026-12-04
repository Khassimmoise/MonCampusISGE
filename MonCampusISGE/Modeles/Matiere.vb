''' <summary>Une matière suivie par l'étudiant (table Matiere).</summary>
Public Class Matiere

    Public Const POIDS_EXAMEN_DEFAUT As Double = 0.6
    Public Const COULEUR_DEFAUT As String = "#1E5BC6"

    Public Property Id As Integer
    Public Property UtilisateurId As Integer
    Public Property Enseignant As String = ""
    Public Property Couleur As String = COULEUR_DEFAUT

    Private _libelle As String = ""
    Private _coefficient As Integer = 1
    Private _poidsExamen As Double = POIDS_EXAMEN_DEFAUT

    Public Property Libelle As String
        Get
            Return _libelle
        End Get
        Set(value As String)
            If String.IsNullOrWhiteSpace(value) Then
                Throw New ArgumentException("Le libellé de la matière est obligatoire.", NameOf(Libelle))
            End If
            _libelle = value.Trim()
        End Set
    End Property

    ''' <summary>RG3.1 : entier de 1 à 10.</summary>
    Public Property Coefficient As Integer
        Get
            Return _coefficient
        End Get
        Set(value As Integer)
            If value < 1 OrElse value > 10 Then
                Throw New ArgumentOutOfRangeException(NameOf(Coefficient), "Le coefficient doit être compris entre 1 et 10.")
            End If
            _coefficient = value
        End Set
    End Property

    ''' <summary>RG3.1 : poids de l'examen entre 0 et 1 (0,6 = 60 %).</summary>
    Public Property PoidsExamen As Double
        Get
            Return _poidsExamen
        End Get
        Set(value As Double)
            If value < 0 OrElse value > 1 Then
                Throw New ArgumentOutOfRangeException(NameOf(PoidsExamen), "Le poids de l'examen doit être compris entre 0 et 100 %.")
            End If
            _poidsExamen = value
        End Set
    End Property

    ''' <summary>La couleur « #RRGGBB » convertie en Color pour l'affichage.</summary>
    Public ReadOnly Property CouleurAffichage As Color
        Get
            Try
                Return ColorTranslator.FromHtml(Couleur)
            Catch ex As Exception
                Return ColorTranslator.FromHtml(COULEUR_DEFAUT)
            End Try
        End Get
    End Property

    Public Overrides Function ToString() As String
        Return Libelle
    End Function

End Class
