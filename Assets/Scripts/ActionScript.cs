using UnityEngine;

public class ActionScript : MonoBehaviour
{
    // owner of game object
    public GameObject owner;

    [SerializeField]
    private string animationName;
    // is it a magic attack?
    [SerializeField]
    private bool magicAttack;

    //magic cost
    [SerializeField]
    private float magicCost;

    // attack val range (minimum)
    [SerializeField]
    private float minAttackMultiplier;
    // attack val range (maximum)
    [SerializeField]
    private float maxAttackMultiplier;
    // defense val range (minimum)
    [SerializeField]
    private float minDefenseMultiplier;
    // defense val range (maximum)
    [SerializeField]
    private float maxDefenseMultiplier;

    private FighterStats attackerStats;

    private FighterStats targetStats;
    private float damage = 0.0f;
    private float xMagicNewScale;
    private Vector2 magicScale;

    private void Start(){
        magicScale = GameObject.Find("HeroMagicFill").GetComponent<RectTransform>().localScale;

    }

    public void Attack(GameObject victim){
        attackerStats = owner.GetComponent<FighterStats>();
        targetStats = victim.GetComponent<FighterStats>();

        if (attackerStats.magic >= magicCost){
            float multiplier = Random.Range(minAttackMultiplier, maxAttackMultiplier);
            attackerStats.updateMagicFill(magicCost);

            damage = multiplier * attackerStats.melee;
            if (magicAttack){
                damage = multiplier * attackerStats.magic;
                attackerStats.magic -= magicCost;
            }

            float defenseMultiplier = Random.Range(minDefenseMultiplier, maxDefenseMultiplier);
            damage = Mathf.Max(0, damage - (defenseMultiplier * targetStats.defense));
            owner.GetComponent<Animator>().Play(animationName);
            targetStats.ReceiveDamage(damage);
        }
    }
}
