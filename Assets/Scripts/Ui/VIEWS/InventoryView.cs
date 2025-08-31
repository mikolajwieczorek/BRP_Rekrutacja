using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class InventoryView : UiView
{
    [SerializeField] private GridNavigationBuilder _gridNavigationBuilder;
    
    [Header("Inventory Elements")] [SerializeField]
    private SoulInformation SoulItemPlaceHolder;

    [SerializeField] private Text Description;
    [SerializeField] private Text Name;
    [SerializeField] private Image Avatar;
    [SerializeField] private Button UseButton;
    [SerializeField] private Button DestroyButton;

    private RectTransform _contentParent;
    private GameObject _currentSelectedGameObject;
    private SoulInformation _currentSoulInformation;

    public override void Awake()
    {
        base.Awake();
        _contentParent = (RectTransform)SoulItemPlaceHolder.transform.parent;
        InitializeInventoryItems();
    }

    private void InitializeInventoryItems()
    {
        for (int i = 0, j = SoulController.Instance.Souls.Count; i < j; i++)
        {
            SoulInformation newSoul = Instantiate(SoulItemPlaceHolder.gameObject, _contentParent).GetComponent<SoulInformation>();
            newSoul.SetSoulItem(SoulController.Instance.Souls[i], () => SoulItem_OnClick(newSoul));
        }

        SoulItemPlaceHolder.gameObject.SetActive(false);
    }

    private void OnEnable()
    {
        ClearSoulInformation();
    }

    protected override void OnActivateView()
    {
        base.OnActivateView();
        EventSystem.current.SetSelectedGameObject(_contentParent.GetComponentInChildren<Button>().gameObject);
    }

    protected override void OnDeactivateView()
    {
        base.OnDeactivateView();
        InputManager.OnCancelEv -= ClearSoulInformation;
    }

    private void ClearSoulInformation()
    {
        Description.text = "";
        Name.text = "";
        Avatar.sprite = null;
        SetupUseButton(false);
        SetupDestroyButton(false);

        if (_currentSelectedGameObject != null)
        {
            EventSystem.current.SetSelectedGameObject(_currentSelectedGameObject);
        }

        _currentSelectedGameObject = null;
        _currentSoulInformation = null;
        
        InputManager.OnCancelEv -= ClearSoulInformation;
    }

    public void SoulItem_OnClick(SoulInformation soulInformation)
    {
        _currentSoulInformation = soulInformation;
        _currentSelectedGameObject = soulInformation.gameObject;
        SetupSoulInformation(soulInformation.soulItem);

        InputManager.OnCancelEv += ClearSoulInformation;
    }

    private void SetupSoulInformation(SoulItem soulItem)
    {
        Description.text = soulItem.Description;
        Name.text = soulItem.Name;
        Avatar.sprite = soulItem.Avatar;
        SetupUseButton(soulItem.CanBeUsed);
        SetupDestroyButton(soulItem.CanBeDestroyed);
        
        //Checking if the soul can be used in the current localization and changing button interactability
        bool canBeUsedOnCurrentLocalization =
            GameControlller.Instance.IsCurrentLocalization(_currentSoulInformation.soulItem.UsableInLocalization);
        UseButton.interactable = canBeUsedOnCurrentLocalization;

        SetButtonsNavigation();
    }

    private void SetButtonsNavigation()
    {
        GameObject selectionObject = null;
        if (UseButton.gameObject.activeSelf && UseButton.interactable)
        {
            var nav = UseButton.navigation;
            nav.mode = Navigation.Mode.Explicit;
            nav.selectOnLeft = DestroyButton;
            nav.selectOnRight = DestroyButton;
            UseButton.navigation = nav;
            
            nav = DestroyButton.navigation;
            nav.mode = Navigation.Mode.Explicit;
            nav.selectOnLeft = UseButton;
            nav.selectOnRight = UseButton;
            DestroyButton.navigation = nav;
            
            selectionObject = UseButton.gameObject;
        }
        else
        {
            var nav = DestroyButton.navigation;
            nav.mode = Navigation.Mode.None;
            DestroyButton.navigation = nav;
            
            selectionObject = DestroyButton.gameObject;
        }
        EventSystem.current.SetSelectedGameObject(selectionObject);
    }

    private void CantUseCurrentSoul()
    {
        PopUpInformation popUpInfo = new PopUpInformation { DisableOnConfirm = true, UseOneButton = true, Header = "CAN'T USE", Message = "THIS SOUL CANNOT BE USED IN THIS LOCALIZATION" };
        GUIController.Instance.ShowPopUpMessage(popUpInfo);
    }

    private void UseCurrentSoul(bool canUse)
    {
        if (!canUse)
        {
            CantUseCurrentSoul();
        }
        else
        {
            //USE SOUL
            ScoreController.Instance.AddScore(10);
            Destroy(_currentSelectedGameObject);
            ClearSoulInformation();
            StartCoroutine(WaitForSoulDestroy());

        }
    }

    private IEnumerator WaitForSoulDestroy()
    {
        yield return null;
        _gridNavigationBuilder.SetupNavigation(true);
    }

    private void DestroyCurrentSoul()
    {
        Destroy(_currentSelectedGameObject);
        ClearSoulInformation();
        StartCoroutine(WaitForSoulDestroy());
    }

    private void SetupUseButton(bool active)
    {
        UseButton.onClick.RemoveAllListeners();
        if (active)
        {
            bool isInCorrectLocalization = GameControlller.Instance.IsCurrentLocalization(_currentSoulInformation.soulItem.UsableInLocalization);
            PopUpInformation popUpInfo = new PopUpInformation
            {
                DisableOnConfirm = isInCorrectLocalization,
                UseOneButton = false,
                Header = "USE ITEM",
                Message = "Are you sure you want to USE: " + _currentSoulInformation.soulItem.Name + " ?",
                Confirm_OnClick = () => UseCurrentSoul(isInCorrectLocalization),
                Cancel_OnClick = () => FocusOnButton(UseButton)
            };
            UseButton.onClick.AddListener(() => GUIController.Instance.ShowPopUpMessage(popUpInfo));
        }
        UseButton.gameObject.SetActive(active);
    }

    private void SetupDestroyButton(bool active)
    {
        DestroyButton.onClick.RemoveAllListeners();
        if (active)
        {
            PopUpInformation popUpInfo = new PopUpInformation
            {
                DisableOnConfirm = true,
                UseOneButton = false,
                Header = "DESTROY ITEM",
                Message = "Are you sure you want to DESTROY: " + Name.text + " ?",
                Confirm_OnClick = () => DestroyCurrentSoul(),
                Cancel_OnClick = () => FocusOnButton(DestroyButton)
            };
            DestroyButton.onClick.AddListener(() => GUIController.Instance.ShowPopUpMessage(popUpInfo));
        }

        DestroyButton.gameObject.SetActive(active);
    }

    private void FocusOnButton(Button destroyButton)
    {
        EventSystem.current.SetSelectedGameObject(destroyButton.gameObject);
    }
}