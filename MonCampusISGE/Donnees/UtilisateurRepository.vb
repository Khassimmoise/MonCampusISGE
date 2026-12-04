Imports Microsoft.Data.Sqlite

''' <summary>Accès à la table Utilisateur.</summary>
Public Module UtilisateurRepository

    Public Function Ajouter(u As Utilisateur) As Integer
        Dim sql As String = "INSERT INTO Utilisateur (Nom, Prenom, Filiere, Niveau, Identifiant, MotDePasseHache, BudgetMensuel) " &
                            "VALUES (@nom, @prenom, @filiere, @niveau, @identifiant, @hache, @budget)"
        u.Id = BaseDonnees.Inserer(sql,
            Param("@nom", u.Nom), Param("@prenom", u.Prenom), Param("@filiere", u.Filiere),
            Param("@niveau", u.Niveau), Param("@identifiant", u.Identifiant),
            Param("@hache", u.MotDePasseHache), Param("@budget", u.BudgetMensuel))
        Return u.Id
    End Function

    ''' <summary>RG0.1 : l'identifiant est unique.</summary>
    Public Function IdentifiantExiste(identifiant As String) As Boolean
        Dim nb As Object = ExecuterScalaire("SELECT COUNT(*) FROM Utilisateur WHERE Identifiant = @identifiant COLLATE NOCASE",
                                            Param("@identifiant", identifiant.Trim()))
        Return Convert.ToInt32(nb) > 0
    End Function

    Public Function TrouverParIdentifiant(identifiant As String) As Utilisateur
        Using cnx As SqliteConnection = OuvrirConnexion()
            Using cmd As New SqliteCommand("SELECT * FROM Utilisateur WHERE Identifiant = @identifiant COLLATE NOCASE", cnx)
                cmd.Parameters.AddWithValue("@identifiant", identifiant.Trim())
                Using lecteur As SqliteDataReader = cmd.ExecuteReader()
                    If lecteur.Read() Then Return Lire(lecteur)
                End Using
            End Using
        End Using
        Return Nothing
    End Function

    ''' <summary>Renvoie l'utilisateur si le mot de passe est bon, sinon Nothing.</summary>
    Public Function Authentifier(identifiant As String, motDePasse As String) As Utilisateur
        Dim u As Utilisateur = TrouverParIdentifiant(identifiant)
        If u Is Nothing Then Return Nothing
        If Not Securite.VerifierMotDePasse(motDePasse, u.MotDePasseHache) Then Return Nothing
        Return u
    End Function

    ''' <summary>F0.5 : modifier filière, niveau et budget de l'utilisateur connecté.</summary>
    Public Sub Modifier(u As Utilisateur)
        ExecuterNonRequete("UPDATE Utilisateur SET Filiere = @filiere, Niveau = @niveau, BudgetMensuel = @budget WHERE Id = @id",
                           Param("@filiere", u.Filiere), Param("@niveau", u.Niveau),
                           Param("@budget", u.BudgetMensuel), Param("@id", Session.IdUtilisateur))
    End Sub

    Public Sub ChangerMotDePasse(nouvelleEmpreinte As String)
        ExecuterNonRequete("UPDATE Utilisateur SET MotDePasseHache = @hache WHERE Id = @id",
                           Param("@hache", nouvelleEmpreinte), Param("@id", Session.IdUtilisateur))
    End Sub

    Private Function Lire(lecteur As SqliteDataReader) As Utilisateur
        Return New Utilisateur With {
            .Id = LireEntier(lecteur, "Id"),
            .Nom = LireTexte(lecteur, "Nom"),
            .Prenom = LireTexte(lecteur, "Prenom"),
            .Filiere = LireTexte(lecteur, "Filiere"),
            .Niveau = LireTexte(lecteur, "Niveau"),
            .Identifiant = LireTexte(lecteur, "Identifiant"),
            .MotDePasseHache = LireTexte(lecteur, "MotDePasseHache"),
            .BudgetMensuel = LireEntier(lecteur, "BudgetMensuel"),
            .DateCreation = LireDate(lecteur, "DateCreation")}
    End Function

End Module
