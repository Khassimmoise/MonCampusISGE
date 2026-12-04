''' <summary>Une dépense : transport, repas, crédit internet…</summary>
Public Class Depense
    Inherits Operation

    ' Pour ajouter une catégorie (question du jury) : il suffit de l'ajouter ici.
    Public Shared ReadOnly CATEGORIES As String() = {"Transport", "Repas", "Logement", "Internet / crédit",
        "Fournitures / photocopies", "Santé", "Loisirs", "Famille", "Autre"}

    Public Overrides ReadOnly Property Sens As String
        Get
            Return SENS_DEPENSE
        End Get
    End Property

    Public Overrides ReadOnly Property MontantSigne As Decimal
        Get
            Return -Montant
        End Get
    End Property

    Public Overrides ReadOnly Property CategoriesPossibles As String()
        Get
            Return CATEGORIES
        End Get
    End Property

End Class
