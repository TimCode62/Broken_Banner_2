using UnityEngine;

public class PlayerInputHandler : MonoBehaviour
{
    public Vector2 direction { get; private set; }
    private bool interactPressed { get; set; }

    void Update()
    {
        direction = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")).normalized;

        //interactPressed = Input.GetButtonDown("Interact");
    }
}