using UnityEngine;

public class ButtonEndTurnCombatHandler : ButtonBaseCombatHandler
{
    protected override void ButtonBaseAction()
    {
        if (combatUIManager.combatManager.IsPlayerTurn())
        {
            combatUIManager.combatManager.NextTurn();
        }
    }
}