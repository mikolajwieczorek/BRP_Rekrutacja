using System;
using UnityEngine;
using UnityEngine.UI;

public class DynamicToggleNavigationFix : MonoBehaviour
{
    private enum navigateDirection
    {
        top,
        down,
        left,
        right
    }
    [SerializeField] private navigateDirection _navigateDirection;
    
    [SerializeField] private Selectable _thisSelectable;
    [SerializeField] private Selectable _extraSelectable;
    [SerializeField] private Selectable _prevSelectable;
    [SerializeField] private Selectable _nextSelectable;

    private void Awake()
    {
        OnToggleChecked(false);
    }

    public void OnToggleChecked(bool isOn)
    {
        var nav = _thisSelectable.navigation;

        nav.mode = Navigation.Mode.Explicit;

        switch (_navigateDirection)
        {
            case navigateDirection.top:
                nav.selectOnUp = isOn ? _extraSelectable : _nextSelectable;
                nav.selectOnDown = _prevSelectable;
                break;
            case navigateDirection.down:
                nav.selectOnDown = isOn ? _extraSelectable : _nextSelectable;
                nav.selectOnUp = _prevSelectable;
                break;
            case navigateDirection.left:
                nav.selectOnLeft = isOn ? _extraSelectable : _nextSelectable;
                nav.selectOnRight = _prevSelectable;
                break;
            case navigateDirection.right:
                nav.selectOnRight = isOn ? _extraSelectable : _nextSelectable;
                nav.selectOnLeft = _prevSelectable;
                break;
        }
        
        _thisSelectable.navigation = nav;
    }
}
