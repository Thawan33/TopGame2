using UnityEngine;

public class PixelPerfectOutline : MonoBehaviour
{
    [Header("Settings")]
    public int pixelsPerUnit = 16;
    public Color outlineColor = Color.yellow;

    private SpriteRenderer mainRenderer;
    private SpriteRenderer[] outlineRenderers;
    private bool isOutlineActive = false;

    public void Start()
    {
        mainRenderer = GetComponent<SpriteRenderer>();
        outlineRenderers = new SpriteRenderer[4];

        // A mágica: 1 pixel exato no mundo da Unity baseado no seu PPU
        float offset = 1f / pixelsPerUnit;

        // Posições para Cima, Baixo, Esquerda e Direita
        Vector3[] positions = new Vector3[]
        {
            new Vector3(offset, 0, 0),
            new Vector3(-offset, 0, 0),
            new Vector3(0, offset, 0),
            new Vector3(0, -offset, 0)
        };

        // Cria 4 clones invisíveis atrás do NPC
        for (int i = 0; i < 4; i++)
        {
            GameObject child = new GameObject($"Outline_{i}");
            child.transform.SetParent(transform);
            child.transform.localPosition = positions[i];
            
            SpriteRenderer sr = child.AddComponent<SpriteRenderer>();
            sr.color = outlineColor;
            
            // Coloca o contorno exatamente 1 camada atrás do NPC
            sr.sortingLayerID = mainRenderer.sortingLayerID;
            sr.sortingOrder = mainRenderer.sortingOrder - 1;
            
            // Opcional: Garante que o contorno não seja afetado por luzes dinâmicas (brilha no escuro)
            sr.material = new Material(Shader.Find("Sprites/Default"));

            outlineRenderers[i] = sr;
            child.SetActive(false);
        }
    }

    // Usamos o LateUpdate para garantir que a animação do NPC já tocou neste frame
    void LateUpdate()
    {
        // Se o contorno estiver ligado, copia o frame atual da animação do NPC para os clones
        if (isOutlineActive)
        {
            for (int i = 0; i < 4; i++)
            {
                outlineRenderers[i].sprite = mainRenderer.sprite;
                outlineRenderers[i].flipX = mainRenderer.flipX;
                outlineRenderers[i].flipY = mainRenderer.flipY;
            }
        }
    }

    public void SetOutline(bool active)
    {
        isOutlineActive = active;
        for (int i = 0; i < 4; i++)
        {
            if (outlineRenderers[i] != null)
            {
                outlineRenderers[i].gameObject.SetActive(active);
            }
        }
    }
}
