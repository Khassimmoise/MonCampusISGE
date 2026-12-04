''' <summary>Un camarade de la promotion (table Contact).</summary>
Public Class Contact
    Implements IExportableCsv

    Public Property Id As Integer
    Public Property UtilisateurId As Integer
    Public Property Prenom As String = ""
    Public Property Filiere As String = ""

    Private _nom As String = ""
    Private _telephone As String = ""
    Private _email As String = ""

    ''' <summary>RG6.1 : le nom est obligatoire.</summary>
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

    ''' <summary>RG6.1 : exactement 8 chiffres.</summary>
    Public Property Telephone As String
        Get
            Return _telephone
        End Get
        Set(value As String)
            Dim tel As String = If(value, "").Replace(" ", "")
            If Not Saisie.EstTelephoneValide(tel) Then
                Throw New ArgumentException("Le téléphone doit contenir exactement 8 chiffres.", NameOf(Telephone))
            End If
            _telephone = tel
        End Set
    End Property

    ''' <summary>RG6.1 : facultatif, mais s'il est saisi il contient « @ » et « . ».</summary>
    Public Property Email As String
        Get
            Return _email
        End Get
        Set(value As String)
            Dim mail As String = If(value, "").Trim()
            If mail <> "" AndAlso Not Saisie.EstEmailValide(mail) Then
                Throw New ArgumentException("L'e-mail doit contenir « @ » et « . ».", NameOf(Email))
            End If
            _email = mail
        End Set
    End Property

    Public ReadOnly Property NomComplet As String
        Get
            Return $"{Nom} {Prenom}".Trim()
        End Get
    End Property

    ''' <summary>Téléphone affiché par paires : 70 12 34 56.</summary>
    Public ReadOnly Property TelephoneAffiche As String
        Get
            If Telephone.Length <> 8 Then Return Telephone
            Return $"{Telephone.Substring(0, 2)} {Telephone.Substring(2, 2)} {Telephone.Substring(4, 2)} {Telephone.Substring(6, 2)}"
        End Get
    End Property

    Public Function VersLigneCsv() As String Implements IExportableCsv.VersLigneCsv
        Return String.Join(";", ExportCsv.Proteger(Nom), ExportCsv.Proteger(Prenom), Telephone,
                           ExportCsv.Proteger(Email), ExportCsv.Proteger(Filiere))
    End Function

    Public Overrides Function ToString() As String
        Return $"{NomComplet} - {TelephoneAffiche}"
    End Function

End Class
