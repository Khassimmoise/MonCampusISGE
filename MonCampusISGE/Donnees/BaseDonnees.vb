Imports System.Globalization
Imports Microsoft.Data.Sqlite

''' <summary>
''' Connexion à la base SQLite et petites fonctions de lecture communes à tous les repositories.
''' C'est le SEUL endroit qui connaît le chemin du fichier moncampus.db.
''' </summary>
Public Module BaseDonnees

    Public Const FORMAT_DATE As String = "yyyy-MM-dd"

    ' La base est rangée dans le dossier AppData de l'utilisateur Windows
    Public ReadOnly DossierApp As String =
        IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "MonCampusISGE")
    Public ReadOnly CheminBase As String = IO.Path.Combine(DossierApp, "moncampus.db")

    Public Function OuvrirConnexion() As SqliteConnection
        Dim cnx As New SqliteConnection($"Data Source={CheminBase}")
        cnx.Open()
        Using cmd As New SqliteCommand("PRAGMA foreign_keys = ON;", cnx)   ' active les clés étrangères
            cmd.ExecuteNonQuery()
        End Using
        Return cnx
    End Function

    ''' <summary>F0.1 : crée le dossier et toutes les tables au premier lancement.</summary>
    Public Sub Initialiser()
        IO.Directory.CreateDirectory(DossierApp)
        Dim script As String = LireScript()
        Using cnx As SqliteConnection = OuvrirConnexion()
            Using cmd As New SqliteCommand(script, cnx)
                cmd.ExecuteNonQuery()   ' exécute toutes les instructions du script
            End Using
        End Using
    End Sub

    ''' <summary>Lit Donnees\schema.sql à côté du .exe ; à défaut, la copie intégrée au programme.</summary>
    Private Function LireScript() As String
        Dim chemin As String = IO.Path.Combine(AppContext.BaseDirectory, "Donnees", "schema.sql")
        If IO.File.Exists(chemin) Then Return IO.File.ReadAllText(chemin)
        Using flux As IO.Stream = GetType(BaseDonnees).Assembly.GetManifestResourceStream("schema.sql")
            If flux Is Nothing Then Throw New IO.FileNotFoundException("Script de la base introuvable.", chemin)
            Using lecteur As New IO.StreamReader(flux)
                Return lecteur.ReadToEnd()
            End Using
        End Using
    End Function

    ''' <summary>Libère le fichier (pools de connexions) avant une copie ou une restauration.</summary>
    Public Sub LibererFichier()
        SqliteConnection.ClearAllPools()
    End Sub

    ' ------------------------------------------------------------------
    '  Exécution de requêtes paramétrées (jamais de concaténation de saisie !)
    ' ------------------------------------------------------------------

    ''' <summary>Crée un paramètre ; Nothing devient NULL en base.</summary>
    Public Function Param(nom As String, valeur As Object) As SqliteParameter
        Return New SqliteParameter(nom, If(valeur, DBNull.Value))
    End Function

    Public Function ExecuterNonRequete(sql As String, ParamArray parametres As SqliteParameter()) As Integer
        Using cnx As SqliteConnection = OuvrirConnexion()
            Using cmd As New SqliteCommand(sql, cnx)
                For Each p As SqliteParameter In parametres
                    cmd.Parameters.Add(p)
                Next
                Return cmd.ExecuteNonQuery()
            End Using
        End Using
    End Function

    Public Function ExecuterScalaire(sql As String, ParamArray parametres As SqliteParameter()) As Object
        Using cnx As SqliteConnection = OuvrirConnexion()
            Using cmd As New SqliteCommand(sql, cnx)
                For Each p As SqliteParameter In parametres
                    cmd.Parameters.Add(p)
                Next
                Return cmd.ExecuteScalar()
            End Using
        End Using
    End Function

    ''' <summary>INSERT suivi de « SELECT last_insert_rowid() » : renvoie l'Id créé.</summary>
    Public Function Inserer(sql As String, ParamArray parametres As SqliteParameter()) As Integer
        ' changes() = 0 : rien n'a été inséré (ex. matière d'un autre utilisateur) → on refuse.
        Dim resultat As Object = ExecuterScalaire(sql & "; SELECT CASE WHEN changes() > 0 THEN last_insert_rowid() ELSE 0 END;", parametres)
        Dim id As Integer = Convert.ToInt32(resultat)
        If id = 0 Then Throw New InvalidOperationException("L'enregistrement a été refusé par la base de données.")
        Return id
    End Function

    ' ------------------------------------------------------------------
    '  Lecture des colonnes par leur nom
    ' ------------------------------------------------------------------

    Public Function LireTexte(lecteur As SqliteDataReader, colonne As String) As String
        Dim i As Integer = lecteur.GetOrdinal(colonne)
        Return If(lecteur.IsDBNull(i), "", lecteur.GetString(i))
    End Function

    Public Function LireEntier(lecteur As SqliteDataReader, colonne As String) As Integer
        Return lecteur.GetInt32(lecteur.GetOrdinal(colonne))
    End Function

    Public Function LireEntierOuRien(lecteur As SqliteDataReader, colonne As String) As Integer?
        Dim i As Integer = lecteur.GetOrdinal(colonne)
        If lecteur.IsDBNull(i) Then Return Nothing
        Return lecteur.GetInt32(i)
    End Function

    Public Function LireReel(lecteur As SqliteDataReader, colonne As String) As Double
        Return lecteur.GetDouble(lecteur.GetOrdinal(colonne))
    End Function

    Public Function LireDate(lecteur As SqliteDataReader, colonne As String) As Date
        Return Date.ParseExact(LireTexte(lecteur, colonne), FORMAT_DATE, CultureInfo.InvariantCulture)
    End Function

    ''' <summary>Date → texte « yyyy-MM-dd » (ordre chronologique = ordre alphabétique).</summary>
    Public Function TexteDate(d As Date) As String
        Return d.ToString(FORMAT_DATE, CultureInfo.InvariantCulture)
    End Function

End Module
