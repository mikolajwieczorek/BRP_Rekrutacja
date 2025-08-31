using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class InteractionPanel : MonoBehaviour
{
    [SerializeField] private SoulEnemy _currentEnemy;
    
    [SerializeField] private Button _combatButton;
    public Button CombatButton => _combatButton;
    
    public void SetupButtonNavigation(Navigation navigation)
    {
        _combatButton.navigation = navigation;
    }

    public void SetButtonAsSelected()
    {
        EventSystem.current.SetSelectedGameObject(_combatButton.gameObject);
    }

    public void Show()
    {
        gameObject.SetActive(true);
        SetButtonAsSelected();
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }
}
