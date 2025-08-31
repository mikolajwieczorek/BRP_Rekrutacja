using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UiView : MonoBehaviour
{
    public bool IsActive => gameObject.activeSelf;
    
    [Header("UI Navigation")]
    [SerializeField] private GameObject _firstSelectionObject;

    [Header("UI VIEW elements")] [SerializeField]
    private bool UnpauseOnClose = false;

    [SerializeField] private bool CloseOnNewView = true;
    [SerializeField] private Button BackButon;
    
    private UiView _parentView;

    private UiView _activeViewOnTop;

    public virtual void Awake()
    {
        BackButon.onClick.AddListener(() => DisableView_OnClick(this));
    }

    public void ActiveView_OnClick(UiView viewToActive)
    {
        _activeViewOnTop = viewToActive;
        viewToActive.SetParentView(this);
        viewToActive.ActiveView();
        this.ActiveView(!CloseOnNewView);
    }

    private void DisableView_OnClick(UiView viewToDisable)
    {
        viewToDisable.DisableView();
    }

    public void DestroyView_OnClick(UiView viewToDisable)
    {
        viewToDisable.DestroyView();
    }

    public void SetParentView(UiView parentView)
    {
        _parentView = parentView;
    }

    public void ActiveView(bool active)
    {
        this.gameObject.SetActive(active);
    }

    protected virtual void OnActivateView()
    {
        
    }

    protected virtual void OnDeactivateView()
    {
        
    }

    public void ActiveView(Action onBackButtonAction = null)
    {
        if (onBackButtonAction != null) BackButon.onClick.AddListener(() => onBackButtonAction());

        if (!gameObject.activeSelf) this.ActiveView(true);
        
        if(_firstSelectionObject)
            EventSystem.current.SetSelectedGameObject(_firstSelectionObject);
        
        OnActivateView();
    }

    public void DisableView()
    {
        if (_parentView != null)
        {
            _parentView.ActiveView();
        }

        if (_activeViewOnTop)
        {
            _activeViewOnTop.DisableView();
        }
        
        if (UnpauseOnClose) GameControlller.Instance.IsPaused = false;

        this.ActiveView(false);
        
        OnDeactivateView();
    }
    
    public void DestroyView()
    {
        if (_parentView != null)
        {
            _parentView.ActiveView();
        }

        Destroy(this.gameObject);
    }

    public void DisableBackButton()
    {
        BackButon.gameObject.SetActive(false);
    }

    public Button GetBackButton()
    {
        return BackButon;
    }
}