''' <summary>Préférences de l'application (thème clair / sombre), dans preferences.txt.</summary>
Public Module Preferences

    Private ReadOnly Property CheminPreferences As String
        Get
            Return IO.Path.Combine(BaseDonnees.DossierApp, "preferences.txt")
        End Get
    End Property

    Public Sub Charger()
        Try
            If IO.File.Exists(CheminPreferences) Then
                Theme.Sombre = IO.File.ReadAllText(CheminPreferences).Contains("theme=sombre")
            End If
        Catch ex As Exception
            Journal.Ecrire(ex, "Lecture des préférences")
        End Try
    End Sub

    Public Sub Enregistrer()
        Try
            IO.Directory.CreateDirectory(BaseDonnees.DossierApp)
            IO.File.WriteAllText(CheminPreferences, If(Theme.Sombre, "theme=sombre", "theme=clair"))
        Catch ex As Exception
            Journal.Ecrire(ex, "Enregistrement des préférences")
        End Try
    End Sub

End Module
