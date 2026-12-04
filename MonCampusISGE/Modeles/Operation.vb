''' <summary>
''' Opération du budget (table Operation). Classe abstraite (MustInherit) :
''' on crée toujours un Revenu ou une Depense. Le polymorphisme se voit dans
''' MontantSigne : le solde du mois = operations.Sum(Function(o) o.MontantSigne).
''' </summary>
Public MustInherit Class Operation
    Implements IExportableCsv

    Public Const SENS_REVENU As String = "Revenu"
    Public Const SENS_DEPENSE As String = "Depense"

    Public Property Id As Integer
    Public Property UtilisateurId As Integer
    Public Property DateOp As Date = Date.Today
    Public Property Categorie As String = ""

    Private _libelle As String = ""
    Private _montant As Decimal

    Public Property Libelle As String
        Get
            Return _libelle
        End Get
        Set(value As String)
            If String.IsNullOrWhiteSpace(value) Then
                Throw New ArgumentException("Le libellé est obligatoire.", NameOf(Libelle))
            End If
            _libelle = value.Trim()
        End Set
    End Property

    ''' <summary>RG5.1 : entier strictement positif (le sens n'est jamais porté par le signe).</summary>
    Public Property Montant As Decimal
        Get
            Return _montant
        End Get
        Set(value As Decimal)
            If value <= 0 Then
                Throw New ArgumentOutOfRangeException(NameOf(Montant), "Le montant doit être positif.")
            End If
            If value <> Decimal.Truncate(value) Then
                Throw New ArgumentException("Le montant doit être un nombre entier de FCFA.", NameOf(Montant))
            End If
            _montant = value
        End Set
    End Property

    Public MustOverride ReadOnly Property Sens As String              ' "Revenu" ou "Depense"
    Public MustOverride ReadOnly Property MontantSigne As Decimal     ' + pour un revenu, - pour une dépense
    Public MustOverride ReadOnly Property CategoriesPossibles As String()  ' RG5.2

    ''' <summary>Texte affiché (avec accent) : « Revenu » ou « Dépense ».</summary>
    Public ReadOnly Property SensAffiche As String
        Get
            Return If(Sens = SENS_DEPENSE, "Dépense", "Revenu")
        End Get
    End Property

    ''' <summary>Fabrique : crée le bon type d'opération à partir du sens stocké en base.</summary>
    Public Shared Function Creer(sens As String) As Operation
        Select Case sens
            Case SENS_REVENU : Return New Revenu()
            Case SENS_DEPENSE : Return New Depense()
            Case Else : Throw New ArgumentException($"Sens d'opération inconnu : {sens}")
        End Select
    End Function

    Public Function VersLigneCsv() As String Implements IExportableCsv.VersLigneCsv
        Return $"{DateOp:yyyy-MM-dd};{SensAffiche};{ExportCsv.Proteger(Categorie)};{ExportCsv.Proteger(Libelle)};{Montant:0}"
    End Function

    Public Overrides Function ToString() As String
        Return $"{DateOp:dd/MM} {Libelle} : {MontantSigne:+#,##0;-#,##0} FCFA"
    End Function

End Class
