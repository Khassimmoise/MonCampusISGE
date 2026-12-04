Imports Microsoft.Data.Sqlite

''' <summary>Accès à la table Cours (jointure avec Matiere pour le libellé, la couleur et l'utilisateur).</summary>
Public Module CoursRepository

    Public Function ListerTout() As List(Of Cours)
        Dim liste As New List(Of Cours)
        Dim sql As String = "SELECT c.*, m.Libelle, m.Couleur FROM Cours c JOIN Matiere m ON m.Id = c.MatiereId " &
                            "WHERE m.UtilisateurId = @u ORDER BY c.Jour, c.HeureDebut"
        Using cnx As SqliteConnection = OuvrirConnexion()
            Using cmd As New SqliteCommand(sql, cnx)
                cmd.Parameters.AddWithValue("@u", Session.IdUtilisateur)
                Using lecteur As SqliteDataReader = cmd.ExecuteReader()
                    While lecteur.Read()
                        liste.Add(New Cours With {
                            .Id = LireEntier(lecteur, "Id"),
                            .MatiereId = LireEntier(lecteur, "MatiereId"),
                            .Jour = LireEntier(lecteur, "Jour"),
                            .HeureDebut = LireTexte(lecteur, "HeureDebut"),
                            .HeureFin = LireTexte(lecteur, "HeureFin"),
                            .Salle = LireTexte(lecteur, "Salle"),
                            .LibelleMatiere = LireTexte(lecteur, "Libelle"),
                            .CouleurMatiere = LireTexte(lecteur, "Couleur")})
                    End While
                End Using
            End Using
        End Using
        Return liste
    End Function

    Public Function Ajouter(c As Cours) As Integer
        c.Id = Inserer("INSERT INTO Cours (MatiereId, Jour, HeureDebut, HeureFin, Salle) " &
                       "SELECT @m, @jour, @debut, @fin, @salle WHERE @m IN (SELECT Id FROM Matiere WHERE UtilisateurId = @u)",
                       Param("@m", c.MatiereId), Param("@jour", c.Jour), Param("@debut", c.HeureDebut),
                       Param("@fin", c.HeureFin), Param("@salle", c.Salle), Param("@u", Session.IdUtilisateur))
        Return c.Id
    End Function

    Public Sub Modifier(c As Cours)
        ExecuterNonRequete("UPDATE Cours SET MatiereId = @m, Jour = @jour, HeureDebut = @debut, HeureFin = @fin, Salle = @salle " &
                           "WHERE Id = @id AND MatiereId IN (SELECT Id FROM Matiere WHERE UtilisateurId = @u) " &
                           "AND @m IN (SELECT Id FROM Matiere WHERE UtilisateurId = @u)",
                           Param("@m", c.MatiereId), Param("@jour", c.Jour), Param("@debut", c.HeureDebut),
                           Param("@fin", c.HeureFin), Param("@salle", c.Salle), Param("@id", c.Id), Param("@u", Session.IdUtilisateur))
    End Sub

    Public Sub Supprimer(id As Integer)
        ExecuterNonRequete("DELETE FROM Cours WHERE Id = @id AND MatiereId IN (SELECT Id FROM Matiere WHERE UtilisateurId = @u)",
                           Param("@id", id), Param("@u", Session.IdUtilisateur))
    End Sub

    ''' <summary>
    ''' RG2.2 : deux cours se chevauchent si début1 &lt; fin2 ET fin1 &gt; début2 (même jour).
    ''' Renvoie la description du cours en conflit, ou Nothing s'il n'y en a pas.
    ''' </summary>
    Public Function TrouverChevauchement(jour As Integer, debut As String, fin As String,
                                         Optional idExclu As Integer = 0) As String
        Dim sql As String = "SELECT m.Libelle, c.HeureDebut, c.HeureFin FROM Cours c JOIN Matiere m ON m.Id = c.MatiereId " &
                            "WHERE m.UtilisateurId = @u AND c.Jour = @jour AND c.Id <> @id " &
                            "AND c.HeureDebut < @fin AND c.HeureFin > @debut LIMIT 1"
        Using cnx As SqliteConnection = OuvrirConnexion()
            Using cmd As New SqliteCommand(sql, cnx)
                cmd.Parameters.AddWithValue("@u", Session.IdUtilisateur)
                cmd.Parameters.AddWithValue("@jour", jour)
                cmd.Parameters.AddWithValue("@id", idExclu)        ' en modification : ignorer le cours lui-même
                cmd.Parameters.AddWithValue("@debut", debut)
                cmd.Parameters.AddWithValue("@fin", fin)
                Using lecteur As SqliteDataReader = cmd.ExecuteReader()
                    If lecteur.Read() Then
                        Return $"{LireTexte(lecteur, "Libelle")} ({LireTexte(lecteur, "HeureDebut")}-{LireTexte(lecteur, "HeureFin")})"
                    End If
                End Using
            End Using
        End Using
        Return Nothing
    End Function

    Public Function ChevaucheUnCours(jour As Integer, debut As String, fin As String,
                                     Optional idExclu As Integer = 0) As Boolean
        Return TrouverChevauchement(jour, debut, fin, idExclu) IsNot Nothing
    End Function

End Module
