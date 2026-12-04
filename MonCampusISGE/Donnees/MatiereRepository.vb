Imports Microsoft.Data.Sqlite

''' <summary>Accès à la table Matiere (toujours filtré sur l'utilisateur connecté : RG0.4).</summary>
Public Module MatiereRepository

    Public Function ListerTout() As List(Of Matiere)
        Dim matieres As New List(Of Matiere)
        Using cnx As SqliteConnection = OuvrirConnexion()
            Using cmd As New SqliteCommand("SELECT * FROM Matiere WHERE UtilisateurId = @u ORDER BY Libelle", cnx)
                cmd.Parameters.AddWithValue("@u", Session.IdUtilisateur)
                Using lecteur As SqliteDataReader = cmd.ExecuteReader()
                    While lecteur.Read()
                        matieres.Add(New Matiere With {
                            .Id = LireEntier(lecteur, "Id"),
                            .UtilisateurId = LireEntier(lecteur, "UtilisateurId"),
                            .Libelle = LireTexte(lecteur, "Libelle"),
                            .Coefficient = LireEntier(lecteur, "Coefficient"),
                            .PoidsExamen = LireReel(lecteur, "PoidsExamen"),
                            .Enseignant = LireTexte(lecteur, "Enseignant"),
                            .Couleur = LireTexte(lecteur, "Couleur")})
                    End While
                End Using
            End Using
        End Using
        Return matieres
    End Function

    Public Function Ajouter(m As Matiere) As Integer
        m.Id = Inserer("INSERT INTO Matiere (UtilisateurId, Libelle, Coefficient, PoidsExamen, Enseignant, Couleur) " &
                       "VALUES (@u, @libelle, @coef, @poids, @enseignant, @couleur)",
                       Param("@u", Session.IdUtilisateur), Param("@libelle", m.Libelle), Param("@coef", m.Coefficient),
                       Param("@poids", m.PoidsExamen), Param("@enseignant", m.Enseignant), Param("@couleur", m.Couleur))
        Return m.Id
    End Function

    Public Sub Modifier(m As Matiere)
        ExecuterNonRequete("UPDATE Matiere SET Libelle = @libelle, Coefficient = @coef, PoidsExamen = @poids, " &
                           "Enseignant = @enseignant, Couleur = @couleur WHERE Id = @id AND UtilisateurId = @u",
                           Param("@libelle", m.Libelle), Param("@coef", m.Coefficient), Param("@poids", m.PoidsExamen),
                           Param("@enseignant", m.Enseignant), Param("@couleur", m.Couleur),
                           Param("@id", m.Id), Param("@u", Session.IdUtilisateur))
    End Sub

    ''' <summary>RG2.4 : les notes et cours de la matière sont supprimés par ON DELETE CASCADE.</summary>
    Public Sub Supprimer(id As Integer)
        ExecuterNonRequete("DELETE FROM Matiere WHERE Id = @id AND UtilisateurId = @u",
                           Param("@id", id), Param("@u", Session.IdUtilisateur))
    End Sub

    ''' <summary>RG3.2 : libellé unique pour un étudiant (idExclu = la matière en cours de modification).</summary>
    Public Function LibelleExiste(libelle As String, Optional idExclu As Integer = 0) As Boolean
        Dim nb As Object = ExecuterScalaire("SELECT COUNT(*) FROM Matiere WHERE UtilisateurId = @u AND Libelle = @libelle AND Id <> @id",
                                            Param("@u", Session.IdUtilisateur), Param("@libelle", libelle.Trim()), Param("@id", idExclu))
        Return Convert.ToInt32(nb) > 0
    End Function

End Module
