using UnityEngine;

using System.Collections.Generic;
using Unity.VisualScripting;

public enum BattleState { START, PLAYER_TURN, ENEMY_TURN, VICTORY, DEFEAT }


//Manage le système de combat du début jusqu'à la fin

//Dit si c'est les ennemis ou nous qui commencons basé sur la chance
//Capable de jouer un tour que ca soit pour nous ou les ennemis
//Capable pour le tour de nous de changer facilement d'unité pour jouer leur tour avec vu sur la courante unité
//Détecter la fin de la partie

public class CombatManager : MonoBehaviour
{
    //a mettre en privé après
    public static CombatManager Instance;
    public List<PlayerUnit> playerUnits;
    public List<EnemyUnit> enemyUnits;
    private bool playerTurn;
    private Unit selectedUnit = null;

    [SerializeField]
    private BattleState battleState;
    private Attack currentAttack;
    private bool isChoosingTarget;
    private int limiteStat = 5;
    private float amplificatorPerforation = 0.2f;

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
        isChoosingTarget = false;
        battleState = BattleState.START;
        playerTurn = false;//!WhoBegin();
        NextTurn();
    }

    void Update()
    {
        switch (battleState)
        {
            case BattleState.START:
                // Initialisation du combat
                break;
            case BattleState.PLAYER_TURN:
                HandlePlayerInput();
                break;
            case BattleState.ENEMY_TURN:
                HandleEnemyInput();
                break;
            case BattleState.VICTORY:
                // Gérer la victoire
                break;
            case BattleState.DEFEAT:
                // Gérer la défaite
                break;
        }

        
    }

    private void HandleEnemyInput()
    {
        foreach (var enemy in enemyUnits)
        {
            bool attacked = false;
            if (enemy.IsAlive)
            {
                // Logique simple : attaquer la première unité jouable à portée
                foreach (var player in playerUnits)
                {
                    attacked = false;
                    if (attacked) break;

                    for (int i = 0; i < enemy.unitData.attacks.Count; i++)
                    {
                        if (player.IsAlive && enemy.CanAttack(enemy.unitData.attacks[i], player))
                        {
                            Attack(enemy, player, enemy.unitData.attacks[i]);
                            break;
                        }
                    }
                }
                if (!attacked && !enemy.HasAlreadyMoved)
                {
                    // Déplacement simple : se rapprocher de la première unité jouable
                    foreach (var player in playerUnits)
                    {
                        if (player.IsAlive)
                        {
                            Vector3 direction = (player.transform.position - enemy.transform.position).normalized;
                            Vector3 newPosition = enemy.transform.position + direction; // Déplacement d'une unité vers le joueur
                            enemy.transform.position = newPosition;
                            enemy.HasAlreadyMoved = true;
                            break;
                        }
                    }
                }
            }
        }
        NextTurn();
    }

    private void HandlePlayerInput()
    {
        if (IsChoosingTarget && Input.GetMouseButtonDown(0))
        {
            // Convertit la position de la souris (en pixels) en coordonnées du monde (en unités Unity)
            Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);

            // Lance un raycast 2D à cet endroit (direction nulle car on ne veut pas tirer un "laser", juste vérifier le point)
            RaycastHit2D hit = Physics2D.Raycast(mousePos, Vector2.zero);

            if (hit.collider != null)
            {
                EnemyUnit enemy = hit.collider.GetComponent<EnemyUnit>();
                if (enemy != null && TestPerforation(enemy))
                {
                    Debug.Log("Cible sélectionnée : " + enemy.name);
                    Attack(selectedUnit, enemy, currentAttack); // tu déclenches ton attaque
                    IsChoosingTarget = false; // on sort du mode sélection
                    DeselectionnerAttaque();
                    enemy.SetHighlight(false);
                }
            }
        }
    }

    private void DeselectionnerAttaque()
    {
        currentAttack = null;
        if (selectedUnit is PlayerUnit playerUnit)
        {
            playerUnit.IsMovingSelected = false;
        }
        CombatUIManager.Instance.DeselectAttack();
    }

    //tour complet avec toutes les unités qui ont joué
    public void NextTurn()
    {
        if (CheckEnd())
        {
            return;
        }

        ResetTurn();
        playerTurn = !playerTurn;

        if (playerTurn)
        {
            PlayerTurn();
        }
        else
        {
            EnnemyTurn();
        }
    }

    public bool IsPlayerTurn()
    {
        return playerTurn;
    }

    public Unit SelectedUnit
    {
        get { return selectedUnit; }
    }

    //Si on passe pas d'attaque en paramètre, on utilise l'attaque courante, sert pour l'instant aux attaques du player
    public void Attack(Unit attacker, Unit target, Attack attack)
    {
        if (attacker == null || attack == null || target == null)
            return;

        if (attack == null)
            attack = currentAttack;

        attacker.Attack(target, attack);
        CombatUIManager.Instance.ShowDamagePopup(target.transform.position, attack.attackData.damage);
    }

    public void SelectUnit(PlayerUnit unit)
    {
        if (playerUnits.Contains(unit) && unit.IsAlive && unit.CanAct())
        {
            ResetSelectedUnit();
            selectedUnit = unit;
            unit.IsSelected = true;
        }
    }

    public List<EnemyUnit> GetEnnemyInRange()
    {
        List<EnemyUnit> enemiesInRange = new List<EnemyUnit>();

        if (selectedUnit == null || currentAttack == null)
            return enemiesInRange;

        foreach (var enemy in enemyUnits)
        {
            if (enemy.IsAlive && currentAttack.IsEnoughRange(selectedUnit, enemy))
            {
                enemiesInRange.Add(enemy);
            }
        }

        return enemiesInRange;
    }

    public Attack CurrentAttack
    {
        get { return currentAttack; }
        set { currentAttack = value; }
    }

    public bool IsChoosingTarget
    {
        get { return isChoosingTarget; }
        set { isChoosingTarget = value; }
    }
    
    public void MoveUnit()
    {
        if (selectedUnit is PlayerUnit playerUnit && !playerUnit.HasAlreadyMoved)
        {
            playerUnit.IsMovingSelected = true;
            playerUnit.HasAlreadyMoved = true;
        }
    }

    private void ResetSelectedUnit()
    {
        if (selectedUnit != null)
        {
            selectedUnit.IsSelected = false;
            selectedUnit = null;
        }
    }

    private void ResetTurn()
    {
        ResetSelectedUnit();
        ResetUnit();
    }

    private void ResetUnit()
    {
        foreach (var unit in playerUnits)
        {
            unit.IsSelected = false;
            unit.HasAlreadyMoved = false;
            unit.ResetActionPoint();
        }

        foreach (var unit in enemyUnits)
        {
            unit.HasAlreadyMoved = false;
            unit.ResetActionPoint();
        }
    }

    private bool TestPerforation(EnemyUnit target)
    {
        if (currentAttack.attackData.perforation >= target.unitData.defense)
        {
            return true;
        }
        else
        {
            int difference = target.unitData.defense - currentAttack.attackData.perforation; //positif
            return Random.value < Mathf.Abs(difference - limiteStat) * amplificatorPerforation;
        }
    }

    private void EnnemyTurn()
    {
        battleState = BattleState.ENEMY_TURN;
    }

    private void PlayerTurn()
    {
        battleState = BattleState.PLAYER_TURN;
        if (AllUnitsExhausted())
        {
            NextTurn();
        }

        if (selectedUnit != null)
        {
            if (!selectedUnit.CanAct() || !selectedUnit.IsAlive)
            {
                SelectNextAvailableUnit();
            }
        }
    }
    private bool WhoBegin()
    {
        System.Random rnd = new System.Random();
        int random = rnd.Next(0, 2); // renvoie 0 ou 1

        return random == 0;
    }

    private bool AllUnitsExhausted()
    {
        foreach (var unit in playerUnits)
        {
            if (unit.CanAct())
                return false;
        }
        return true;
    }

    private bool CheckEnd()
    {
        if (enemyUnits.TrueForAll(unit => !unit.IsAlive))
        {
            battleState = BattleState.VICTORY;
            Debug.Log("Tous les ennemis sont morts. Vous avez gagné !");
            return true;
        }

        if (playerUnits.TrueForAll(unit => !unit.IsAlive))
        {
            battleState = BattleState.DEFEAT;
            Debug.Log("Tous vos unités sont mortes. Vous avez perdu !");
            return true;
        }

        return false;
    }

    private void SelectNextAvailableUnit()
    {
        foreach (Unit unit in playerUnits)
        {
            if (unit.IsAlive && unit.CanAct())
            {
                selectedUnit = unit;
                return;
            }
        }

        selectedUnit = null; // Aucune unité disponible
    }
}
