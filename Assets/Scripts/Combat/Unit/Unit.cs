using UnityEngine;

public class Unit : MonoBehaviour
{
    public UnitData unitData;
    public int currentHP;
    public int currentActionPoint;
    private bool isSelected = false;
    private bool asAlreadyMoved = false;

    public bool IsSelected
    {
        get { return isSelected; }
        set { isSelected = value; }
    }

    public bool IsAlive => currentHP > 0;

    void Start()
    {
        currentHP = unitData.maxHP;
        currentActionPoint = unitData.maxActionPoint;
    }

    void Awake()
    {
        currentHP = unitData.maxHP;
    }

    public virtual void TakeDamage(int dmg)
    {
        currentHP -= dmg;
        if (currentHP <= 0)
        {
            currentHP = 0;
            Die();
        }
    }

    protected virtual void Die()
    {
        Debug.Log(unitData.unitName + " est mort.");
    }

    public void ResetActionPoint()
    {
        currentActionPoint = unitData.maxActionPoint;
    }

    public bool CanAct(int ActionPoint = 0)
    {
        if (currentActionPoint - ActionPoint >= 0)
        {
            return true;
        }

        return false;
    }

    public bool HasAlreadyMoved
    {
        get { return asAlreadyMoved; }
        set { asAlreadyMoved = value; }
    }

    public bool CanAttack(Attack attack, Unit unit)
    {
        return CanAct(attack.attackData.actionPointCost) && IsEnnemyInRange(attack.attackData.range, unit);
    }

    private bool IsEnnemyInRange(int range, Unit unit)
    {
        if (unit.IsAlive)
        {
            float distance = Vector3.Distance(this.transform.position, unit.transform.position);
            return distance <= range;
        }
        return false;
    }

    public void Attack(Unit target, Attack attack)
    {
        if (CanAct(attack.attackData.actionPointCost))
        {
            attack.Execute(this, target);
        }
    }

    public ItemStackData addEquipment(ItemStackData item, int slot)
    {
        if (slot < 0 || slot >= unitData.equipments.Length)
        {
            Debug.LogError("Invalid equipment slot: " + slot);
            return null;
        }

        ItemStackData previousItem = unitData.equipments[slot];
        unitData.equipments[slot] = item;

        return previousItem;
    }
}
