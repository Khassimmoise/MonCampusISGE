Imports System.Globalization

''' <summary>Petites fonctions de validation des saisies, réutilisées dans les formulaires.</summary>
Public Module Saisie

    ''' <summary>Lit un nombre tapé avec une virgule OU un point (13,75 ou 13.75).</summary>
    Public Function LireNombre(texte As String, ByRef valeur As Double) As Boolean
        Dim nettoye As String = If(texte, "").Trim().Replace(" ", "").Replace(".", ",")
        Return Double.TryParse(nettoye, NumberStyles.Number, New CultureInfo("fr-FR"), valeur)
    End Function

    ''' <summary>Lit un montant entier en FCFA (« 15 000 », « 15000 »).</summary>
    Public Function LireMontant(texte As String, ByRef montant As Decimal) As Boolean
        Dim nettoye As String = If(texte, "").Trim().Replace(" ", "").Replace(ChrW(160), "").Replace(ChrW(8239), "")
        Return Decimal.TryParse(nettoye, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, montant)
    End Function

    Public Function EstTelephoneValide(telephone As String) As Boolean
        Return telephone IsNot Nothing AndAlso telephone.Length = 8 AndAlso telephone.All(Function(c) Char.IsDigit(c))
    End Function

    Public Function EstEmailValide(email As String) As Boolean
        If String.IsNullOrWhiteSpace(email) Then Return False
        Dim arobase As Integer = email.IndexOf("@"c)
        Return arobase > 0 AndAlso email.LastIndexOf("."c) > arobase + 1 AndAlso Not email.EndsWith(".")
    End Function

    ''' <summary>Gestionnaire KeyPress réutilisable : n'accepte que les chiffres (comme l'application 5.1).</summary>
    Public Sub ChiffresSeulement(sender As Object, e As KeyPressEventArgs)
        If Not Char.IsDigit(e.KeyChar) AndAlso Not Char.IsControl(e.KeyChar) Then
            e.Handled = True   ' touche refusée
        End If
    End Sub

    ''' <summary>Demande une confirmation Oui / Non.</summary>
    Public Function Confirmer(message As String) As Boolean
        Return MessageBox.Show(message, "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                               MessageBoxDefaultButton.Button2) = DialogResult.Yes
    End Function

End Module
