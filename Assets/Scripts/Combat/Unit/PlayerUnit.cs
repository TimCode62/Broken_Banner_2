using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class PlayerUnit : Unit
{
    private LineRenderer line;
    private Vector3? previewPos = null;
    private bool isMovingSelected;

    void Start()
    {
        isMovingSelected = false;
        line = GetComponent<LineRenderer>();
        line.positionCount = 0; // pas de ligne au début
    }

    void Update()
    {
        if (IsSelected && isMovingSelected)
        {
            if (targetPos == null)
            {
                ShowMovePreview();

                if (Input.GetMouseButtonDown(0) && previewPos.HasValue)
                {
                    // Déplacement jusqu'à la position prévisualisée
                    targetPos = previewPos.Value;

                    // 👉 Dès qu'on commence à bouger, on cache la ligne
                    line.positionCount = 0;

                    int cost = MoveCost();
                    currentActionPoint -= cost;
                }   
            }
            else
            {
                MoveTowardsTarget();
            }
        }
    }

    public bool IsMovingSelected
    {
        get { return isMovingSelected; }
        set { isMovingSelected = value; }
    }

    // Position cible du déplacement
    private Vector3? targetPos = null;

    void ShowMovePreview()
    {
        Vector3 mousePos = Input.mousePosition;
        Vector3 worldPos = Camera.main.ScreenToWorldPoint(mousePos);
        worldPos.z = 0f;

        // Vecteur entre perso et souris
        Vector3 dir = worldPos - transform.position;

        // Si trop loin → on limite à la vitesse max
        if (dir.magnitude > unitData.speed)
            dir = dir.normalized * unitData.speed;

        // Position finale preview
        Vector3 finalPos = transform.position + dir;
        previewPos = finalPos;

        // Dessine la ligne
        line.positionCount = 2;
        line.SetPosition(0, transform.position);
        line.SetPosition(1, finalPos);
    }

    void MoveTowardsTarget()
    {
        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPos.Value,
            unitData.speed * Time.deltaTime
        );

        if (transform.position == targetPos.Value)
        {
            targetPos = null;
            line.positionCount = 0; // enlève la ligne quand arrivé
            isMovingSelected = false; 
            Debug.Log(unitData.unitName + " est arrivé !");
        }
    }

    private int MoveCost()
    {
        return Mathf.CeilToInt(Vector3.Distance(transform.position, targetPos ?? transform.position));
    }
}
