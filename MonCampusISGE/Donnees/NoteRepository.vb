Imports Microsoft.Data.Sqlite

''' <summary>Accès à la table Note. Une note appartient à une matière, qui appartient à l'utilisateur.</summary>
Public Module NoteRepository

    ' Sous-requête réutilisée : les matières de l'utilisateur connecté (RG0.4)
    Private Const MES_MATIERES As String = "(SELECT Id FROM Matiere WHERE UtilisateurId = @u)"

    ''' <summary>Toutes les notes de l'utilisateur (pour les moyennes).</summary>
    Public Function ListerToutes() As List(Of Note)
        Return Lister($"SELECT * FROM Note WHERE MatiereId IN {MES_MATIERES} ORDER BY DateNote", 0)
    End Function

    Public Function ListerParMatiere(matiereId As Integer) As List(Of Note)
        Return Lister($"SELECT * FROM Note WHERE MatiereId = @m AND MatiereId IN {MES_MATIERES} ORDER BY TypeNote DESC, DateNote", matiereId)
    End Function

    Private Function Lister(sql As String, matiereId As Integer) As List(Of Note)
        Dim notes As New List(Of Note)
        Using cnx As SqliteConnection = OuvrirConnexion()
            Using cmd As New SqliteCommand(sql, cnx)
                cmd.Parameters.AddWithValue("@u", Session.IdUtilisateur)
                cmd.Parameters.AddWithValue("@m", matiereId)
                Using lecteur As SqliteDataReader = cmd.ExecuteReader()
                    While lecteur.Read()
                        notes.Add(New Note With {
                            .Id = LireEntier(lecteur, "Id"),
                            .MatiereId = LireEntier(lecteur, "MatiereId"),
                            .TypeNote = LireTexte(lecteur, "TypeNote"),
                            .Valeur = LireReel(lecteur, "Valeur"),
                            .DateNote = LireDate(lecteur, "DateNote"),
                            .Commentaire = LireTexte(lecteur, "Commentaire")})
                    End While
                End Using
            End Using
        End Using
        Return notes
    End Function

    Public Function Ajouter(n As Note) As Integer
        n.Id = Inserer($"INSERT INTO Note (MatiereId, TypeNote, Valeur, DateNote, Commentaire) " &
                       $"SELECT @m, @type, @valeur, @date, @commentaire WHERE @m IN {MES_MATIERES}",
                       Param("@m", n.MatiereId), Param("@type", n.TypeNote), Param("@valeur", n.Valeur),
                       Param("@date", TexteDate(n.DateNote)), Param("@commentaire", n.Commentaire),
                       Param("@u", Session.IdUtilisateur))
        Return n.Id
    End Function

    Public Sub Modifier(n As Note)
        ExecuterNonRequete($"UPDATE Note SET TypeNote = @type, Valeur = @valeur, DateNote = @date, Commentaire = @commentaire " &
                           $"WHERE Id = @id AND MatiereId IN {MES_MATIERES}",
                           Param("@type", n.TypeNote), Param("@valeur", n.Valeur), Param("@date", TexteDate(n.DateNote)),
                           Param("@commentaire", n.Commentaire), Param("@id", n.Id), Param("@u", Session.IdUtilisateur))
    End Sub

    Public Sub Supprimer(id As Integer)
        ExecuterNonRequete($"DELETE FROM Note WHERE Id = @id AND MatiereId IN {MES_MATIERES}",
                           Param("@id", id), Param("@u", Session.IdUtilisateur))
    End Sub

    ''' <summary>RG3.2 : au plus une note d'examen par matière.</summary>
    Public Function ExamenExiste(matiereId As Integer, Optional idExclu As Integer = 0) As Boolean
        Dim nb As Object = ExecuterScalaire("SELECT COUNT(*) FROM Note WHERE MatiereId = @m AND TypeNote = 'Examen' AND Id <> @id",
                                            Param("@m", matiereId), Param("@id", idExclu))
        Return Convert.ToInt32(nb) > 0
    End Function

End Module
