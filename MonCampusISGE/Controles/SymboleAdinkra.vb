Imports System.ComponentModel

''' <summary>Contrôle qui affiche un symbole Adinkra (utilisable depuis la boîte à outils).</summary>
Public Class SymboleAdinkra
    Inherits Control

    Private _symbole As SymboleAkan = SymboleAkan.Adinkrahene
    Private _couleurSymbole As Color = Theme.Dore

    Public Sub New()
        SetStyle(ControlStyles.SupportsTransparentBackColor Or ControlStyles.OptimizedDoubleBuffer Or
                 ControlStyles.AllPaintingInWmPaint Or ControlStyles.UserPaint Or ControlStyles.ResizeRedraw, True)
        BackColor = Color.Transparent
        Size = New Size(48, 48)
    End Sub

    <Category("MonCampus"), Description("Symbole Adinkra à dessiner."), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)>
    Public Property Symbole As SymboleAkan
        Get
            Return _symbole
        End Get
        Set(value As SymboleAkan)
            _symbole = value
            Invalidate()
        End Set
    End Property

    <Category("MonCampus"), Description("Couleur du symbole."), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)>
    Public Property CouleurSymbole As Color
        Get
            Return _couleurSymbole
        End Get
        Set(value As Color)
            _couleurSymbole = value
            Invalidate()
        End Set
    End Property

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        MyBase.OnPaint(e)
        Dim zone As New RectangleF(Padding.Left, Padding.Top,
                                   Width - Padding.Horizontal, Height - Padding.Vertical)
        SymbolesAkan.Dessiner(e.Graphics, Symbole, zone, CouleurSymbole)
    End Sub

End Class
