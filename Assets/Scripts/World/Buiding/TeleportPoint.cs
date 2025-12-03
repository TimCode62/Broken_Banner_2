using UnityEngine;

public class TeleportPoint : MonoBehaviour
{
    public string originNom; //pour le SceneTransitionManager list
    internal bool justTeleported = false;
    
    void Start()
    {
        if (SceneTransitionManager.Instance != null)
        {
            SceneTransitionManager.Instance.RegisterTeleportPoint(this);
        }
    }
}