using UnityEngine;

[System.Serializable]
[CreateAssetMenu(menuName = "AttackObject")]
public class Attack : ScriptableObject
{
    public AttackData attackData;

    public void Execute(Unit attacker, Unit target)
    {
        if (attacker.currentActionPoint >= attackData.actionPointCost)
        {
            target.TakeDamage(attackData.damage);
            attacker.currentActionPoint -= attackData.actionPointCost;
        }
    }

    public bool IsEnoughRange(Unit attacker, Unit target)
    {
        float distance = Vector3.Distance(attacker.transform.position, target.transform.position);
        return distance <= attackData.range;
    }
}
        
