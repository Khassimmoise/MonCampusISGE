''' <summary>
''' Journal des erreurs (F7.4) : chaque erreur imprévue est écrite dans journal.txt
''' (dossier de l'application) puis affichée poliment à l'utilisateur.
''' </summary>
Public Module Journal

    Public ReadOnly Property CheminJournal As String
        Get
            Return IO.Path.Combine(BaseDonnees.DossierApp, "journal.txt")
        End Get
    End Property

    Public Sub Ecrire(ex As Exception, Optional contexte As String = "")
        Try
            IO.Directory.CreateDirectory(BaseDonnees.DossierApp)
            Dim utilisateur As String = If(Session.EstConnecte, Session.UtilisateurConnecte.Identifiant, "-")
            Dim ligne As String = $"[{Date.Now:yyyy-MM-dd HH:mm:ss}] ({utilisateur}) {contexte}{Environment.NewLine}" &
                                  $"{ex.GetType().Name} : {ex.Message}{Environment.NewLine}{ex.StackTrace}{Environment.NewLine}" &
                                  New String("-"c, 70) & Environment.NewLine
            IO.File.AppendAllText(CheminJournal, ligne)
        Catch
            ' Le journal ne doit jamais provoquer lui-même une erreur.
        End Try
    End Sub

    ''' <summary>Écrit l'erreur dans le journal puis affiche un message poli.</summary>
    Public Sub Signaler(ex As Exception, message As String)
        Ecrire(ex, message)
        MessageBox.Show($"{message}{Environment.NewLine}{Environment.NewLine}Détail : {ex.Message}{Environment.NewLine}" &
                        "(L'erreur a été enregistrée dans le fichier journal.txt.)",
                        "MonCampus ISGE", MessageBoxButtons.OK, MessageBoxIcon.Warning)
    End Sub

End Module
