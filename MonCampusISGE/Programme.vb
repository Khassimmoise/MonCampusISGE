''' <summary>
''' Point d'entrée de l'application (Sub Main).
''' 1. Prépare la gestion globale des erreurs (F7.4).
''' 2. Crée la base au premier lancement (F0.1) et le compte de démonstration.
''' 3. Boucle Connexion → Accueil : la déconnexion (F0.6) ramène à l'écran de connexion.
''' </summary>
Public Module Programme

    <STAThread>
    Public Sub Main()
        ' Affichage à la française partout : 13,33 ; 60 000 FCFA ; lundi 4 décembre…
        Dim francais As New Globalization.CultureInfo("fr-FR")
        Globalization.CultureInfo.DefaultThreadCurrentCulture = francais
        Globalization.CultureInfo.DefaultThreadCurrentUICulture = francais
        Threading.Thread.CurrentThread.CurrentCulture = francais
        Threading.Thread.CurrentThread.CurrentUICulture = francais

        Application.SetHighDpiMode(HighDpiMode.SystemAware)   ' (.NET 6+) netteté sur les écrans haute résolution
        Application.EnableVisualStyles()
        Application.SetCompatibleTextRenderingDefault(False)

        ' Aucune erreur ne doit faire planter l'application : on l'écrit dans le journal et on prévient poliment.
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException)
        AddHandler Application.ThreadException, Sub(sender, e) Journal.Signaler(e.Exception, "Une erreur inattendue s'est produite.")
        AddHandler AppDomain.CurrentDomain.UnhandledException,
            Sub(sender, e) Journal.Ecrire(TryCast(e.ExceptionObject, Exception), "Erreur fatale")

        Try
            BaseDonnees.Initialiser()
            DonneesDemo.CreerSiAbsent()
            Preferences.Charger()
        Catch ex As Exception
            Journal.Signaler(ex, "Impossible de préparer la base de données. L'application va se fermer.")
            Return
        End Try

        Do
            Using connexion As New FrmConnexion()
                If connexion.ShowDialog() <> DialogResult.OK Then Exit Do
            End Using
            Dim seDeconnecter As Boolean
            Using accueil As New FrmAccueil()
                Application.Run(accueil)
                seDeconnecter = accueil.Deconnexion
            End Using
            Session.Fermer()
            If Not seDeconnecter Then Exit Do
        Loop
    End Sub

End Module
