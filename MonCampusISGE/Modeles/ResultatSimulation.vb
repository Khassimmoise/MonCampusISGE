Public Enum EtatObjectif
    Atteignable
    DejaAssure
    Impossible
    ExamenDejaNote
End Enum

''' <summary>Réponse du simulateur d'objectif (F3.5 / RG3.6).</summary>
Public Class ResultatSimulation
    Public Property Etat As EtatObjectif
    Public Property NoteNecessaire As Double
    Public Property MeilleureMoyenne As Double
    Public Property Message As String = ""
End Class
