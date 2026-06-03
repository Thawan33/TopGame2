using UnityEngine;

[CreateAssetMenu(fileName = "NewDialogue", menuName = "Sistemas/Dialogo")]
public class DialogueSo : ScriptableObject
{
    [Header("Configurações")]
    public string npcName;
    
    [TextArea(3, 10)]
    public string[] sentences;
}
