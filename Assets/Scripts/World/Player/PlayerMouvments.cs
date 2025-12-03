using UnityEngine;

public class PlayerMouvments : MonoBehaviour
{
    public float moveSpeed = 5f;
    private bool SetOnStairs { get; set; } = false;
    private Rigidbody2D rb;

    public void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void Move(Vector2 direction)
    {
        if (SetOnStairs)
        {
            //changer vitesse
        }
        else
        {
            rb.linearVelocity = direction * moveSpeed;
        }
    }

    public void StopMovement()
    {
        rb.linearVelocity = Vector2.zero;
    }
}