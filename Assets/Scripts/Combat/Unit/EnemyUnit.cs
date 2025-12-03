using UnityEngine;

public class EnemyUnit : Unit
{

    private bool isTargetable = false;
    private Renderer rend;
    private Color baseColor;
    private void Start()
    {
        rend = GetComponent<Renderer>();
        baseColor = rend.material.color;
    }

    public void SetHighlight(bool active)
    {
        isTargetable = active;
        rend.material.color = active ? Color.red : baseColor;
    }
}
