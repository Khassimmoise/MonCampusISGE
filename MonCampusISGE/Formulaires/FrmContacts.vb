Imports System.Text

''' <summary>
''' M6 — Annuaire de la promotion : liste, recherche instantanée (F6.2), export CSV (F6.3)
''' et import d'un fichier du délégué avec rapport (bonus F6.4).
''' </summary>
Public Class FrmContacts

    Private contacts As New List(Of Contact)

    Private Sub FrmContacts_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ConfigurerGrille()
        ChargerContacts()
    End Sub

    Private Sub ConfigurerGrille()
        dgvContacts.AutoGenerateColumns = False
        dgvContacts.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colNom", .HeaderText = "Nom", .FillWeight = 20})
        dgvContacts.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colPrenom", .HeaderText = "Prénom", .FillWeight = 18})
        dgvContacts.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colTelephone", .HeaderText = "Téléphone", .FillWeight = 15})
        dgvContacts.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colEmail", .HeaderText = "E-mail", .FillWeight = 27})
        dgvContacts.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colFiliere", .HeaderText = "Filière", .FillWeight = 20})
    End Sub

    Private Sub ChargerContacts()
        Try
            contacts = ContactRepository.ListerTout()
        Catch ex As Exception
            Journal.Signaler(ex, "Impossible de charger l'annuaire.")
        End Try
        AfficherContacts()
    End Sub

    ''' <summary>F6.2 : filtre pendant la frappe sur le nom, le prénom ou le téléphone.</summary>
    Private Sub AfficherContacts()
        Dim mot As String = txtRecherche.Text.Trim().ToUpper()
        Dim chiffres As String = mot.Replace(" ", "")
        Dim resultat As List(Of Contact) = contacts.Where(Function(c) mot = "" OrElse
                                                              c.Nom.ToUpper().Contains(mot) OrElse
                                                              c.Prenom.ToUpper().Contains(mot) OrElse
                                                              (chiffres <> "" AndAlso c.Telephone.Contains(chiffres))).ToList()
        dgvContacts.Rows.Clear()
        For Each c As Contact In resultat
            Dim indice As Integer = dgvContacts.Rows.Add(c.Nom, c.Prenom, c.TelephoneAffiche, c.Email, c.Filiere)
            dgvContacts.Rows(indice).Tag = c
        Next
        dgvContacts.ClearSelection()
        lblNombre.Text = If(mot = "", $"{contacts.Count} contact(s)", $"{resultat.Count} contact(s) trouvé(s) sur {contacts.Count}")
    End Sub

    Private Sub txtRecherche_TextChanged(sender As Object, e As EventArgs) Handles txtRecherche.TextChanged
        AfficherContacts()
    End Sub

    Private Function ContactSelectionne() As Contact
        If dgvContacts.CurrentRow Is Nothing OrElse Not dgvContacts.CurrentRow.Selected Then Return Nothing
        Return TryCast(dgvContacts.CurrentRow.Tag, Contact)
    End Function

    Private Sub OuvrirSaisie(c As Contact)
        Using f As New FrmContact()
            f.ContactAModifier = c
            If f.ShowDialog(Me) = DialogResult.OK Then
                ChargerContacts()
                Notification.Afficher(Me, If(c Is Nothing, "Contact ajouté.", "Contact modifié."))
            End If
        End Using
    End Sub

    Private Sub btnAjouter_Click(sender As Object, e As EventArgs) Handles btnAjouter.Click
        OuvrirSaisie(Nothing)
    End Sub

    Private Sub btnModifier_Click(sender As Object, e As EventArgs) Handles btnModifier.Click
        Dim c As Contact = ContactSelectionne()
        If c Is Nothing Then
            MessageBox.Show("Sélectionnez d'abord un contact.", "Annuaire", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        OuvrirSaisie(c)
    End Sub

    Private Sub dgvContacts_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvContacts.CellDoubleClick
        If e.RowIndex < 0 Then Return
        Dim c = TryCast(dgvContacts.Rows(e.RowIndex).Tag, Contact)
        If c IsNot Nothing Then OuvrirSaisie(c)
    End Sub

    Private Sub btnSupprimer_Click(sender As Object, e As EventArgs) Handles btnSupprimer.Click
        Dim c As Contact = ContactSelectionne()
        If c Is Nothing Then Return
        If Not Saisie.Confirmer($"Supprimer {c.NomComplet} de l'annuaire ?") Then Return
        Try
            ContactRepository.Supprimer(c.Id)
            ChargerContacts()
            Notification.Afficher(Me, "Contact supprimé.", TypeNotification.Info)
        Catch ex As Exception
            Journal.Signaler(ex, "Le contact n'a pas pu être supprimé.")
        End Try
    End Sub

    ''' <summary>F6.3 : export CSV (séparateur « ; », UTF-8) lisible directement dans Excel.</summary>
    Private Sub btnExporterCsv_Click(sender As Object, e As EventArgs) Handles btnExporterCsv.Click
        If dlgExporter.ShowDialog(Me) <> DialogResult.OK Then Return
        Try
            ExportCsv.Exporter(dlgExporter.FileName, "Nom;Prénom;Téléphone;E-mail;Filière", contacts.Cast(Of IExportableCsv)())
            Notification.Afficher(Me, $"{contacts.Count} contact(s) exporté(s) vers {IO.Path.GetFileName(dlgExporter.FileName)}.")
        Catch ex As IO.IOException
            Journal.Signaler(ex, "Le fichier n'a pas pu être écrit. Est-il ouvert dans Excel ? Fermez-le puis réessayez.")
        Catch ex As Exception
            Journal.Signaler(ex, "L'export a échoué.")
        End Try
    End Sub

    ''' <summary>
    ''' Bonus F6.4 : import d'un CSV « Nom;Prénom;Téléphone;E-mail;Filière ».
    ''' Les lignes invalides et les numéros déjà connus sont ignorés, puis un rapport est affiché.
    ''' </summary>
    Private Sub btnImporterCsv_Click(sender As Object, e As EventArgs) Handles btnImporterCsv.Click
        If dlgImporter.ShowDialog(Me) <> DialogResult.OK Then Return
        Dim nbImportes As Integer = 0
        Dim raisons As New List(Of String)
        Try
            Dim lignes As String() = LireFichierTexte(dlgImporter.FileName).Split({vbCrLf, vbLf}, StringSplitOptions.RemoveEmptyEntries)
            If lignes.Length = 0 Then Return
            Dim separateur As Char = If(lignes(0).Contains(";"c), ";"c, ","c)
            Dim telephonesVus As New HashSet(Of String)(contacts.Select(Function(c) c.Telephone))

            For i As Integer = 0 To lignes.Length - 1
                Dim champs As List(Of String) = ExportCsv.Decouper(lignes(i), separateur)
                If i = 0 AndAlso champs(0).Trim().ToUpper() = "NOM" Then Continue For     ' ligne d'en-tête
                Try
                    If champs.Count < 3 Then Throw New ArgumentException("colonnes manquantes")
                    Dim c As New Contact With {
                        .Nom = champs(0), .Prenom = champs(1).Trim(), .Telephone = champs(2),
                        .Email = If(champs.Count > 3, champs(3), ""), .Filiere = If(champs.Count > 4, champs(4).Trim(), "")}
                    If telephonesVus.Contains(c.Telephone) Then Throw New ArgumentException($"numéro {c.Telephone} déjà présent")
                    ContactRepository.Ajouter(c)
                    telephonesVus.Add(c.Telephone)
                    nbImportes += 1
                Catch ex As ArgumentException
                    raisons.Add($"Ligne {i + 1} : {ex.Message.Split("("c)(0).Trim()}")
                End Try
            Next
        Catch ex As Exception
            Journal.Signaler(ex, "L'import a échoué.")
        End Try
        ChargerContacts()

        Dim rapport As New StringBuilder($"{nbImportes} contact(s) importé(s), {raisons.Count} ignoré(s).")
        If raisons.Count > 0 Then
            rapport.AppendLine().AppendLine()
            For Each raison As String In raisons.Take(12)
                rapport.AppendLine(raison)
            Next
            If raisons.Count > 12 Then rapport.AppendLine("…")
        End If
        MessageBox.Show(rapport.ToString(), "Import CSV", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    ''' <summary>Lit le fichier en UTF-8 ; s'il ne l'est pas (CSV enregistré par Excel), en Latin-1.</summary>
    Private Function LireFichierTexte(chemin As String) As String
        Dim octets As Byte() = IO.File.ReadAllBytes(chemin)
        Try
            Return New UTF8Encoding(False, True).GetString(octets).TrimStart(ChrW(&HFEFF))
        Catch ex As DecoderFallbackException
            Return Encoding.Latin1.GetString(octets)
        End Try
    End Function

    Private Sub btnFermer_Click(sender As Object, e As EventArgs) Handles btnFermer.Click
        Close()
    End Sub

End Class
