using UnityEngine;

public class PlayerInteract : MonoBehaviour
{

    private NpcInteract npcScript;
    private DialogueManager dialogueManager;

    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("NPC") && collision.TryGetComponent<NpcInteract>(out var script))
        {
            if (npcScript != null) npcScript.TurnOffHighlight();
            npcScript = script;
            npcScript.TurnOnHighlight();
        }
    }

    public void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("NPC") && collision.TryGetComponent<NpcInteract>(out var script) && script == npcScript)
        {
            npcScript.TurnOffHighlight();
            npcScript = null;
        }
    }

    public void InteractWithNpc()
    {
        if (npcScript!= null && dialogueManager != null && Time.timeScale > 0) dialogueManager.Interact(npcScript.npcDialogue);
    }

    public void Start()
    {
        dialogueManager = FindAnyObjectByType<DialogueManager>();
    }
}
