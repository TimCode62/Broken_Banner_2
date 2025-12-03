using UnityEngine;

public class BootStrap : MonoBehaviour
{
    void Start()
    {
        SaveSystem.Load(GameManager.Instance);
        SceneTransitionManager.Instance.ChangeSceneAndTeleportPlayer("Spawn", "Spawn");
    }
}