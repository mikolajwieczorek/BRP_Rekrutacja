using System;
using UnityEngine;

public class GUIController : MonoBehaviour
{

    #region singleton

    public static GUIController Instance;

    private void Awake()
    {
        DisableOnStartObject.SetActive(false);
        Instance = this;
    }

    #endregion

    [SerializeField] private GameObject DisableOnStartObject;
    [SerializeField] private RectTransform ViewsParent;
    [SerializeField] private GameObject InGameGuiObject;
    [SerializeField] private PopUpView PopUp;
    [SerializeField] private PopUpScreenBlocker ScreenBlocker;

    [SerializeField] private UiView _pauseView;
    [SerializeField] private UiView _inventoryView;
    
    private void Start()
    {
        if (ScreenBlocker) ScreenBlocker.InitBlocker();
        ConnectToInputEvents(true);
    }

    private void OnDestroy()
    {
        ConnectToInputEvents(false);
    }

    public void ConnectToInputEvents(bool connect)
    {
        if (connect)
        {
            InputManager.OnEscapeEv += ShowHidePauseMenu;
            InputManager.OnInventoryEv += ShowHideInventoryMenu;
        } 
        else
        {
            InputManager.OnEscapeEv -= ShowHidePauseMenu;
            InputManager.OnInventoryEv -= ShowHideInventoryMenu;
        }
    }

    private void ShowHideInventoryMenu()
    {
        if (_pauseView.IsActive)
            return;
        
        if (GameControlller.Instance.IsPaused)
        {
            if (_inventoryView.gameObject.activeSelf)
            {
                _inventoryView.DisableView();
                ActiveInGameGUI(true);
                GameControlller.Instance.IsPaused = false;
            }
        }
        else
        {
            _inventoryView.ActiveView(() => ActiveInGameGUI(true));
            ActiveInGameGUI(false);
            GameControlller.Instance.IsPaused = true;
        }
    }

    private void ShowHidePauseMenu()
    {
        if (_inventoryView.IsActive)
            return;
        
        if (GameControlller.Instance.IsPaused)
        {
            _pauseView.DisableView();
            ActiveInGameGUI(true);
            GameControlller.Instance.IsPaused = false;
        }
        else
        {
            _pauseView.ActiveView(() => ActiveInGameGUI(true));
            ActiveInGameGUI(false);
            GameControlller.Instance.IsPaused = true;
        }
    }

    private void ActiveInGameGUI(bool active)
    {
        InGameGuiObject.SetActive(active);
        if(active)
            EnenmiesController.Instance.AttachEnemiesButtonsNavigation();
    }

    public void ShowPopUpMessage(PopUpInformation popUpInfo)
    {
        PopUpView newPopUp = Instantiate(PopUp, ViewsParent) as PopUpView;
        newPopUp.ActivePopUpView(popUpInfo);
    }

    public void ActiveScreenBlocker(bool active, PopUpView popUpView)
    {
        if (active) ScreenBlocker.AddPopUpView(popUpView);
        else ScreenBlocker.RemovePopUpView(popUpView);
    }

    #region IN GAME GUI Clicks

    public void InGameGUIButton_OnClick(UiView viewToActive)
    {
        viewToActive.ActiveView(() => ActiveInGameGUI(true));

        ActiveInGameGUI(false);
        GameControlller.Instance.IsPaused = true;
    }

    public void ButtonQuit()
    {
        Application.Quit();
    }
    
    #endregion
}