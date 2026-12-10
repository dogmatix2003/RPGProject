using UnityEngine;
using UnityEngine.UI;

public class FighterAction : MonoBehaviour
{
    private GameObject enemy;
    private GameObject hero;

    [SerializeField]
    private GameObject meleePrefab;

    [SerializeField]
    private GameObject rangePrefab;

    [SerializeField]
    private GameObject faceIcon;

    
    private GameObject currentAttack;
    private GameObject meleeAttack;
    private GameObject rangedAttack;

    public void SelectAttack(string btn){
        GameObject victim  = hero;
        if (tag == "Hero"){
            victim = enemy;
        }
        if (btn.CompareTo("melee") == 0){
            rangedAttack.GetComponent<ActionScript>().Attack(victim);
        }
        else if (btn.CompareTo("ranged") == 0){
            rangedAttack.GetComponent<ActionScript>().Attack(victim);
        }
        else{
            Debug.Log("Run away!");
        }

    }
    
}
