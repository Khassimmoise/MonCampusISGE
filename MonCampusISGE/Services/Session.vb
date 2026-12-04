''' <summary>Mémorise l'utilisateur connecté (F0.4). Nothing tant que personne n'est connecté.</summary>
Public Module Session

    Public Property UtilisateurConnecte As Utilisateur

    Public ReadOnly Property EstConnecte As Boolean
        Get
            Return UtilisateurConnecte IsNot Nothing
        End Get
    End Property

    ''' <summary>Id de l'utilisateur connecté : utilisé dans TOUTES les requêtes (RG0.4).</summary>
    Public ReadOnly Property IdUtilisateur As Integer
        Get
            If UtilisateurConnecte Is Nothing Then
                Throw New InvalidOperationException("Aucun utilisateur n'est connecté.")
            End If
            Return UtilisateurConnecte.Id
        End Get
    End Property

    Public Sub Ouvrir(utilisateur As Utilisateur)
        UtilisateurConnecte = utilisateur
    End Sub

    ''' <summary>Déconnexion (F0.6).</summary>
    Public Sub Fermer()
        UtilisateurConnecte = Nothing
    End Sub

End Module
