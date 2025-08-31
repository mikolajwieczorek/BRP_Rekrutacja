using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ActionsPanelCombat : MonoBehaviour
{
    [SerializeField] private SoulEnemy _currentEnemy;
    [SerializeField] private Button _firstButton;
    
    public void Show()
    {
        gameObject.SetActive(true);
        EventSystem.current.SetSelectedGameObject(_firstButton.gameObject);
        InputManager.OnCancelEv += Hide;
    }

    private void OnDestroy()
    {
        InputManager.OnCancelEv -= Hide;
    }

    public void Hide()
    {
        gameObject.SetActive(false);
        _currentEnemy.ActiveInteractionPanel(true);
        InputManager.OnCancelEv -= Hide;
    }
}
