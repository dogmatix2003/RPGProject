using UnityEngine;
using UnityEngine.UI;

public class MakeButton : MonoBehaviour
{
    [SerializeField]
    private bool physical;

    private GameObject hero;
    void Start()
    {
        //setting up buttons callback
        string temp = gameObject.name;
        gameObject.GetComponent<Button>().onClick.AddListener(() => AttachCallback(temp));
        //getting hero object
        hero = GameObject.FindGameObjectWithTag("Hero");
    } 

   private void AttachCallback(string btn){

    // if melee button, then do melee attack;
    if (btn.CompareTo("MeleeButton") == 0){
        hero.GetComponent<FighterAction>().SelectAttack("melee");
    }
    // if ranged button, do ranged attack
    else if (btn.CompareTo("RangedButton") == 0){
        hero.GetComponent<FighterAction>().SelectAttack("range");
    }
    // if run, then run away
    else{
        hero.GetComponent<FighterAction>().SelectAttack("run");
    }
   }
}
