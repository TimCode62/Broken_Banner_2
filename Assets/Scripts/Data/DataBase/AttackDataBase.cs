using UnityEngine;

[CreateAssetMenu(menuName = "AttackDatabase")]
public class AttackDataBase : ScriptableObject
{
    public Attack[] attacks;

    public Attack GetAttackById(string id)
    {
        foreach (var attack in attacks)
        {
            if (attack.attackData.id == id)
            {
                return attack;
            }
        }
        return null;
    }
}