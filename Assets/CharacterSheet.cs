using UnityEngine;



public class CharacterSheet : MonoBehaviour
{
    // --- 1. Public Variables ---
    public string characterName = "Tav";
    public int proficiency = 2;
    public bool finesseWeapon = false;
    public int STR = 3;
    public int DEX = 1;
    public int enemyAC = 16;
    public int roll = 12;

    void Start()
    {
        // --- 2. Calculation ---
        int hitModifier = STR + DEX + proficiency;

        // --- 3. Print output ---
        Debug.Log(characterName + "'s hit modifier is +" + hitModifier);
        Debug.Log("Enemy AC is " + enemyAC);
        Debug.Log(characterName + " rolled a " + roll);

        // --- 4. Conditional ---
        if (roll + hitModifier >= enemyAC)
        {
            Debug.Log("Enemy is hit");
        }
        else
        {
            Debug.Log("Enemy is missed");
        }
    }
}


