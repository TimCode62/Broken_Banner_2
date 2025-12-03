using UnityEngine;
using System.IO;
using System.Collections.Generic;
using System;
using System.Linq;

public static class SaveSystem {
    private static string savePath = Application.persistentDataPath + "/save.json";

    public static void Save(GameManager game)
    {
        Debug.Log("Save file path: " + savePath);

        SaveData data = new SaveData {
            units = game.playerTeam.ConvertAll(unit => ConvertToSaveUnitData(unit.unitData)),
            inventory = ConvertToSaveItemStackList(game.inventory.itemStacks),
            playerState = game.playerState
        };

        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(savePath, json);

        Debug.Log("Game saved at " + savePath);
    }

    public static void Load(GameManager game)
    {
        //game.InitializedPlayerTeam();

        if (File.Exists(savePath))
        {
            string json = File.ReadAllText(savePath);
            SaveData data = JsonUtility.FromJson<SaveData>(json);

            for (int i = 0; i < data.units.Count; i++)
            {
                PlayerUnit playerUnit = new PlayerUnit();
                playerUnit.unitData = ConvertToUnitData(data.units[i]);
                game.playerTeam.Add(playerUnit);
            }

            game.inventory.itemStacks = ConvertToItemStackDataList(data.inventory);
            game.inventory.currentPlayerUnit = game.playerTeam[0];
            game.playerState = data.playerState;

            Debug.Log("Game loaded.");
        }
        else Debug.LogWarning("No save file found.");
    }

    private static SaveUnitData ConvertToSaveUnitData(UnitData unitData)
    {
        SaveUnitData saveUnit = new SaveUnitData
        {
            unitName = unitData.unitName,
            maxHP = unitData.maxHP,
            defense = unitData.defense,
            speed = unitData.speed,
            maxActionPoint = unitData.maxActionPoint,
            equipments = ConvertToSaveItemStackList(unitData.equipments),
            attacks = ConvertToSaveAttackList(unitData.attacks)
        };

        return saveUnit;
    }

    private static List<SaveAttack> ConvertToSaveAttackList(List<Attack> attacks)
    {
        List<SaveAttack> saveAttacks = new List<SaveAttack>();

        foreach (var attack in attacks)
        {
            SaveAttack saveAttack = new SaveAttack
            {
                id = attack.attackData.id,
            };
            saveAttacks.Add(saveAttack);
        }

        return saveAttacks;
    }

    private static SaveItemStack[] ConvertToSaveItemStackList(ItemStackData[] itemStackDatas)
    {
        SaveItemStack[] saveItemStacks = new SaveItemStack[itemStackDatas.Length];

        for (int i = 0; i < itemStackDatas.Length; i++)
        {
            if(itemStackDatas[i].itemData == null)
            {
                saveItemStacks[i] = new SaveItemStack
                {
                    id = "-1",
                    quantity = 0
                };
                continue;
            }
            else
            {
                saveItemStacks[i] = new SaveItemStack
                {
                    id = itemStackDatas[i].itemData.id,
                    quantity = itemStackDatas[i].quantity
                };
            }
        }

        return saveItemStacks;
    }

    private static UnitData ConvertToUnitData(SaveUnitData saveUnit)
    {
        UnitData unitData = new UnitData
        {
            unitName = saveUnit.unitName,
            maxHP = saveUnit.maxHP,
            defense = saveUnit.defense,
            speed = saveUnit.speed,
            maxActionPoint = saveUnit.maxActionPoint,
            equipments = ConvertToItemStackDataList(saveUnit.equipments),
            attacks = ConvertToAttackList(saveUnit.attacks)
        };

        return unitData;
    }

    private static ItemStackData[] ConvertToItemStackDataList(SaveItemStack[] saveItemStacks)
    {
        ItemStackData[] itemStackDataArray = new ItemStackData[saveItemStacks.Length];

        for (int i = 0; i < saveItemStacks.Length; i++)
        {
            itemStackDataArray[i] = ConvertToItemStackData(saveItemStacks[i]);
        }

        return itemStackDataArray;
    }

    private static ItemStackData ConvertToItemStackData(SaveItemStack saveItemStack)
    {
        ItemStackData itemStackData = new ItemStackData
        {
            itemData = GameManager.Instance.itemDatabase.GetItem(saveItemStack.id),
            quantity = saveItemStack.quantity
        };

        return itemStackData;
    }

    private static List<Attack> ConvertToAttackList(List<SaveAttack> saveAttacks)
    {
        List<Attack> attacks = new List<Attack>();

        foreach (var saveAttack in saveAttacks)
        {
            Attack attack = GameManager.Instance.attackDataBase.GetAttackById(saveAttack.id);
            if (attack != null)
            {
                attacks.Add(attack);
            }
        }

        return attacks;
    }

    public static bool SaveExists()
    {
        return File.Exists(savePath);
    }
    
    #if UNITY_EDITOR
    [UnityEditor.MenuItem("Test/Save Game")]
    public static void TestSave() {
        GameManager game = GameObject.FindObjectOfType<GameManager>();
        if (game != null) Save(game);
        else Debug.LogWarning("No GameManager found in scene.");
    }

    [UnityEditor.MenuItem("Test/Load Game")]
    public static void TestLoad() {
        GameManager game = GameObject.FindObjectOfType<GameManager>();
        if (game != null) Load(game);
        else Debug.LogWarning("No GameManager found in scene.");
    }
    #endif

}
