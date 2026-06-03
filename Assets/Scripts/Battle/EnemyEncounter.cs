using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class EnemyEncounter : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            // 1. Avisa o jogo inteiro que uma batalha começou
            GameEvents.TriggerBattleStarted();
            Destroy(gameObject);
        }
    }
}
