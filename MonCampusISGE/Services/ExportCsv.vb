Imports System.Text

''' <summary>
''' Export (et import) CSV. Séparateur « ; » et encodage UTF-8 avec BOM :
''' Excel en français ouvre alors le fichier avec les bonnes colonnes et les accents lisibles.
''' </summary>
Public Module ExportCsv

    Public Const SEPARATEUR As Char = ";"c

    ''' <summary>Exporte n'importe quelle liste d'objets IExportableCsv (polymorphisme par interface).</summary>
    Public Sub Exporter(chemin As String, entete As String, elements As IEnumerable(Of IExportableCsv))
        Dim lignes As New List(Of String) From {entete}
        For Each element As IExportableCsv In elements
            lignes.Add(element.VersLigneCsv())
        Next
        ' Lève une IOException si le fichier est ouvert dans Excel : l'appelant l'attrape (test 16).
        IO.File.WriteAllLines(chemin, lignes, New UTF8Encoding(True))
    End Sub

    ''' <summary>Entoure le texte de guillemets s'il contient ; ou " (norme CSV).</summary>
    Public Function Proteger(texte As String) As String
        If String.IsNullOrEmpty(texte) Then Return ""
        If texte.Contains(SEPARATEUR) OrElse texte.Contains(""""c) OrElse texte.Contains(vbLf) Then
            Return """" & texte.Replace("""", """""") & """"
        End If
        Return texte
    End Function

    ''' <summary>Découpe une ligne CSV en champs en respectant les guillemets.</summary>
    Public Function Decouper(ligne As String, Optional separateur As Char = SEPARATEUR) As List(Of String)
        Dim champs As New List(Of String)
        Dim courant As New StringBuilder()
        Dim entreGuillemets As Boolean = False
        Dim i As Integer = 0
        While i < ligne.Length
            Dim c As Char = ligne(i)
            If c = """"c Then
                If entreGuillemets AndAlso i + 1 < ligne.Length AndAlso ligne(i + 1) = """"c Then
                    courant.Append(""""c) : i += 1
                Else
                    entreGuillemets = Not entreGuillemets
                End If
            ElseIf c = separateur AndAlso Not entreGuillemets Then
                champs.Add(courant.ToString().Trim()) : courant.Clear()
            Else
                courant.Append(c)
            End If
            i += 1
        End While
        champs.Add(courant.ToString().Trim())
        Return champs
    End Function

End Module
