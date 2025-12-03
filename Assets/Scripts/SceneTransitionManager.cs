using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTransitionManager : MonoBehaviour
{
    public static SceneTransitionManager Instance;
    public Dictionary<string, DestinationPoint> teleportationPoints;
    private bool isTeleporting = false;
    private string nextDestinationName;
    private string nextSceneName;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        teleportationPoints = new Dictionary<string, DestinationPoint>();

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    public void RegisterTeleportPoint(TeleportPoint point)
    {
        teleportationPoints.Add(point.originNom, new DestinationPoint
        {
            scene = SceneManager.GetActiveScene().name,
            point = point
        });
    }

    public void ChangeSceneAndTeleportPlayer(string nextScene, string nomDestination)
    {
        nextSceneName = nextScene;
        nextDestinationName = nomDestination;
        SceneManager.LoadScene(nextSceneName);
    }

    public void TeleportPlayer(Transform player, Transform destination)
    {
        if (isTeleporting) return;
        StartCoroutine(TeleportCoroutine(player, destination));
    }

    private IEnumerator TeleportCoroutine(Transform player, Transform destination)
    {
        isTeleporting = true;

        // TODO: fade out
        player.position = destination.position;
        // TODO: fade in

        yield return new WaitForSeconds(0.2f);
        isTeleporting = false;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        StartCoroutine(WaitForSceneReady());
        GameObject player = GameObject.FindGameObjectWithTag("Player");

        if (player != null && !string.IsNullOrEmpty(nextDestinationName) && teleportationPoints.ContainsKey(nextDestinationName))
        {
            DestinationPoint destination = teleportationPoints[nextDestinationName];
            TeleportPlayer(player.transform, destination.point.transform);
        }
    }
    
    private IEnumerator WaitForSceneReady()
    {
        yield return null; // attend une frame
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        
        if (player != null && teleportationPoints.ContainsKey(nextDestinationName))
        {
            DestinationPoint destination = teleportationPoints[nextDestinationName];
            TeleportPlayer(player.transform, destination.point.transform);
        }
    }
}
