''' <summary>
''' Crée le compte de démonstration exigé (§ 3.3) : demo / Demo2026!
''' Les dates sont calculées à partir d'aujourd'hui : le jour de la soutenance,
''' il y aura toujours des tâches en retard, des tâches cette semaine, etc.
''' </summary>
Public Module DonneesDemo

    Public Const IDENTIFIANT_DEMO As String = "demo"
    Public Const MOT_DE_PASSE_DEMO As String = "Demo2026!"

    Public Sub CreerSiAbsent()
        If UtilisateurRepository.IdentifiantExiste(IDENTIFIANT_DEMO) Then Return

        Dim demo As New Utilisateur With {
            .Nom = "Sawadogo", .Prenom = "Awa", .Filiere = "Génie Électrique", .Niveau = "IC3",
            .Identifiant = IDENTIFIANT_DEMO, .MotDePasseHache = Securite.Hacher(MOT_DE_PASSE_DEMO),
            .BudgetMensuel = 60000}
        UtilisateurRepository.Ajouter(demo)

        ' Les repositories travaillent pour « l'utilisateur connecté » : on se connecte le temps du remplissage.
        Session.Ouvrir(demo)
        Try
            Dim matieres As Dictionary(Of String, Matiere) = CreerMatieres()
            CreerNotes(matieres)
            CreerCours(matieres)
            CreerTaches(matieres)
            CreerOperations()
            CreerContacts()
        Finally
            Session.Fermer()
        End Try
    End Sub

    Private Function CreerMatieres() As Dictionary(Of String, Matiere)
        Dim donnees As (Libelle As String, Coef As Integer, Poids As Double, Enseignant As String, Couleur As String)() = {
            ("Électronique", 4, 0.6, "M. KABORÉ", "#1E5BC6"),
            ("Électrotechnique", 4, 0.6, "Mme OUÉDRAOGO", "#1B7F3B"),
            ("Mathématiques appliquées", 3, 0.6, "M. TRAORÉ", "#D4A017"),
            ("Programmation VB.NET", 3, 0.5, "M. SAGA", "#B22222"),
            ("Automatismes industriels", 3, 0.6, "M. ZONGO", "#7A1F3D"),
            ("Machines électriques", 2, 0.6, "Mme COMPAORÉ", "#E07B24"),
            ("Anglais technique", 1, 0.4, "Mme SANOU", "#2E8B8B"),
            ("Techniques d'expression", 1, 0.5, "M. ILBOUDO", "#8B5A2B")}

        Dim matieres As New Dictionary(Of String, Matiere)
        For Each d In donnees
            Dim m As New Matiere With {.Libelle = d.Libelle, .Coefficient = d.Coef, .PoidsExamen = d.Poids,
                                       .Enseignant = d.Enseignant, .Couleur = d.Couleur}
            MatiereRepository.Ajouter(m)
            matieres.Add(d.Libelle, m)
        Next
        Return matieres
    End Function

    Private Sub CreerNotes(matieres As Dictionary(Of String, Matiere))
        ' (matière, type, valeur, il y a combien de jours, commentaire)
        Dim donnees As (Matiere As String, TypeNote As String, Valeur As Double, IlYA As Integer, Commentaire As String)() = {
            ("Électronique", "Devoir", 9, 50, "TP diodes"),
            ("Électronique", "Devoir", 11, 25, "Devoir surveillé n°1"),
            ("Électrotechnique", "Devoir", 12.5, 55, ""),
            ("Électrotechnique", "Devoir", 14, 30, "Bon travail"),
            ("Électrotechnique", "Examen", 13, 5, "Examen partiel"),
            ("Mathématiques appliquées", "Devoir", 8, 58, "Suites et séries"),
            ("Mathématiques appliquées", "Devoir", 10.5, 40, ""),
            ("Mathématiques appliquées", "Devoir", 9, 28, "Intégrales"),
            ("Mathématiques appliquées", "Devoir", 12, 14, "Équations différentielles"),
            ("Mathématiques appliquées", "Examen", 11, 4, ""),
            ("Programmation VB.NET", "Devoir", 15, 52, "Application 2.3"),
            ("Programmation VB.NET", "Devoir", 16.5, 35, "Formulaires"),
            ("Programmation VB.NET", "Devoir", 17, 20, "POO"),
            ("Programmation VB.NET", "Devoir", 14, 8, "SQLite"),
            ("Automatismes industriels", "Devoir", 7, 45, "Grafcet"),
            ("Automatismes industriels", "Devoir", 8.5, 22, ""),
            ("Automatismes industriels", "Examen", 8, 3, "À rattraper"),
            ("Machines électriques", "Devoir", 11, 48, ""),
            ("Machines électriques", "Devoir", 12, 26, "Transformateurs"),
            ("Machines électriques", "Examen", 14, 6, ""),
            ("Anglais technique", "Devoir", 14, 44, "Oral"),
            ("Anglais technique", "Devoir", 15.5, 18, "Written test"),
            ("Anglais technique", "Examen", 16, 2, ""),
            ("Techniques d'expression", "Devoir", 13, 38, "Exposé"),
            ("Techniques d'expression", "Devoir", 12, 21, "Synthèse"),
            ("Techniques d'expression", "Devoir", 14, 10, "Lettre de motivation")}

        For Each d In donnees
            NoteRepository.Ajouter(New Note With {.MatiereId = matieres(d.Matiere).Id, .TypeNote = d.TypeNote,
                                                  .Valeur = d.Valeur, .DateNote = Date.Today.AddDays(-d.IlYA),
                                                  .Commentaire = d.Commentaire})
        Next
    End Sub

    Private Sub CreerCours(matieres As Dictionary(Of String, Matiere))
        Dim donnees As (Matiere As String, Jour As Integer, Debut As String, Fin As String, Salle As String)() = {
            ("Électronique", 1, "08:00", "10:00", "S101"),
            ("Mathématiques appliquées", 1, "10:00", "12:00", "S102"),
            ("Anglais technique", 1, "15:00", "17:00", "Labo langues"),
            ("Électrotechnique", 2, "08:00", "10:00", "Atelier 1"),
            ("Programmation VB.NET", 2, "10:00", "12:00", "Salle info 2"),
            ("Techniques d'expression", 2, "14:00", "16:00", "S103"),
            ("Automatismes industriels", 3, "08:00", "11:00", "Labo automatisme"),
            ("Machines électriques", 3, "14:00", "16:00", "Atelier 2"),
            ("Mathématiques appliquées", 4, "08:00", "10:00", "S102"),
            ("Électronique", 4, "10:00", "12:00", "Labo électronique"),
            ("Programmation VB.NET", 4, "15:00", "17:00", "Salle info 2"),
            ("Électrotechnique", 5, "08:00", "10:00", "S104"),
            ("Machines électriques", 5, "10:00", "12:00", "Atelier 2"),
            ("Automatismes industriels", 5, "14:00", "16:00", "Labo automatisme"),
            ("Anglais technique", 6, "08:00", "10:00", "S105"),
            ("Électronique", 6, "10:00", "12:00", "Labo électronique")}

        For Each d In donnees
            CoursRepository.Ajouter(New Cours With {.MatiereId = matieres(d.Matiere).Id, .Jour = d.Jour,
                                                    .HeureDebut = d.Debut, .HeureFin = d.Fin, .Salle = d.Salle})
        Next
    End Sub

    Private Sub CreerTaches(matieres As Dictionary(Of String, Matiere))
        ' Dans (jours) : négatif = dans le passé
        Dim donnees As (Titre As String, TypeTache As String, Matiere As String, Dans As Integer, Priorite As Integer, Terminee As Boolean)() = {
            ("Compte rendu TP redresseurs", "Devoir", "Électronique", -3, 3, False),
            ("Exercices série 4 (intégrales)", "Devoir", "Mathématiques appliquées", -1, 2, False),
            ("Exposé : l'énergie solaire au Burkina", "Exposé", "Techniques d'expression", 0, 3, False),
            ("Projet MonCampus : jalon J4", "Projet", "Programmation VB.NET", 1, 3, False),
            ("Devoir surveillé de machines", "Examen", "Machines électriques", 3, 3, False),
            ("Rapport TP Grafcet", "Devoir", "Automatismes industriels", 5, 2, False),
            ("Vocabulary quiz unit 6", "Devoir", "Anglais technique", 6, 1, False),
            ("Fiche de lecture", "Autre", "Techniques d'expression", 9, 1, False),
            ("Examen d'électrotechnique", "Examen", "Électrotechnique", 12, 3, False),
            ("Révision examen de maths", "Examen", "Mathématiques appliquées", 15, 2, False),
            ("Soutenance du projet de fin de module", "Projet", "Programmation VB.NET", 20, 3, False),
            ("TD transformateurs", "Devoir", "Électrotechnique", -6, 2, True),
            ("Exposé : histoire de l'électricité", "Exposé", "", -10, 2, True)}

        For Each d In donnees
            Dim t As New Tache With {.Titre = d.Titre, .TypeTache = d.TypeTache, .DateLimite = Date.Today.AddDays(d.Dans),
                                     .Priorite = d.Priorite, .EstTerminee = d.Terminee}
            If d.Matiere <> "" Then t.MatiereId = matieres(d.Matiere).Id
            TacheRepository.Ajouter(t)
        Next
    End Sub

    Private Sub CreerOperations()
        Dim debutMoisPrecedent As Date = New Date(Date.Today.Year, Date.Today.Month, 1).AddMonths(-1)
        Dim debutMois As Date = debutMoisPrecedent.AddMonths(1)

        ' (jour du mois, sens, catégorie, libellé, montant)
        Dim moisPrecedent As (Jour As Integer, Sens As String, Categorie As String, Libelle As String, Montant As Integer)() = {
            (1, "Revenu", "Famille", "Envoi des parents", 20000),
            (5, "Revenu", "Bourse", "Bourse FONER", 50000),
            (20, "Revenu", "Travail", "Cours à domicile", 10000),
            (1, "Depense", "Logement", "Part du loyer", 15000),
            (2, "Depense", "Transport", "Essence moto", 3000),
            (3, "Depense", "Repas", "Restaurant universitaire", 2000),
            (4, "Depense", "Internet / crédit", "Forfait internet 5 Go", 5000),
            (6, "Depense", "Fournitures / photocopies", "Photocopies TD", 1000),
            (8, "Depense", "Repas", "Riz gras", 1500),
            (9, "Depense", "Transport", "Essence moto", 3000),
            (11, "Depense", "Santé", "Pharmacie", 2500),
            (12, "Depense", "Repas", "Restaurant universitaire", 2000),
            (14, "Depense", "Loisirs", "Match au stade", 1000),
            (15, "Depense", "Fournitures / photocopies", "Cahiers et stylos", 1500),
            (16, "Depense", "Transport", "Essence moto", 3000),
            (18, "Depense", "Repas", "Tô et sauce", 1000),
            (19, "Depense", "Internet / crédit", "Crédit d'appel", 1000),
            (21, "Depense", "Famille", "Cadeau pour petit frère", 2500),
            (23, "Depense", "Transport", "Essence moto", 3000),
            (25, "Depense", "Repas", "Restaurant universitaire", 2000),
            (27, "Depense", "Loisirs", "Sortie entre amis", 2000),
            (28, "Depense", "Repas", "Brochettes", 1500)}

        Dim moisCourant As (Jour As Integer, Sens As String, Categorie As String, Libelle As String, Montant As Integer)() = {
            (1, "Revenu", "Famille", "Envoi des parents", 20000),
            (3, "Revenu", "Bourse", "Bourse FONER", 50000),
            (1, "Depense", "Logement", "Part du loyer", 15000),
            (1, "Depense", "Transport", "Essence moto", 3000),
            (2, "Depense", "Repas", "Restaurant universitaire", 2000),
            (2, "Depense", "Internet / crédit", "Forfait internet 5 Go", 5000),
            (3, "Depense", "Fournitures / photocopies", "Photocopies cours", 1500),
            (3, "Depense", "Repas", "Riz gras", 1500),
            (4, "Depense", "Transport", "Essence moto", 3000),
            (5, "Depense", "Santé", "Consultation", 2000),
            (6, "Depense", "Repas", "Restaurant universitaire", 2000),
            (7, "Depense", "Loisirs", "Cinéma", 1500),
            (8, "Depense", "Transport", "Essence moto", 3000),
            (9, "Depense", "Repas", "Tô et sauce", 1000),
            (10, "Depense", "Internet / crédit", "Crédit d'appel", 1000),
            (11, "Depense", "Famille", "Contribution baptême", 1500),
            (12, "Depense", "Repas", "Brochettes", 1500),
            (13, "Depense", "Fournitures / photocopies", "Impression rapport", 500)}

        AjouterOperations(moisPrecedent, debutMoisPrecedent, 31)
        ' RG5.3 : aucune date future → on ramène les jours au plus tard à aujourd'hui.
        AjouterOperations(moisCourant, debutMois, Date.Today.Day)
    End Sub

    Private Sub AjouterOperations(donnees As (Jour As Integer, Sens As String, Categorie As String, Libelle As String, Montant As Integer)(),
                                  debutMois As Date, jourMax As Integer)
        Dim nbJours As Integer = Date.DaysInMonth(debutMois.Year, debutMois.Month)
        For Each d In donnees
            Dim jour As Integer = Math.Min(Math.Min(d.Jour, jourMax), nbJours)
            Dim op As Operation = Operation.Creer(d.Sens)
            op.DateOp = debutMois.AddDays(jour - 1)
            op.Categorie = d.Categorie
            op.Libelle = d.Libelle
            op.Montant = d.Montant
            OperationRepository.Ajouter(op)
        Next
    End Sub

    Private Sub CreerContacts()
        Dim donnees As (Nom As String, Prenom As String, Telephone As String, Email As String, Filiere As String)() = {
            ("Ouedraogo", "Ali", "70112233", "ali.ouedraogo@exemple.bf", "Génie Électrique"),
            ("Ouedraogo", "Salimata", "76223344", "", "Génie Électrique"),
            ("Ouedraogo", "Issouf", "65334455", "issouf.o@exemple.bf", "Électrotechnique"),
            ("Kabore", "Mariam", "71445566", "mariam.kabore@exemple.bf", "Génie Électrique"),
            ("Zongo", "Boukary", "78556677", "", "Informatique Industrielle"),
            ("Traore", "Fatoumata", "70667788", "fatou.traore@exemple.bf", "Génie Électrique"),
            ("Compaore", "Rasmané", "66778899", "", "Énergies Renouvelables"),
            ("Nikiema", "Aïcha", "75889900", "aicha.nikiema@exemple.bf", "Génie Électrique"),
            ("Yameogo", "Paul", "70990011", "", "Électrotechnique"),
            ("Konate", "Moussa", "77001122", "moussa.konate@exemple.bf", "Télécommunications"),
            ("Ouattara", "Awa", "64112244", "", "Génie Électrique"),
            ("Some", "Ernest", "70223355", "ernest.some@exemple.bf", "Énergies Renouvelables"),
            ("Diallo", "Hawa", "76334466", "", "Génie Électrique"),
            ("Ilboudo", "Jean", "65445577", "jean.ilboudo@exemple.bf", "Informatique Industrielle"),
            ("Bance", "Clarisse", "71556688", "clarisse.bance@exemple.bf", "Génie Électrique"),
            ("Sawadogo", "Hamidou", "73667799", "", "Électronique")}

        For Each d In donnees
            ContactRepository.Ajouter(New Contact With {.Nom = d.Nom, .Prenom = d.Prenom, .Telephone = d.Telephone,
                                                        .Email = d.Email, .Filiere = d.Filiere})
        Next
    End Sub

End Module
