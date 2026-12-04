Imports Microsoft.Data.Sqlite

''' <summary>Accès à la table Tache.</summary>
Public Module TacheRepository

    Public Function ListerTout() As List(Of Tache)
        Dim taches As New List(Of Tache)
        Dim sql As String = "SELECT t.*, m.Libelle AS LibelleMatiere FROM Tache t LEFT JOIN Matiere m ON m.Id = t.MatiereId " &
                            "WHERE t.UtilisateurId = @u ORDER BY t.DateLimite, t.Priorite DESC"
        Using cnx As SqliteConnection = OuvrirConnexion()
            Using cmd As New SqliteCommand(sql, cnx)
                cmd.Parameters.AddWithValue("@u", Session.IdUtilisateur)
                Using lecteur As SqliteDataReader = cmd.ExecuteReader()
                    While lecteur.Read()
                        taches.Add(New Tache With {
                            .Id = LireEntier(lecteur, "Id"),
                            .UtilisateurId = LireEntier(lecteur, "UtilisateurId"),
                            .MatiereId = LireEntierOuRien(lecteur, "MatiereId"),
                            .LibelleMatiere = LireTexte(lecteur, "LibelleMatiere"),
                            .Titre = LireTexte(lecteur, "Titre"),
                            .TypeTache = LireTexte(lecteur, "TypeTache"),
                            .DateLimite = LireDate(lecteur, "DateLimite"),
                            .Priorite = LireEntier(lecteur, "Priorite"),
                            .EstTerminee = LireEntier(lecteur, "EstTerminee") = 1})
                    End While
                End Using
            End Using
        End Using
        Return taches
    End Function

    ''' <summary>F4.5 : tâches non terminées à rendre dans les « heures » prochaines heures (retards compris).</summary>
    Public Function ListerARendre(heures As Integer) As List(Of Tache)
        Dim limite As Date = Date.Now.AddHours(heures).Date
        Return ListerTout().Where(Function(t) Not t.EstTerminee AndAlso t.DateLimite.Date <= limite).ToList()
    End Function

    Public Function Ajouter(t As Tache) As Integer
        t.Id = Inserer("INSERT INTO Tache (UtilisateurId, MatiereId, Titre, TypeTache, DateLimite, Priorite, EstTerminee) " &
                       "VALUES (@u, @m, @titre, @type, @date, @priorite, @terminee)",
                       Param("@u", Session.IdUtilisateur), Param("@m", t.MatiereId), Param("@titre", t.Titre),
                       Param("@type", t.TypeTache), Param("@date", TexteDate(t.DateLimite)),
                       Param("@priorite", t.Priorite), Param("@terminee", If(t.EstTerminee, 1, 0)))
        Return t.Id
    End Function

    Public Sub Modifier(t As Tache)
        ExecuterNonRequete("UPDATE Tache SET MatiereId = @m, Titre = @titre, TypeTache = @type, DateLimite = @date, " &
                           "Priorite = @priorite, EstTerminee = @terminee WHERE Id = @id AND UtilisateurId = @u",
                           Param("@m", t.MatiereId), Param("@titre", t.Titre), Param("@type", t.TypeTache),
                           Param("@date", TexteDate(t.DateLimite)), Param("@priorite", t.Priorite),
                           Param("@terminee", If(t.EstTerminee, 1, 0)), Param("@id", t.Id), Param("@u", Session.IdUtilisateur))
    End Sub

    ''' <summary>F4.2 : cocher / décocher « terminée ».</summary>
    Public Sub MarquerTerminee(id As Integer, estTerminee As Boolean)
        ExecuterNonRequete("UPDATE Tache SET EstTerminee = @terminee WHERE Id = @id AND UtilisateurId = @u",
                           Param("@terminee", If(estTerminee, 1, 0)), Param("@id", id), Param("@u", Session.IdUtilisateur))
    End Sub

    Public Sub Supprimer(id As Integer)
        ExecuterNonRequete("DELETE FROM Tache WHERE Id = @id AND UtilisateurId = @u",
                           Param("@id", id), Param("@u", Session.IdUtilisateur))
    End Sub

End Module
