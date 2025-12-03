using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using TMPro;
using System;

public class CombatUIManager : MonoBehaviour
{
    public static CombatUIManager Instance { get; private set; }
    
    public CombatManager combatManager;
    public CameraManager cameraController;

    [Header("Boutons d’action")]
    public Button deplacementButton;

    [Header("Zone de sélection d’unité")]
    public Transform playerUnitPanel;   // contiendra les boutons des unités  
    public Button unitButtonPrefab;     // prefab d’un bouton pour une unité

    public Transform AttackPanel;       // contiendra les boutons des attaques
    public Button attackButtonPrefab;   // prefab d’un bouton pour une attaque

    public Transform pfDamagePopup;

    private List<Button> unitButtons = new List<Button>();
    private List<Button> oneSelectableButtons = new List<Button>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void Start()
    {
        bool playerStarts = combatManager.IsPlayerTurn();        // Brancher les boutons fixes
        deplacementButton.onClick.AddListener(OnDeplacementClicked);

        DisplayAttackOptions(combatManager.playerUnits[0]);

        // Générer les boutons pour chaque unité
        foreach (var unit in combatManager.playerUnits)
        {
            Button b = Instantiate(unitButtonPrefab, playerUnitPanel);
            unitButtons.Add(b);
        }

        for (int i = 0; i < combatManager.playerUnits.Count; i++)
        {
            ButtonUnitCombatHandler buttonUnit = unitButtons[i].GetComponent<ButtonUnitCombatHandler>();
            buttonUnit.Init(unitButtons, combatManager.playerUnits[i]);
        }

        combatManager.SelectUnit(combatManager.playerUnits[0]);

        //on affiche les attaques
    }

    void Update()
    {
        if (combatManager.SelectedUnit != null)
        {
            cameraController.FocusOnEntity(combatManager.SelectedUnit);
        }
    }

    void OnEndTurnClicked()
    {
        Debug.Log("Bouton End Turn cliqué");
        combatManager.NextTurn();
    }

    void OnDeplacementClicked()
    {
        Debug.Log("Deplacement cliqué");
        if (combatManager.SelectedUnit is PlayerUnit playerUnit)
        {
            combatManager.MoveUnit();
        }
    }

    public void OnSelectUnit(PlayerUnit unit)
    {
        combatManager.SelectUnit(unit);
    }

    public void DisplayAttackOptions(PlayerUnit selectedUnit)
    {
        foreach (Transform child in AttackPanel)
        {
            Destroy(child.gameObject);
        }

        oneSelectableButtons.Clear();

        foreach (var attack in selectedUnit.unitData.attacks)
        {
            Button b = Instantiate(attackButtonPrefab, AttackPanel);
            oneSelectableButtons.Add(b);
        }

        for (int i = 0; i < selectedUnit.unitData.attacks.Count; i++)
        {
            ButtonAttackCombatHandler buttonAttack = oneSelectableButtons[i].GetComponent<ButtonAttackCombatHandler>();
            buttonAttack.unit = selectedUnit;
            buttonAttack.Init(oneSelectableButtons, selectedUnit.unitData.attacks[i]);
        }
    }

    public void HighlightValidTargets()
    {
        List<EnemyUnit> enemiesInRange = combatManager.GetEnnemyInRange();

        foreach (var enemy in enemiesInRange)
        {
            enemy.SetHighlight(true);
        }
    }

    internal void DeselectAttack()
    {
        foreach (var button in oneSelectableButtons)
        {
            button.interactable = true;
        }
        
        foreach (var enemy in combatManager.enemyUnits)
        {
            enemy.SetHighlight(false);
        }
    }

    internal void ShowDamagePopup(Vector3 position, int damage)
    {
        //pour position qui varie  en x et y un peu au hasard
        position.x += UnityEngine.Random.Range(-0.5f, 1f);
        position.y += UnityEngine.Random.Range(-0.5f, 0.5f);

        Transform damagePopupTransform = Instantiate(pfDamagePopup, position, Quaternion.identity);
        DamagePopup popup = damagePopupTransform.GetComponent<DamagePopup>();
        popup.Setup(damage);
    }
}
