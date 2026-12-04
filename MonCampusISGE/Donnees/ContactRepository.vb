Imports Microsoft.Data.Sqlite

''' <summary>Accès à la table Contact (annuaire de la promotion).</summary>
Public Module ContactRepository

    Public Function ListerTout() As List(Of Contact)
        Dim contacts As New List(Of Contact)
        Using cnx As SqliteConnection = OuvrirConnexion()
            Using cmd As New SqliteCommand("SELECT * FROM Contact WHERE UtilisateurId = @u ORDER BY Nom, Prenom", cnx)
                cmd.Parameters.AddWithValue("@u", Session.IdUtilisateur)
                Using lecteur As SqliteDataReader = cmd.ExecuteReader()
                    While lecteur.Read()
                        contacts.Add(New Contact With {
                            .Id = LireEntier(lecteur, "Id"),
                            .UtilisateurId = LireEntier(lecteur, "UtilisateurId"),
                            .Nom = LireTexte(lecteur, "Nom"),
                            .Prenom = LireTexte(lecteur, "Prenom"),
                            .Telephone = LireTexte(lecteur, "Telephone"),
                            .Email = LireTexte(lecteur, "Email"),
                            .Filiere = LireTexte(lecteur, "Filiere")})
                    End While
                End Using
            End Using
        End Using
        Return contacts
    End Function

    Public Function Ajouter(c As Contact) As Integer
        c.Id = Inserer("INSERT INTO Contact (UtilisateurId, Nom, Prenom, Telephone, Email, Filiere) " &
                       "VALUES (@u, @nom, @prenom, @tel, @email, @filiere)",
                       Param("@u", Session.IdUtilisateur), Param("@nom", c.Nom), Param("@prenom", c.Prenom),
                       Param("@tel", c.Telephone), Param("@email", c.Email), Param("@filiere", c.Filiere))
        Return c.Id
    End Function

    Public Sub Modifier(c As Contact)
        ExecuterNonRequete("UPDATE Contact SET Nom = @nom, Prenom = @prenom, Telephone = @tel, Email = @email, " &
                           "Filiere = @filiere WHERE Id = @id AND UtilisateurId = @u",
                           Param("@nom", c.Nom), Param("@prenom", c.Prenom), Param("@tel", c.Telephone),
                           Param("@email", c.Email), Param("@filiere", c.Filiere),
                           Param("@id", c.Id), Param("@u", Session.IdUtilisateur))
    End Sub

    Public Sub Supprimer(id As Integer)
        ExecuterNonRequete("DELETE FROM Contact WHERE Id = @id AND UtilisateurId = @u",
                           Param("@id", id), Param("@u", Session.IdUtilisateur))
    End Sub

    ''' <summary>RG6.2 : un même numéro ne peut pas être enregistré deux fois.</summary>
    Public Function TelephoneExiste(telephone As String, Optional idExclu As Integer = 0) As Boolean
        Dim nb As Object = ExecuterScalaire("SELECT COUNT(*) FROM Contact WHERE UtilisateurId = @u AND Telephone = @tel AND Id <> @id",
                                            Param("@u", Session.IdUtilisateur), Param("@tel", telephone), Param("@id", idExclu))
        Return Convert.ToInt32(nb) > 0
    End Function

End Module
