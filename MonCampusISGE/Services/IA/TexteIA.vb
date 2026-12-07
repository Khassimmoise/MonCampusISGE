Imports System.Globalization
Imports System.Text

''' <summary>
''' Outils de « compréhension » du français utilisés par l'assistant local :
''' on simplifie la phrase (minuscules, sans accents, sans ponctuation) pour comparer des mots,
''' et la distance de Levenshtein tolère les fautes de frappe (« electronqiue » ≈ « electronique »).
''' </summary>
Public Module TexteIA

    ''' <summary>Mots trop courants pour aider à reconnaître une matière ou un contact.</summary>
    Private ReadOnly MotsVides As New HashSet(Of String) From {
        "je", "j", "ai", "a", "au", "aux", "en", "de", "d", "du", "des", "la", "le", "les", "l", "un", "une", "et", "ou",
        "mon", "ma", "mes", "ton", "ta", "tes", "quel", "quelle", "quels", "quelles", "est", "sont", "pour", "dans",
        "combien", "faut", "il", "me", "moi", "avoir", "obtenir", "note", "notes", "moyenne", "examen", "matiere",
        "qui", "que", "quoi", "comment", "sur", "avec", "par", "ce", "cette", "ces", "on", "nous", "vous", "tu",
        "numero", "telephone", "contact", "mail", "email", "appeler", "joindre", "donne", "donner", "dis", "veux",
        "voudrais", "peux", "stp", "svp", "merci", "bonjour", "salut", "elle", "lui", "son", "sa", "ses", "y", "s"}

    ''' <summary>« Électronique, c'est où ? » → « electronique c est ou ».</summary>
    Public Function Normaliser(texte As String) As String
        If String.IsNullOrWhiteSpace(texte) Then Return ""
        Dim decompose As String = texte.ToLowerInvariant().Normalize(NormalizationForm.FormD)
        Dim sb As New StringBuilder(decompose.Length)
        For i As Integer = 0 To decompose.Length - 1
            Dim c As Char = decompose(i)
            If CharUnicodeInfo.GetUnicodeCategory(c) = UnicodeCategory.NonSpacingMark Then Continue For   ' accent oublié : é → e
            Dim virguleDecimale As Boolean = (c = ","c OrElse c = "."c) AndAlso i > 0 AndAlso i < decompose.Length - 1 AndAlso
                                             Char.IsDigit(decompose(i - 1)) AndAlso Char.IsDigit(decompose(i + 1))
            If Char.IsLetterOrDigit(c) Then
                sb.Append(c)
            ElseIf virguleDecimale Then
                sb.Append(","c)                ' 12,5 reste un nombre
            Else
                sb.Append(" "c)                ' ponctuation, apostrophe… → espace
            End If
        Next
        Return String.Join(" ", sb.ToString().Split({" "c}, StringSplitOptions.RemoveEmptyEntries))
    End Function

    Public Function Mots(texteNormalise As String) As String()
        Return texteNormalise.Split({" "c}, StringSplitOptions.RemoveEmptyEntries)
    End Function

    ''' <summary>Mots utiles d'une phrase (sans les mots vides).</summary>
    Public Function MotsUtiles(texteNormalise As String) As List(Of String)
        Return Mots(texteNormalise).Where(Function(m) m.Length >= 2 AndAlso Not MotsVides.Contains(m) AndAlso Not Char.IsDigit(m(0))).ToList()
    End Function

    ''' <summary>Nombre minimal de lettres à ajouter, retirer ou changer pour passer d'un mot à l'autre.</summary>
    Public Function Distance(a As String, b As String) As Integer
        Dim d(a.Length, b.Length) As Integer
        For i As Integer = 0 To a.Length : d(i, 0) = i : Next
        For j As Integer = 0 To b.Length : d(0, j) = j : Next
        For i As Integer = 1 To a.Length
            For j As Integer = 1 To b.Length
                Dim cout As Integer = If(a(i - 1) = b(j - 1), 0, 1)
                d(i, j) = Math.Min(Math.Min(d(i - 1, j) + 1, d(i, j - 1) + 1), d(i - 1, j - 1) + cout)
            Next
        Next
        Return d(a.Length, b.Length)
    End Function

    ''' <summary>Vrai si le mot tapé désigne le mot cible : identique, début du mot (« maths » → « mathematiques ») ou petite faute.</summary>
    Public Function Ressemble(motTape As String, cible As String) As Boolean
        If motTape = cible Then Return True
        If motTape.Length >= 4 AndAlso cible.StartsWith(motTape.TrimEnd("s"c)) Then Return True
        If motTape.Length < 5 OrElse cible.Length < 5 Then Return False
        Dim tolerance As Integer = If(cible.Length <= 7, 1, 2)
        Return Distance(motTape, cible) <= tolerance
    End Function

    ''' <summary>Vrai si la phrase contient l'une des expressions (comparaison sur les débuts de mots).</summary>
    Public Function ContientUn(texteNormalise As String, ParamArray expressions As String()) As Boolean
        Dim phrase As String = " " & texteNormalise & " "
        Return expressions.Any(Function(expr) phrase.Contains(" " & expr))
    End Function

    ''' <summary>Premier nombre de la phrase (« 12 », « 12,5 », « 12.5 »), ou Nothing.</summary>
    Public Function ExtraireNombre(texte As String) As Double?
        Dim m = Text.RegularExpressions.Regex.Match(If(texte, ""), "\d+([.,]\d+)?")
        If Not m.Success Then Return Nothing
        Dim v As Double
        If Double.TryParse(m.Value.Replace(".", ","), NumberStyles.Number, CultureInfo.GetCultureInfo("fr-FR"), v) Then Return v
        Return Nothing
    End Function

    ''' <summary>« 2 » → « 2 tâches », « 1 » → « 1 tâche ».</summary>
    Public Function Pluriel(n As Integer, singulier As String, Optional formePlurielle As String = Nothing) As String
        Return $"{n} {If(n > 1, If(formePlurielle, singulier & "s"), singulier)}"
    End Function

End Module
