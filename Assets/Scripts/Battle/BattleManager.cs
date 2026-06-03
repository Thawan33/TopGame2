using Unity.VisualScripting;
using UnityEngine;

public class BattleManager : MonoBehaviour
{
    [Header("UI Elements")]
    public GameObject battleArenaCanvas;

    private void EnterBattle()
    {
        GameEvents.TriggerGameStateChange(true);

        if (battleArenaCanvas != null)
        {
            battleArenaCanvas.SetActive(true);
        }

        Debug.Log("BATALHA INICIADA! A preparar os turnos...");
    }

    public void ExitBattle()
    {
        // 1. Desliga a Arena
        if (battleArenaCanvas != null)
        {
            battleArenaCanvas.SetActive(false);
        }

        // 2. Descongela o jogador no Overworld
        GameEvents.TriggerGameStateChange(false);

        Debug.Log("BATALHA TERMINADA! A regressar ao mapa.");
    }

    void Awake()
    {
        GameEvents.onBattleStarted += EnterBattle;
        GameEvents.onBattleEnded += ExitBattle;
    }

    void OnDestroy()
    {
        GameEvents.onBattleStarted -= EnterBattle;
        GameEvents.onBattleEnded -= ExitBattle;
    }

    void Start()
    {
        if (battleArenaCanvas != null)
        {
            battleArenaCanvas.SetActive(false);
        }
    }
}
