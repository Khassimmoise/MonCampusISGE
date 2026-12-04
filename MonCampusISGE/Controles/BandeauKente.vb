''' <summary>Bandeau noir avec une bande de motif Kente en bas (en-tête de toutes les fenêtres).</summary>
Public Class BandeauKente
    Inherits Panel

    Public Const HAUTEUR_KENTE As Integer = 8

    Public Sub New()
        SetStyle(ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw, True)
        BackColor = Theme.Noir
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        MyBase.OnPaint(e)
        SymbolesAkan.DessinerKente(e.Graphics, New Rectangle(0, Height - HAUTEUR_KENTE, Width, HAUTEUR_KENTE))
    End Sub

End Class
