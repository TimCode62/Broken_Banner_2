using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class ButtonUnitCombatHandler : ButtonGroupeCombatHandler
{
    public PlayerUnit unit;

    public void Init(List<Button> listeButtons, PlayerUnit unit)
    {
        this.unit = unit;
        label.text = unit.name;
        base.Init(listeButtons);
    }

    protected override void ButtonAction()
    {
        CombatUIManager.Instance.OnSelectUnit(unit);
        CombatUIManager.Instance.DisplayAttackOptions(unit);
    }
}