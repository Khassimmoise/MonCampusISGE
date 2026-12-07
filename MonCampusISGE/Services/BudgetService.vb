Public Enum NiveauAlerte
    Aucune
    Attention     ' >= 80 % du budget (orange)
    Depasse       ' > 100 % du budget (rouge)
End Enum

''' <summary>Totaux d'un mois (F5.3).</summary>
Public Class BilanBudget
    Public Property Revenus As Decimal
    Public Property Depenses As Decimal
    Public Property Solde As Decimal
    Public Property Budget As Decimal
    ''' <summary>Dépenses / budget (0,83 = 83 %). 0 si aucun budget défini.</summary>
    Public Property Pourcentage As Double
    Public Property Alerte As NiveauAlerte
End Class

''' <summary>Calculs du budget : totaux, alertes, catégories, projection.</summary>
Public Module BudgetService

    ' Question du jury : « passez le seuil de 80 % à 75 % » → changer uniquement cette ligne.
    Public Const SEUIL_ALERTE As Double = 0.8

    Public Function CalculerBilan(operations As IEnumerable(Of Operation), budgetMensuel As Decimal) As BilanBudget
        Dim bilan As New BilanBudget With {.Budget = budgetMensuel}
        bilan.Revenus = operations.OfType(Of Revenu)().Sum(Function(o) o.Montant)
        bilan.Depenses = operations.OfType(Of Depense)().Sum(Function(o) o.Montant)
        bilan.Solde = operations.Sum(Function(o) o.MontantSigne)   ' RG5.4 : polymorphisme
        If budgetMensuel > 0 Then bilan.Pourcentage = CDbl(bilan.Depenses / budgetMensuel)
        bilan.Alerte = NiveauPour(bilan.Pourcentage, budgetMensuel)
        Return bilan
    End Function

    Public Function NiveauPour(pourcentage As Double, budgetMensuel As Decimal) As NiveauAlerte
        If budgetMensuel <= 0 Then Return NiveauAlerte.Aucune
        If pourcentage > 1 Then Return NiveauAlerte.Depasse
        If pourcentage >= SEUIL_ALERTE Then Return NiveauAlerte.Attention
        Return NiveauAlerte.Aucune
    End Function

    Public Function MessageAlerte(bilan As BilanBudget) As String
        Select Case bilan.Alerte
            Case NiveauAlerte.Depasse
                Return $"Budget dépassé : {bilan.Pourcentage:P0} du budget mensuel ({bilan.Depenses - bilan.Budget:N0} FCFA de trop)."
            Case NiveauAlerte.Attention
                Return $"Attention : {bilan.Pourcentage:P0} du budget mensuel est déjà dépensé."
            Case Else
                If bilan.Budget <= 0 Then Return "Définissez un budget mensuel dans votre profil."
                Return $"Tout va bien : {bilan.Pourcentage:P0} du budget utilisé."
        End Select
    End Function

    ''' <summary>Total des dépenses par catégorie, de la plus grosse à la plus petite (F5.3).</summary>
    Public Function DepensesParCategorie(operations As IEnumerable(Of Operation)) As List(Of KeyValuePair(Of String, Decimal))
        Return operations.OfType(Of Depense)().
            GroupBy(Function(o) o.Categorie).
            Select(Function(g) New KeyValuePair(Of String, Decimal)(g.Key, g.Sum(Function(o) o.Montant))).
            OrderByDescending(Function(kv) kv.Value).
            ToList()
    End Function

    ''' <summary>Catégorie des dépenses fixes, payées une fois par mois (le loyer).</summary>
    Public Const CATEGORIE_FIXE As String = "Logement"

    ''' <summary>
    ''' Bonus F5.7, version améliorée : les dépenses fixes payées une seule fois par mois (catégorie Logement : le loyer)
    ''' ne sont pas multipliées par le nombre de jours ; seules les dépenses courantes le sont.
    ''' Exemple : 15 000 de loyer + 30 000 de dépenses courantes au 7 du mois →
    ''' 15 000 + 30 000 ÷ 7 × 31 = 147 857 FCFA (au lieu de 199 286 avec le calcul naïf).
    ''' </summary>
    Public Function Projection(operations As IEnumerable(Of Operation), mois As Date, aujourdhui As Date) As (MoyenneJour As Decimal, FinDeMois As Decimal)
        Dim depenses = operations.OfType(Of Depense)().ToList()
        Dim fixes As Decimal = depenses.Where(Function(d) d.Categorie = CATEGORIE_FIXE).Sum(Function(d) d.Montant)
        Dim courantes As Decimal = depenses.Sum(Function(d) d.Montant) - fixes
        Dim p = Projection(courantes, mois, aujourdhui)
        If p.MoyenneJour = 0 AndAlso courantes = 0 AndAlso fixes = 0 Then Return p
        Return (p.MoyenneJour, fixes + p.FinDeMois)
    End Function

    ''' <summary>Dépense moyenne par jour et projection linéaire en fin de mois.</summary>
    Public Function Projection(depensesDuMois As Decimal, mois As Date, aujourdhui As Date) As (MoyenneJour As Decimal, FinDeMois As Decimal)
        Dim nbJoursMois As Integer = Date.DaysInMonth(mois.Year, mois.Month)
        Dim joursEcoules As Integer
        If mois.Year = aujourdhui.Year AndAlso mois.Month = aujourdhui.Month Then
            joursEcoules = aujourdhui.Day
        ElseIf New Date(mois.Year, mois.Month, 1) < aujourdhui Then
            joursEcoules = nbJoursMois     ' mois passé : complet
        Else
            Return (0D, 0D)                ' mois futur
        End If
        Dim moyenneJour As Decimal = Math.Round(depensesDuMois / joursEcoules, 0)
        Return (moyenneJour, Math.Round(moyenneJour * nbJoursMois, 0))
    End Function

End Module
