''' <summary>
''' Préférences de l'application, dans preferences.txt (une ligne « clé=valeur » par réglage) :
''' thème clair / sombre, moteur de l'assistant IA (local ou Ollama), modèle et adresse d'Ollama.
''' </summary>
Public Module Preferences

    Public Const MOTEUR_LOCAL As String = "local"
    Public Const MOTEUR_OLLAMA As String = "ollama"

    Public Property MoteurIA As String = MOTEUR_LOCAL
    Public Property ModeleOllama As String = "llama3.2"
    Public Property AdresseOllama As String = "http://localhost:11434"

    Private ReadOnly Property CheminPreferences As String
        Get
            Return IO.Path.Combine(BaseDonnees.DossierApp, "preferences.txt")
        End Get
    End Property

    Public Sub Charger()
        Try
            If Not IO.File.Exists(CheminPreferences) Then Return
            For Each ligne As String In IO.File.ReadAllLines(CheminPreferences)
                Dim pos As Integer = ligne.IndexOf("="c)
                If pos <= 0 Then Continue For
                Dim cle As String = ligne.Substring(0, pos).Trim().ToLowerInvariant()
                Dim valeur As String = ligne.Substring(pos + 1).Trim()
                Select Case cle
                    Case "theme" : Theme.Sombre = (valeur = "sombre")
                    Case "ia_moteur" : MoteurIA = If(valeur = MOTEUR_OLLAMA, MOTEUR_OLLAMA, MOTEUR_LOCAL)
                    Case "ia_modele" : If valeur <> "" Then ModeleOllama = valeur
                    Case "ia_adresse" : If valeur <> "" Then AdresseOllama = valeur
                End Select
            Next
        Catch ex As Exception
            Journal.Ecrire(ex, "Lecture des préférences")
        End Try
    End Sub

    Public Sub Enregistrer()
        Try
            IO.Directory.CreateDirectory(BaseDonnees.DossierApp)
            IO.File.WriteAllLines(CheminPreferences, {
                "theme=" & If(Theme.Sombre, "sombre", "clair"),
                "ia_moteur=" & MoteurIA,
                "ia_modele=" & ModeleOllama,
                "ia_adresse=" & AdresseOllama})
        Catch ex As Exception
            Journal.Ecrire(ex, "Enregistrement des préférences")
        End Try
    End Sub

    ''' <summary>Crée le moteur d'IA choisi (polymorphisme : le résultat est vu comme un IAssistantIA).</summary>
    Public Function CreerAssistant() As IAssistantIA
        If MoteurIA = MOTEUR_OLLAMA Then
            Return New AssistantOllama() With {.Modele = ModeleOllama, .Adresse = AdresseOllama}
        End If
        Return New AssistantLocal()
    End Function

End Module
