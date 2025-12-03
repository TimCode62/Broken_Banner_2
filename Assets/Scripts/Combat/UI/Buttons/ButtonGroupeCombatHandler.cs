using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ButtonGroupeCombatHandler : ButtonBaseCombatHandler
{
    internal List<Button> listeButtons;

    public void Init(List<Button> listeButtons)
    {
        this.listeButtons = listeButtons;
    }

    protected override void ButtonBaseAction()
    {
        foreach (var otherButton in listeButtons)
        {
            if (otherButton != button)
                otherButton.interactable = true;

            ButtonAction();
            button.interactable = false;
        }

        ButtonAction();
    }
    
    protected virtual void ButtonAction()
    {
        throw new NotImplementedException();
    }
}

