using System;
using UnityEditor.SearchService;
using UnityEngine;

public class BuildingEntrenceExitTrigger : TeleportPoint
{
    public string destinationNom; //pour le SceneTransitionManager list

    public string destinationScene;

    private void OnTriggerEnter2D(Collider2D collision)
    {   
        if (collision.CompareTag("Player"))
        {
            SceneTransitionManager.Instance.ChangeSceneAndTeleportPlayer(destinationScene, destinationNom);
        }
    }
} 