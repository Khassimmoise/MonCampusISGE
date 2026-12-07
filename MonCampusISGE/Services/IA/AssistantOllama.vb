Imports System.Net.Http
Imports System.Text
Imports System.Text.Json

''' <summary>
''' Moteur OPTIONNEL : un grand modèle de langage (LLM) installé sur l'ordinateur avec Ollama (https://ollama.com).
''' L'application reste 100 % hors ligne : on ne parle QU'À « localhost » (le PC lui-même) ; toute autre adresse est refusée.
''' Le modèle reçoit un résumé des données de l'étudiant (ContexteEtudiant.ResumePourModele) et répond en français.
''' Utilise uniquement des bibliothèques de .NET (HttpClient, System.Text.Json) : aucun paquet NuGet en plus.
''' Installation (une fois, avec internet) : installer Ollama puis, dans un terminal : ollama pull llama3.2
''' </summary>
Public Class AssistantOllama
    Implements IAssistantIA

    Private Shared ReadOnly client As New HttpClient() With {.Timeout = TimeSpan.FromMinutes(3)}
    Private ReadOnly historique As New List(Of Dictionary(Of String, String))

    Public Property Adresse As String = "http://localhost:11434"
    Public Property Modele As String = "llama3.2"

    Public ReadOnly Property Nom As String Implements IAssistantIA.Nom
        Get
            Return $"Ollama - {Modele} (sur ce PC)"
        End Get
    End Property

    Public Sub Oublier() Implements IAssistantIA.Oublier
        historique.Clear()
    End Sub

    ''' <summary>Refuse toute adresse qui n'est pas l'ordinateur lui-même (contrainte « 100 % hors ligne »).</summary>
    Private Function AdresseLocale() As Uri
        Dim uri As Uri = Nothing
        If Not Uri.TryCreate(Adresse, UriKind.Absolute, uri) OrElse Not uri.IsLoopback Then
            Throw New InvalidOperationException("Pour rester hors ligne, seul un modèle installé sur cet ordinateur (localhost) est autorisé.")
        End If
        Return uri
    End Function

    Public Async Function RepondreAsync(question As String, contexte As ContexteEtudiant) As Task(Of ReponseIA) Implements IAssistantIA.RepondreAsync
        Dim racine As Uri = AdresseLocale()
        Dim messages As New List(Of Dictionary(Of String, String)) From {
            Message("system",
                    "Tu es l'assistant de MonCampus ISGE, une application pour les étudiants de l'ISGE-BF (Burkina Faso). " &
                    "Réponds toujours en français, de façon brève (au plus 8 lignes), bienveillante et concrète. " &
                    "Utilise UNIQUEMENT les données ci-dessous ; si une information manque, dis-le. Les montants sont en FCFA. " &
                    "Règles de calcul : moyenne d'une matière = (1 - poids) × moyenne des devoirs + poids × examen ; " &
                    "note nécessaire à l'examen = (objectif - (1 - poids) × moyenne des devoirs) ÷ poids ; une matière est validée à 10. " &
                    "N'utilise pas de Markdown." & Environment.NewLine & Environment.NewLine &
                    "DONNÉES DE L'ÉTUDIANT :" & Environment.NewLine & contexte.ResumePourModele())}
        messages.AddRange(historique.Skip(Math.Max(0, historique.Count - 8)))   ' mémoire des derniers échanges
        messages.Add(Message("user", question))

        Dim corps As String = JsonSerializer.Serialize(New With {Key .model = Modele, Key .stream = False, Key .messages = messages})
        Using contenu As New StringContent(corps, Encoding.UTF8, "application/json")
            Using reponse As HttpResponseMessage = Await client.PostAsync(New Uri(racine, "/api/chat"), contenu)
                Dim json As String = Await reponse.Content.ReadAsStringAsync()
                If Not reponse.IsSuccessStatusCode Then
                    Throw New InvalidOperationException($"Ollama a répondu {CInt(reponse.StatusCode)} : {json}")
                End If
                Using doc As JsonDocument = JsonDocument.Parse(json)
                    Dim texte As String = doc.RootElement.GetProperty("message").GetProperty("content").GetString()
                    texte = NettoyerMarkdown(If(texte, ""))
                    historique.Add(Message("user", question))
                    historique.Add(Message("assistant", texte))
                    Return New ReponseIA With {.Texte = texte}
                End Using
            End Using
        End Using
    End Function

    ''' <summary>Vrai si Ollama répond sur ce PC (vérification rapide, 2 secondes maximum).</summary>
    Public Async Function EstDisponibleAsync() As Task(Of Boolean)
        Try
            Using annulation As New Threading.CancellationTokenSource(TimeSpan.FromSeconds(2))
                Using reponse As HttpResponseMessage = Await client.GetAsync(New Uri(AdresseLocale(), "/api/tags"), annulation.Token)
                    Return reponse.IsSuccessStatusCode
                End Using
            End Using
        Catch ex As Exception
            Return False
        End Try
    End Function

    Private Shared Function Message(role As String, contenu As String) As Dictionary(Of String, String)
        Return New Dictionary(Of String, String) From {{"role", role}, {"content", contenu}}
    End Function

    ''' <summary>Retire les **gras** et # titres que certains modèles ajoutent malgré la consigne.</summary>
    Private Shared Function NettoyerMarkdown(texte As String) As String
        Dim lignes = texte.Replace("**", "").Replace("__", "").Split({vbLf}, StringSplitOptions.None).
            Select(Function(l) l.TrimEnd(ChrW(13)).TrimStart("#"c, " "c).Replace("* ", "• "))
        Return String.Join(Environment.NewLine, lignes).Trim()
    End Function

End Class
