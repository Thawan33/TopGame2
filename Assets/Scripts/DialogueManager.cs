using System.Collections;
using TMPro;
using UnityEngine;

public class DialogueManager : MonoBehaviour
{
    [Header("UI Elements")]
    public GameObject dialoguePanel;
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI dialogueText;

    [Header("Timing Settings")]
    public float timeBetweenInputs = 0.5f; // Tempo de espera entre interações

    // Propriedade pública para leitura (GameManager e Player precisam saber), mas apenas o Manager a pode alterar
    public bool isTalking { get; private set; }
    
    // Variável crucial: bloqueia o input para evitar pular frases no mesmo frame
    private bool canAdvance = true; 

    private DialogueSo currentDialogue;
    private int currentSentenceIndex = 0;

    void Start()
    {
        dialoguePanel.SetActive(false);
    }

    // Este é o método que o seu PlayerInteract deve chamar
    public void Interact(DialogueSo newDialogue)
    {
        // Se já estiver conversando E o temporizador permitir, avança para a próxima frase
        if (isTalking && canAdvance)
        {
            NextSentence();
        }
        // Se NÃO estiver conversando E o temporizador permitir, inicia o diálogo
        else if (!isTalking && canAdvance)
        {
            StartDialogue(newDialogue);
        }
    }

    private void StartDialogue(DialogueSo newDialogue)
    {
        currentDialogue = newDialogue;
        currentSentenceIndex = 0;
        isTalking = true;

        GameEvents.TriggerGameStateChange(true);

        dialoguePanel.SetActive(true);
        nameText.text = currentDialogue.npcName;
        DisplaySentence();

        // Inicia o temporizador para impedir que o botão avance instantaneamente
        StartCoroutine(InputCooldown());
    }

    private void DisplaySentence()
    {
        dialogueText.text = currentDialogue.sentences[currentSentenceIndex];
    }

    private void NextSentence()
    {
        currentSentenceIndex++;

        if (currentSentenceIndex < currentDialogue.sentences.Length)
        {
            DisplaySentence();
            // Reinicia o cooldown a cada nova frase
            StartCoroutine(InputCooldown());
        }
        else
        {
            EndDialogue();
        }
    }

    private void EndDialogue()
    {
        isTalking = false;
        dialoguePanel.SetActive(false);

        GameEvents.TriggerGameStateChange(false);
        // Cooldown aqui também para evitar iniciar um novo diálogo acidentalmente após fechar
        StartCoroutine(InputCooldown()); 
    }

    // Coroutine: bloqueia o botão de avançar, espera um tempo (timeBetweenInputs), e desbloqueia
    private IEnumerator InputCooldown()
    {
        canAdvance = false;
        yield return new WaitForSeconds(timeBetweenInputs);
        canAdvance = true;
    }
}
