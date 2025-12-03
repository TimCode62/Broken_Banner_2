using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ButtonBaseCombatHandler : MonoBehaviour
{
    public CombatUIManager combatUIManager;
    internal Button button;
    [SerializeField] internal TMP_Text label;


    protected void Awake()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(OnClicked);
        if (label == null)
            label = GetComponentInChildren<TMP_Text>();
    }

    protected void OnClicked()
    {
        ButtonBaseAction();
    }

    protected virtual void ButtonBaseAction()
    {
        throw new System.NotImplementedException();
    }
}