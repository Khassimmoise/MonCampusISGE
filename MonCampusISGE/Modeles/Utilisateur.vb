''' <summary>Un compte étudiant (table Utilisateur).</summary>
Public Class Utilisateur

    Public Property Id As Integer
    Public Property Identifiant As String = ""
    Public Property MotDePasseHache As String = ""
    Public Property Filiere As String = ""
    Public Property Niveau As String = ""
    Public Property DateCreation As Date = Date.Today

    Private _nom As String = ""
    Private _prenom As String = ""
    Private _budgetMensuel As Integer

    Public Property Nom As String
        Get
            Return _nom
        End Get
        Set(value As String)
            If String.IsNullOrWhiteSpace(value) Then
                Throw New ArgumentException("Le nom est obligatoire.", NameOf(Nom))
            End If
            _nom = value.Trim().ToUpper()
        End Set
    End Property

    Public Property Prenom As String
        Get
            Return _prenom
        End Get
        Set(value As String)
            If String.IsNullOrWhiteSpace(value) Then
                Throw New ArgumentException("Le prénom est obligatoire.", NameOf(Prenom))
            End If
            _prenom = value.Trim()
        End Set
    End Property

    ''' <summary>RG0.5 : entier positif ou nul, en FCFA.</summary>
    Public Property BudgetMensuel As Integer
        Get
            Return _budgetMensuel
        End Get
        Set(value As Integer)
            If value < 0 Then
                Throw New ArgumentOutOfRangeException(NameOf(BudgetMensuel), "Le budget mensuel doit être positif ou nul.")
            End If
            _budgetMensuel = value
        End Set
    End Property

    Public ReadOnly Property NomComplet As String
        Get
            Return $"{Nom} {Prenom}"
        End Get
    End Property

    Public Overrides Function ToString() As String
        Return $"{NomComplet} ({Identifiant})"
    End Function

End Class
