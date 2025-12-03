using System.Collections.Generic;

[System.Serializable]
public class UnitData
{
    public string unitName;
    public int maxHP;
    public int defense;
    public int speed;
    public int maxActionPoint;
    public ItemStackData[] equipments;
    public List<Attack> attacks;
}