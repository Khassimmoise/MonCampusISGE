''' <summary>
''' M5 — Saisie d'une opération (F5.1). Les catégories proposées viennent de l'objet lui-même
''' (Revenu ou Depense : polymorphisme). Règles RG5.1 (montant > 0) et RG5.3 (pas de date future).
''' </summary>
Public Class FrmOperation

    ''' <summary>Nothing = nouvelle opération.</summary>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property OperationAModifier As Operation
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property DateInitiale As Date = Date.Today

    Private Sub FrmOperation_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dtpDateOp.MaxDate = Date.Today        ' RG5.3
        If OperationAModifier Is Nothing Then
            TitreFenetre = "Nouvelle opération"
            dtpDateOp.Value = If(DateInitiale > Date.Today, Date.Today, DateInitiale)
            RemplirCategories()
        Else
            TitreFenetre = "Modifier l'opération"
            rdoRevenu.Checked = TypeOf OperationAModifier Is Revenu
            rdoDepense.Checked = TypeOf OperationAModifier Is Depense
            RemplirCategories()
            dtpDateOp.Value = OperationAModifier.DateOp
            cboCategorie.SelectedItem = OperationAModifier.Categorie
            txtLibelle.Text = OperationAModifier.Libelle
            txtMontant.Text = OperationAModifier.Montant.ToString("0")
        End If
    End Sub

    ''' <summary>Les catégories dépendent du sens (RG5.2) : chaque classe fournit sa propre liste.</summary>
    Private Sub RemplirCategories()
        Dim modele As Operation = If(rdoRevenu.Checked, CType(New Revenu(), Operation), New Depense())
        cboCategorie.Items.Clear()
        cboCategorie.Items.AddRange(modele.CategoriesPossibles)
        cboCategorie.SelectedIndex = 0
    End Sub

    Private Sub Sens_CheckedChanged(sender As Object, e As EventArgs) Handles rdoRevenu.CheckedChanged, rdoDepense.CheckedChanged
        If CType(sender, RadioButton).Checked Then RemplirCategories()
    End Sub

    Private Sub btnEnregistrer_Click(sender As Object, e As EventArgs) Handles btnEnregistrer.Click
        errSaisie.Clear()
        Dim ok As Boolean = True
        Dim montant As Decimal
        If String.IsNullOrWhiteSpace(txtLibelle.Text) Then
            errSaisie.SetError(txtLibelle, "Le libellé est obligatoire.") : ok = False
        End If
        If Not Saisie.LireMontant(txtMontant.Text, montant) OrElse montant <= 0 Then
            errSaisie.SetError(txtMontant, "Montant entier strictement positif (le sens est donné par Revenu / Dépense).") : ok = False
        End If
        If dtpDateOp.Value.Date > Date.Today Then
            errSaisie.SetError(dtpDateOp, "La date ne peut pas être dans le futur.") : ok = False
        End If
        If Not ok Then Return

        Try
            Dim op As Operation = Operation.Creer(If(rdoRevenu.Checked, Operation.SENS_REVENU, Operation.SENS_DEPENSE))
            op.DateOp = dtpDateOp.Value.Date
            op.Categorie = cboCategorie.Text
            op.Libelle = txtLibelle.Text
            op.Montant = montant                ' la propriété refuse un montant <= 0 (2e barrière)
            If OperationAModifier Is Nothing Then
                OperationRepository.Ajouter(op)
            Else
                op.Id = OperationAModifier.Id
                OperationRepository.Modifier(op)
            End If
            If TypeOf op Is Depense Then PrevenirSiAlerte(op.DateOp)
            DialogResult = DialogResult.OK
        Catch ex As ArgumentException
            MessageBox.Show(ex.Message, "Opération", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Catch ex As Exception
            Journal.Signaler(ex, "L'opération n'a pas pu être enregistrée.")
        End Try
    End Sub

    ''' <summary>F5.4 : prévient dès qu'une dépense fait passer le mois à 80 % ou 100 % du budget.</summary>
    Private Sub PrevenirSiAlerte(dateOp As Date)
        Dim operationsDuMois As List(Of Operation) = OperationRepository.ListerParMois(dateOp.Year, dateOp.Month)
        Dim bilan As BilanBudget = BudgetService.CalculerBilan(operationsDuMois, Session.UtilisateurConnecte.BudgetMensuel)
        Select Case bilan.Alerte
            Case NiveauAlerte.Depasse
                MessageBox.Show(BudgetService.MessageAlerte(bilan), "Budget dépassé", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Case NiveauAlerte.Attention
                MessageBox.Show(BudgetService.MessageAlerte(bilan), "Alerte budget", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Select
    End Sub

    Private Sub btnAnnuler_Click(sender As Object, e As EventArgs) Handles btnAnnuler.Click
        DialogResult = DialogResult.Cancel
    End Sub

End Class
