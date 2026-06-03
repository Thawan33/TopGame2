using System;

// Esta classe não herda de MonoBehaviour e é estática (Static).
// Isso permite que qualquer script a acesse de qualquer lugar, sem GetComponent.
public static class GameEvents
{
    // O evento ('Action') que será emitido. 
    // Carrega um 'bool' para dizer se o jogo foi pausado/bloqueado (true) ou desbloqueado (false).
    public static Action<bool> OnGameStateChanged;

    public static Action onBattleStarted;
    public static Action onBattleEnded;

    // Método que os outros scripts chamam para disparar o evento
    public static void TriggerGameStateChange(bool isPaused)
    {
        // O '?' verifica se há alguém escutando antes de tentar emitir o evento.
        OnGameStateChanged?.Invoke(isPaused);
    }

    public static void TriggerBattleStarted()
    {
        onBattleStarted?.Invoke();
    }

    public static void TriggerBattleEnded()
    {
        onBattleEnded?.Invoke();
    }
}