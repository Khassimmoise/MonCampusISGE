''' <summary>Un revenu : bourse, famille, petit travail…</summary>
Public Class Revenu
    Inherits Operation

    Public Shared ReadOnly CATEGORIES As String() = {"Bourse", "Famille", "Travail", "Autre"}

    Public Overrides ReadOnly Property Sens As String
        Get
            Return SENS_REVENU
        End Get
    End Property

    Public Overrides ReadOnly Property MontantSigne As Decimal
        Get
            Return Montant
        End Get
    End Property

    Public Overrides ReadOnly Property CategoriesPossibles As String()
        Get
            Return CATEGORIES
        End Get
    End Property

End Class
