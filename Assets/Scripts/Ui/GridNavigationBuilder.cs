using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class GridNavigationBuilder : MonoBehaviour
{
    [SerializeField] private GridLayoutGroup _gridLayout;
    [SerializeField] private Button _exitButton;

    private void Start()
    {
        SetupNavigation();
    }

    public void SetupNavigation(bool selectFirstObject = false)
    {
        List<Selectable> items = new List<Selectable>();

        foreach (Transform child in _gridLayout.transform)
        {
            if (child.gameObject.activeSelf && child.TryGetComponent(out Selectable selectable))
                items.Add(selectable);
        }

        int columns = Mathf.Max(1, _gridLayout.constraintCount);

        for (int i = 0; i < items.Count; i++)
        {
            Navigation nav = new Navigation { mode = Navigation.Mode.Explicit };

            nav.selectOnLeft = i <= 0 ? items[i] : items[i - 1];
            nav.selectOnRight = i >= items.Count - 1 ? items[i] : items[i + 1];
            nav.selectOnUp = i - columns < 0 ? _exitButton : items[i - columns];
            nav.selectOnDown = i + columns >= items.Count ? _exitButton : items[i + columns];

            items[i].navigation = nav;
        }

        if (selectFirstObject && items.Count > 0)
        {
            EventSystem.current.SetSelectedGameObject(items[0].gameObject);
        }
    }
}