using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System.Collections;

[RequireComponent(typeof(ScrollRect))]
public class ScrollRectFollowSelection : MonoBehaviour
{
    [SerializeField] private ScrollRect scrollRect;
    [SerializeField] private RectTransform viewport;
    [SerializeField] private RectTransform content;

    private GameObject _lastSelected;

    private void Awake()
    {
        if (scrollRect == null) scrollRect = GetComponent<ScrollRect>();
        if (viewport == null) viewport = scrollRect.viewport;
        if (content == null) content = scrollRect.content;
    }

    private void Update()
    {
        var selected = EventSystem.current != null ? EventSystem.current.currentSelectedGameObject : null;
        if (selected == null || selected == _lastSelected) return;
        if (content == null || viewport == null) return;
        
        if (!selected.transform.IsChildOf(content)) return;

        
        MoveToSelected(selected);
    }

    private void MoveToSelected(GameObject selected)
    {
        _lastSelected = selected;
        Canvas.ForceUpdateCanvases();
        RectTransform objectRect = selected.GetComponent<RectTransform>();

        Vector2 selectedObjectLocalPos = content.InverseTransformPoint(objectRect.position);
        Vector2 viewportLocalPos = content.InverseTransformPoint(viewport.position);
        
        Vector2 diff = selectedObjectLocalPos - viewportLocalPos;
        Vector2 targetAnchoredPos = content.anchoredPosition - diff;
        
        targetAnchoredPos.x = content.anchoredPosition.x;
        
        float contentHeight = content.rect.height;
        float viewportHeight = viewport.rect.height;
        
        float minY = 0;
        float maxY = contentHeight - viewportHeight;
        maxY = Mathf.Max(0, maxY);
        
        targetAnchoredPos.y = Mathf.Clamp(targetAnchoredPos.y, minY, maxY);

        content.anchoredPosition = targetAnchoredPos;
    }
}
