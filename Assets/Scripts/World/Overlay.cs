using Unity.VisualScripting;
using UnityEngine;

public class Overlay : MonoBehaviour
{
    public SpriteRenderer sp;
    private int behind = 2;
    private int front = 4;
    public void OnTriggerEnter2D(Collider2D collision)
    {
        sp.sortingOrder = behind;
    }

    public void OngerExit2D(Collider2D collision)
    {
        sp.sortingOrder = front;     
    }
}