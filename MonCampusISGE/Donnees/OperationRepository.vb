Imports Microsoft.Data.Sqlite

''' <summary>Accès à la table Operation. Chaque ligne devient un Revenu ou une Depense (Operation.Creer).</summary>
Public Module OperationRepository

    ''' <summary>Opérations d'un mois donné, triées par date.</summary>
    Public Function ListerParMois(annee As Integer, mois As Integer) As List(Of Operation)
        Dim debut As New Date(annee, mois, 1)
        Return ListerEntre(debut, debut.AddMonths(1).AddDays(-1))
    End Function

    Public Function ListerEntre(debut As Date, fin As Date) As List(Of Operation)
        Dim operations As New List(Of Operation)
        Dim sql As String = "SELECT * FROM Operation WHERE UtilisateurId = @u AND DateOp BETWEEN @debut AND @fin ORDER BY DateOp, Id"
        Using cnx As SqliteConnection = OuvrirConnexion()
            Using cmd As New SqliteCommand(sql, cnx)
                cmd.Parameters.AddWithValue("@u", Session.IdUtilisateur)
                cmd.Parameters.AddWithValue("@debut", TexteDate(debut))
                cmd.Parameters.AddWithValue("@fin", TexteDate(fin))
                Using lecteur As SqliteDataReader = cmd.ExecuteReader()
                    While lecteur.Read()
                        Dim op As Operation = Operation.Creer(LireTexte(lecteur, "Sens"))
                        op.Id = LireEntier(lecteur, "Id")
                        op.UtilisateurId = LireEntier(lecteur, "UtilisateurId")
                        op.DateOp = LireDate(lecteur, "DateOp")
                        op.Categorie = LireTexte(lecteur, "Categorie")
                        op.Libelle = LireTexte(lecteur, "Libelle")
                        op.Montant = LireEntier(lecteur, "Montant")
                        operations.Add(op)
                    End While
                End Using
            End Using
        End Using
        Return operations
    End Function

    Public Function Ajouter(op As Operation) As Integer
        op.Id = Inserer("INSERT INTO Operation (UtilisateurId, DateOp, Sens, Categorie, Libelle, Montant) " &
                        "VALUES (@u, @date, @sens, @categorie, @libelle, @montant)",
                        Param("@u", Session.IdUtilisateur), Param("@date", TexteDate(op.DateOp)), Param("@sens", op.Sens),
                        Param("@categorie", op.Categorie), Param("@libelle", op.Libelle), Param("@montant", CLng(op.Montant)))
        Return op.Id
    End Function

    Public Sub Modifier(op As Operation)
        ExecuterNonRequete("UPDATE Operation SET DateOp = @date, Sens = @sens, Categorie = @categorie, Libelle = @libelle, " &
                           "Montant = @montant WHERE Id = @id AND UtilisateurId = @u",
                           Param("@date", TexteDate(op.DateOp)), Param("@sens", op.Sens), Param("@categorie", op.Categorie),
                           Param("@libelle", op.Libelle), Param("@montant", CLng(op.Montant)),
                           Param("@id", op.Id), Param("@u", Session.IdUtilisateur))
    End Sub

    Public Sub Supprimer(id As Integer)
        ExecuterNonRequete("DELETE FROM Operation WHERE Id = @id AND UtilisateurId = @u",
                           Param("@id", id), Param("@u", Session.IdUtilisateur))
    End Sub

End Module
