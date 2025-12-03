using System.Collections.Generic;
using UnityEngine.UI;
using TMPro;
using UnityEngine;

public class ButtonAttackCombatHandler : ButtonGroupeCombatHandler
{
    public Attack attack;
    public PlayerUnit unit;

    
    public void Init(List<Button> listeButtons, Attack attack)
    {
        this.attack = attack;
        label.text = attack.attackData.attackName;
        base.Init(listeButtons);
    }
   
    protected override void ButtonAction()
    {
        if (unit is PlayerUnit playerUnit)
        {
            CombatUIManager.Instance.combatManager.CurrentAttack = attack;
            CombatUIManager.Instance.HighlightValidTargets();
            CombatUIManager.Instance.combatManager.IsChoosingTarget = true;
            playerUnit.IsMovingSelected = false;
        }
    }
}