''' <summary>
''' Contrat commun à tout objet que l'on peut exporter en ligne CSV.
''' Utilisé par Operation (budget) et Contact (annuaire) : le module ExportCsv
''' ne connaît que cette interface, pas les classes concrètes.
''' </summary>
Public Interface IExportableCsv
    Function VersLigneCsv() As String
End Interface
