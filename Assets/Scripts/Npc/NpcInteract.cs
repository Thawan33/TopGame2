using Unity.VisualScripting;
using UnityEngine;

[RequireComponent(typeof(PixelPerfectOutline))]
public class NpcInteract : MonoBehaviour
{
    [Header("Npc Data")]
    public DialogueSo npcDialogue;

    private PixelPerfectOutline outlineScript;

    void Start()
    {
        outlineScript = GetComponent<PixelPerfectOutline>();
    }

    // O Player chamará este método quando entrar no Trigger
    public void TurnOnHighlight()
    {
        if (outlineScript != null)
        {
            outlineScript.SetOutline(true);
        }
    }

    // O Player chamará este método quando sair do Trigger ou abrir o diálogo
    public void TurnOffHighlight()
    {
        if (outlineScript != null)
        {
            outlineScript.SetOutline(false);
        }
    }
}
