using UnityEngine;

public class GameManager : MonoBehaviour
{
    [Header("Panel Menu")]
    public GameObject PauseMenu;

    private DialogueManager dialogueManager;

    public void ToggleMenu()
    {
        if (dialogueManager != null && dialogueManager.isTalking)
        {
            return;
        }

        if (!PauseMenu.activeInHierarchy)
        {
            PauseMenu.SetActive(true);
            GameEvents.TriggerGameStateChange(true);
            Time.timeScale = 0;
        }
        else
        {
            PauseMenu.SetActive(false);
            GameEvents.TriggerGameStateChange(false);
            Time.timeScale = 1;
        }
    }

    public void Start()
    {
        dialogueManager = FindAnyObjectByType<DialogueManager>();
    }
}
