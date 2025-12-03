using UnityEngine;
using UnityEngine.UIElements;

public class CameraManager : MonoBehaviour
{
    private Camera cam;
    public void Awake()
    {
        cam = Camera.main;
    }
    public void FocusOnEntity(Unit unit)
    {
        transform.position = new Vector3(unit.transform.position.x, unit.transform.position.y, unit.transform.position.z - 5);
    }

    public void FocusOnBuilding(Vector3 cameraPositon, float zoom)
    {
        cam.orthographicSize = zoom;
        cam.transform.position = cameraPositon;
    }
}
