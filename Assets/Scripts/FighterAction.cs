using UnityEngine;

public class FighterAction : MonoBehaviour
{
    private GameObject enemy;
    private GameObject hero;

    [SerializeField]
    private GameObject meleePrefab;

    [SerializeField]
    private GameObject magicPrefab;

    [SerializeField]
    private GameObject faceIcon;

    
    private GameObject currentAttack;
    private GameObject meleeAttack;
    private GameObject magicAttack;

    public void SelectAttack(string btn){
        GameObject victim  = hero;
        if (tag == "Hero"){
            victim = enemy;
        }
        if (btn.CompareTo("melee") == 0){
            Debug.Log("Melee attack");
        }
        else if (btn.CompareTo("magic") == 0){
            Debug.Log("Magic attack");
        }
        else{
            Debug.Log("Run away!");
        }

    }
    
}
