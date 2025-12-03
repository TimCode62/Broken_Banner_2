using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class SaveUnitData
{
    public string unitName;
    public int maxHP;
    public int defense;
    public int speed;
    public int maxActionPoint;
    public SaveItemStack[] equipments;
    public List<SaveAttack> attacks;
}