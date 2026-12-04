Imports System.ComponentModel

''' <summary>
''' Formulaire de base dont HÉRITENT toutes les fenêtres de l'application :
''' bandeau noir avec motif Kente, nom de l'application, titre de la fenêtre
''' et symbole Adinkra du module (avec sa signification).
''' Dans une fenêtre fille, il suffit de régler TitreFenetre et SymboleFenetre.
''' </summary>
Public Class FrmBaseCampus

    Private _titreFenetre As String = "Titre de la fenêtre"
    Private _symboleFenetre As SymboleAkan = SymboleAkan.Adinkrahene

    <Category("MonCampus"), Description("Titre affiché dans le bandeau et la barre de titre."), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)>
    Public Property TitreFenetre As String
        Get
            Return _titreFenetre
        End Get
        Set(value As String)
            _titreFenetre = value
            lblTitreFenetre.Text = value
            Text = $"{value} - MonCampus ISGE"
        End Set
    End Property

    <Category("MonCampus"), Description("Symbole Adinkra du module."), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)>
    Public Property SymboleFenetre As SymboleAkan
        Get
            Return _symboleFenetre
        End Get
        Set(value As SymboleAkan)
            _symboleFenetre = value
            symEntete.Symbole = value
            lblSymbole.Text = $"{SymbolesAkan.Nom(value)} : « {SymbolesAkan.Traduction(value)} »{Environment.NewLine}{SymbolesAkan.Signification(value)}"
        End Set
    End Property

    ''' <summary>Vrai quand la fenêtre est ouverte dans le Concepteur de Visual Studio.</summary>
    Protected ReadOnly Property EnConception As Boolean
        Get
            Return LicenseManager.UsageMode = LicenseUsageMode.Designtime OrElse DesignMode
        End Get
    End Property

    Protected Overrides Sub OnLoad(e As EventArgs)
        If Not EnConception Then
            Try
                Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath)
            Catch ex As Exception
                ' pas d'icône : sans importance
            End Try
            ' Le thème est appliqué AVANT l'événement Load des fenêtres filles :
            ' leurs réglages de couleur particuliers restent donc prioritaires.
            Theme.Appliquer(Me)
        End If
        MyBase.OnLoad(e)
    End Sub

    ''' <summary>Masque la signification du symbole si la fenêtre est trop étroite pour l'afficher à côté du titre.</summary>
    Private Sub AjusterBandeau()
        If lblSymbole Is Nothing OrElse lblTitreFenetre Is Nothing Then Return
        Dim largeurTexte As Integer = 0
        For Each ligne As String In lblSymbole.Text.Split(CChar(vbLf))
            largeurTexte = Math.Max(largeurTexte, TextRenderer.MeasureText(ligne.Trim(), lblSymbole.Font).Width)
        Next
        lblSymbole.Visible = lblTitreFenetre.Right + 16 < lblSymbole.Right - largeurTexte
    End Sub

    Protected Overrides Sub OnResize(e As EventArgs)
        MyBase.OnResize(e)
        AjusterBandeau()
    End Sub

    Protected Overrides Sub OnShown(e As EventArgs)
        MyBase.OnShown(e)
        AjusterBandeau()
    End Sub

    ''' <summary>Réapplique le thème (après un changement clair / sombre).</summary>
    Public Sub AppliquerTheme()
        Theme.Appliquer(Me)
        Invalidate(True)
    End Sub

End Class
