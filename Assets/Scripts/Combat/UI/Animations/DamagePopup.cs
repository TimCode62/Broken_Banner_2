using TMPro;
using UnityEngine;

public class DamagePopup : MonoBehaviour
{
    private TextMeshPro textMesh;

    private void Awake()
    {
        textMesh = GetComponent<TextMeshPro>();
    }

    public void Setup(int damageAmount)
    {
        textMesh.text = damageAmount.ToString();
        Destroy(gameObject, 1f);
    }

    private void Update()
    {
        transform.position += new Vector3(0, 1f * Time.deltaTime, 0);
        float alpha = Mathf.Lerp(1f, 0f, 1f * Time.deltaTime);
        textMesh.color = new Color(textMesh.color.r, textMesh.color.g, textMesh.color.b, alpha);
    }
}