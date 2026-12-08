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
    // if magic button, do magic attack
    else if (btn.CompareTo("MagicButton") == 0){
        hero.GetComponent<FighterAction>().SelectAttack("magic");
    }
    // if run, then run away
    else{
        hero.GetComponent<FighterAction>().SelectAttack("run");
    }
   }
}
