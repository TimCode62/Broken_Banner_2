using UnityEngine;

[CreateAssetMenu(menuName = "Item")]
[System.Serializable]
public class ItemData : ScriptableObject {
    public string itemName;
    public Sprite icon;
    public ItemType type;
    public int power;
    public string id;
}
