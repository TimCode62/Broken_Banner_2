using System.Collections.Generic;

[System.Serializable]
public class
SaveData
{
    public List<SaveUnitData> units;
    public SaveItemStack[] inventory;
    public PlayerState playerState;
}
