using UnityEngine;
using UnityEngine.AI;

public class PlayerController : MonoBehaviour
{
    private PlayerInputHandler playerInputHandler;
    private PlayerMouvments playerMouvments;
    private bool canMove = true;
    public int layer { get; set; } = 0;
    public void Awake()
    {
        playerInputHandler = GetComponent<PlayerInputHandler>();
        playerMouvments = GetComponent<PlayerMouvments>();
    }

    public void Update()
    {
        if (canMove)
        {
            playerMouvments.Move(playerInputHandler.direction);
        }
        else
        {
            playerMouvments.StopMovement();
        }
    }
   
   public void SetCanMove(bool value)
    {
        canMove = value;
    }
}