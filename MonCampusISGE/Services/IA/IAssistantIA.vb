''' <summary>Réponse de l'assistant : un texte, et éventuellement un module à ouvrir.</summary>
Public Class ReponseIA
    Public Property Texte As String = ""
    ''' <summary>"Notes", "Matieres", "Simulateur", "EmploiDuTemps", "Taches", "Budget", "Contacts" ou "".</summary>
    Public Property ModuleAOuvrir As String = ""
    ''' <summary>Questions proposées ensuite (boutons cliquables).</summary>
    Public Property Suggestions As New List(Of String)
End Class

''' <summary>
''' INTERFACE commune à tous les « cerveaux » de l'assistant.
''' Le formulaire FrmAssistant ne sait pas lequel il utilise : il appelle RepondreAsync (POLYMORPHISME).
'''  • AssistantLocal  : règles + calculs, 100 % hors ligne, toujours disponible (par défaut).
'''  • AssistantOllama : grand modèle de langage installé sur le PC (optionnel, toujours hors ligne).
''' Ajouter un nouveau moteur = écrire une nouvelle classe qui implémente cette interface.
''' </summary>
Public Interface IAssistantIA
    ReadOnly Property Nom As String
    Function RepondreAsync(question As String, contexte As ContexteEtudiant) As Task(Of ReponseIA)
    Sub Oublier()
End Interface
