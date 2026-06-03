using UnityEngine;
using UnityEngine.InputSystem;

// O nome da classe DEVE ser exatamente o mesmo nome do arquivo .cs
public class PlayerController : MonoBehaviour
{
    [Header("Configurações")]
    public float moveSpeed = 5f; // Velocidade do jogador. Pode ser alterada direto no Inspector da Unity.

    [Header("Controles")]
    public InputAction movementAction;

    private Rigidbody2D rb;
    private Animator animator;
    private Vector2 movement;

    private bool isInputBlocked = false;

    void Awake()
    {
        GameEvents.OnGameStateChanged += HandleGameStateChange;
    }

    void OnDestroy()
    {
        GameEvents.OnGameStateChanged -= HandleGameStateChange;
    }

    public void HandleGameStateChange(bool isPaused)
    {
        isInputBlocked = isPaused;
        if (isInputBlocked)
        {
            movement = Vector2.zero;
        }
    }

    public void Move(InputAction.CallbackContext value)
    {
        if (isInputBlocked || Time.timeScale == 0) return;

        movement = value.ReadValue<Vector2>();
    }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (animator != null && Time.timeScale > 0)
        {
            animator.SetFloat("Speed", movement.sqrMagnitude);
            if (movement.sqrMagnitude > 0)
            {
                animator.SetFloat("Horizontal", movement.x);
                animator.SetFloat("Vertical", movement.y);
            }
        }
    }

    void FixedUpdate()
    {
        rb.linearVelocity = movement.normalized * moveSpeed;
    }
}