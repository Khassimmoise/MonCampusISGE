Imports System.Security.Cryptography
Imports System.Text

''' <summary>
''' Hachage des mots de passe (RG0.3) et règles de mot de passe (RG0.2).
''' Un hachage est à sens unique : on ne peut pas retrouver le mot de passe.
''' Pour vérifier, on hache ce que l'utilisateur tape et on compare les empreintes.
''' </summary>
Public Module Securite

    Public Const LONGUEUR_MIN_MDP As Integer = 8

    Public Function Hacher(motDePasse As String) As String
        Dim octets As Byte() = SHA256.HashData(Encoding.UTF8.GetBytes(motDePasse))
        Return Convert.ToHexString(octets)   ' 64 caractères
    End Function

    Public Function VerifierMotDePasse(motDePasse As String, empreinte As String) As Boolean
        Return String.Equals(Hacher(motDePasse), empreinte, StringComparison.OrdinalIgnoreCase)
    End Function

    ''' <summary>RG0.2 : au moins 8 caractères dont au moins un chiffre.</summary>
    Public Function MotDePasseValide(motDePasse As String) As Boolean
        Return motDePasse IsNot Nothing AndAlso
               motDePasse.Length >= LONGUEUR_MIN_MDP AndAlso
               motDePasse.Any(Function(c) Char.IsDigit(c))
    End Function

    ''' <summary>Bonus F0.7 : 0 = vide, 1 = faible, 2 = moyen, 3 = fort.</summary>
    Public Function ForceMotDePasse(motDePasse As String) As Integer
        If String.IsNullOrEmpty(motDePasse) Then Return 0
        Dim points As Integer = 0
        If motDePasse.Length >= LONGUEUR_MIN_MDP Then points += 1
        If motDePasse.Length >= 12 Then points += 1
        If motDePasse.Any(Function(c) Char.IsDigit(c)) Then points += 1
        If motDePasse.Any(Function(c) Char.IsUpper(c)) AndAlso motDePasse.Any(Function(c) Char.IsLower(c)) Then points += 1
        If motDePasse.Any(Function(c) Not Char.IsLetterOrDigit(c)) Then points += 1
        If points <= 2 Then Return 1
        If points <= 3 Then Return 2
        Return 3
    End Function

    Public Function TexteForce(force As Integer) As String
        Select Case force
            Case 1 : Return "Faible"
            Case 2 : Return "Moyen"
            Case 3 : Return "Fort"
            Case Else : Return ""
        End Select
    End Function

End Module
