using UnityEngine;

[System.Serializable]
[CreateAssetMenu(menuName = "AttackData")]

public class AttackData : ScriptableObject
{
    public string id;
    public string attackName;
    public int damage;
    public int actionPointCost;
    public int range;
    public int perforation;
}