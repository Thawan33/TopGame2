using UnityEngine;

[CreateAssetMenu(fileName = "NewUnitData", menuName = "Sistemas/RPG/UnitDataSO")]
public class UnitDataSO : ScriptableObject
{
    [Header("Identificação")]
    public string unitName; // Nome do personagem ou inimigo
    public CombatRole role; // O estilo de combate dele

    [Header("Atributos Base")]
    public int maxHP;       // Vida máxima
    public int maxResource; // Pode ser a Mana máxima ou Munição máxima
    public int attackPower; // Força do ataque
    public int defense;     // Resistência a dano
    public int speed;       // Define quem ataca primeiro no turno

    [Header("Visual")]
    public Sprite battleSprite; // A arte que aparecerá na arena
}
