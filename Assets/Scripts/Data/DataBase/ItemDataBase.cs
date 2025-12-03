using UnityEngine;

[CreateAssetMenu(menuName = "ItemDatabase")]
public class ItemDatabase : ScriptableObject {
    public ItemData[] items;

    public ItemData GetItem(string id) {
        foreach (var item in items) {
            if (item.id == id) {
                return item;
            }
        }
        return null;
    }
}
