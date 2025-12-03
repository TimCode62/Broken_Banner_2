using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    public List<PlayerUnit> playerTeam = new List<PlayerUnit>();
    public Inventory inventory;
    public ItemDatabase itemDatabase;
    public AttackDataBase attackDataBase;

    //contient la scène et la position du joueur
    public PlayerState playerState;
    public GameObject playerPrefab;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Add your game management methods here
}