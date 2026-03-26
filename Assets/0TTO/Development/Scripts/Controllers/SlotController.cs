using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using TMPro;
using UnityEngine.UI;

public class SlotController : DragHandler, ISnapper
{
    public SlotControllerData Data;
    public TextMeshProUGUI LevelText;
    public TextMeshProUGUI PriceText;
    public Button UpgradeButton;
    public Image UpgradeButtonDeactiveImage;

    public Canvas UnlockCanvas;
    public Button UnlockButton;
    public Image UnlockButtonDeactiveImage;
    public TextMeshProUGUI UnlockPriceText;

    [field: SerializeField] public MoneyCharController MoneyChar { get; private set; }

    [SerializeField] private InGameEventChannel m_InGameEventChannel;

    public bool IsEmpty => MoneyChar == null;

    private const float SPAWN_COOLDOWN = 5f;
    private float m_SpawnCooldownElapsedTime;

    protected override void Awake()
    {
        base.Awake();
        m_InGameEventChannel.MoneyUpdatedEvent += OnMoneyUpdate;
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();

        m_InGameEventChannel.MoneyUpdatedEvent -= OnMoneyUpdate;
    }

    private void Update()
    {
        if (IsEmpty && GameManager.Instance.State == GameState.Playing)
        {
            Utils.WithCooldown(SPAWN_COOLDOWN, ref m_SpawnCooldownElapsedTime, SpawnMoneyChar);
        }
    }

    private void SpawnMoneyChar()
    {
        MoneyCharController moneyChar = ObjectPooler.Instance.SpawnFromPool("moneyChar", Vector3.zero, Quaternion.identity, false).GetComponent<MoneyCharController>();

        Vector3 slotPosition = transform.position;
        slotPosition.y += 3f;
        moneyChar.CachedTransform.position = slotPosition;
        moneyChar.ChangeValue(GameManager.Instance.GetIncrementalValueInt(IncrementalType.StartLevel));
        moneyChar.gameObject.SetActive(true);
        Push(moneyChar);

        Taptic.Light();
    }

    protected override void OnBeforePointerDown()
    {
        SetTransform(MoneyChar == null ? null : MoneyChar.Core.parent);
        SetSnapPoint(GetSnapPoint());
    }

    protected override void OnPointerDownSequenceCreate(SequenceCreateEventArgs eventArgs)
    {
        Vector3 pos = MoneyChar.Core.localPosition;

        Tween localMoveTween = MoneyChar.Core.DOLocalMoveY(pos.y + 2f, .1f);
        eventArgs.Sequence.Join(localMoveTween);
    }

    protected override void OnSnapSequenceCreate(SequenceCreateEventArgs eventArgs)
    {
        if (MoneyChar)
        {
            Tween backToPositionTween = MoneyChar.Core.DOLocalMove(Vector3.zero, MainSnapTweenDuration);
            eventArgs.Sequence.Join(backToPositionTween);
        }
    }

    public Vector3 GetSnapPoint()
    {
        Vector3 snapPoint = transform.position;
        snapPoint.y += .35f;

        return snapPoint;
    }

    public void Push(ISnappable snappable)
    {
        MoneyCharController moneyChar = snappable as MoneyCharController;
        MoneyChar = moneyChar;
        moneyChar.CachedTransform.parent = transform;

        StartExternalSnap(moneyChar.CachedTransform, GetSnapPoint());
    }

    public MoneyCharController Pop()
    {
        MoneyCharController moneyChar = MoneyChar;
        MoneyChar.CachedTransform.parent = null;
        MoneyChar = null;

        return moneyChar;
    }

    public bool CanSnap(ISnappable snappable) => MoneyChar == null;

    protected override void OnPointerDown() => SlotManager.Instance.PointerActionEventChannel.RaisePointerDownEvent(this);
    protected override void OnPointerUp() => SlotManager.Instance.PointerActionEventChannel.RaisePointerUpEvent(this);
    protected override void OnBeginDrag() => SlotManager.Instance.PointerActionEventChannel.RaiseBeginDragEvent(this);
    protected override void OnDrag() => SlotManager.Instance.PointerActionEventChannel.RaiseDragEvent(this);
    protected override void OnEndDrag() => SlotManager.Instance.PointerActionEventChannel.RaiseEndDragEvent(this);

    private void OnMoneyUpdate(int updateAmount)
    {
        if (updateAmount > 0)
        {
            int currentMoney = GameManager.Instance.CurrentMoney;

            if (Data.IsUnlocked)
            {
                Debug.Log("ss");
                ChangeButtonState(currentMoney >= Data.UpgradePrice);
            }
            else
            {
                Debug.Log(currentMoney >= Data.UnlockPrice);
                ChangeButtonState(currentMoney >= Data.UnlockPrice);
            }
        }
    }

    private void UnlockButtonClick() => SlotManager.Instance.PointerActionEventChannel.RaiseUnlockButtonClick(this);
    private void UpgradeButtonClick() => SlotManager.Instance.PointerActionEventChannel.RaiseUpgradeButtonClick(this);

    public void Initialize(SlotData data)
    {
        Data.IsUnlocked = data.IsUnlocked;
        Data.Level = data.Level;
        Data.UnlockPrice = data.UnlockPrice;
        Data.UpgradePrice = data.UpgradePrice;

        LevelText.text = "Lv " + data.Level;
        PriceText.text = data.UpgradePrice.ToString();

        gameObject.SetActive(Data.IsUnlocked);
        UnlockCanvas.gameObject.SetActive(!Data.IsUnlocked);
        UnlockPriceText.text = data.UnlockPrice.ToString();


        if (data.IsUnlocked)
        {
            bool isActive = GameManager.Instance.CurrentMoney >= data.UpgradePrice;
            UpgradeButton.interactable = isActive;
            UpgradeButtonDeactiveImage.gameObject.SetActive(!isActive);
            UpgradeButton.onClick.AddListener(UpgradeButtonClick);
        }
        else
        {
            bool isActive = GameManager.Instance.CurrentMoney >= data.UnlockPrice;
            UnlockButton.interactable = isActive;
            UnlockButtonDeactiveImage.gameObject.SetActive(!isActive);
            UnlockButton.onClick.AddListener(UnlockButtonClick);
        }
    }

    public void Unlock()
    {
        Data.IsUnlocked = true;
        Data.Level = 1;

        SlotData slotData = JSONDataManager.Instance.data.SlotDatas.Find(slotData => slotData.Id == Data.Id);
        slotData.IsUnlocked = true;
        slotData.Level = 1;
        JSONDataManager.Instance.SaveData();

        LevelText.text = "Lv 1";

        UnlockCanvas.gameObject.SetActive(false);
        gameObject.SetActive(true);

        UnlockButton.onClick.RemoveListener(UnlockButtonClick);
        UpgradeButton.onClick.AddListener(UpgradeButtonClick);
    }

    public void Upgrade()
    {
        Data.Level++;
        Data.UpgradePrice *= 2;

        SlotData slotData = JSONDataManager.Instance.data.SlotDatas.Find(slotData => slotData.Id == Data.Id);
        slotData.Level = Data.Level;
        slotData.UpgradePrice = Data.UpgradePrice;
        JSONDataManager.Instance.SaveData();

        LevelText.text = "Lv " + Data.Level;
        PriceText.text = Data.UpgradePrice.ToString();
    }

    public void HandleButtonsWhenMoneyAboutToChange(int currentMoney, int change)
    {
        if (Data.IsUnlocked)
        {
            bool state = currentMoney - change >= Data.UpgradePrice;

            UpgradeButton.interactable = state;
            UpgradeButtonDeactiveImage.gameObject.SetActive(!state);
        }
        else
        {
            bool state = currentMoney - change >= Data.UnlockPrice;

            UnlockButton.interactable = state;
            UnlockButtonDeactiveImage.gameObject.SetActive(!state);
        }
    }

    public void ChangeButtonState(bool state)
    {
        if (Data.IsUnlocked)
        {
            UpgradeButton.interactable = state;
            UpgradeButtonDeactiveImage.gameObject.SetActive(!state);
        }
        else
        {
            UnlockButton.interactable = state;
            UnlockButtonDeactiveImage.gameObject.SetActive(!state);
        }
    }

    public void StartIndicate()
    {
        Transform slotIndicator = ObjectPooler.Instance.SlotIndicator;
        Vector3 indicatorPosition = GetSnapPoint();

        slotIndicator.position = indicatorPosition;
        slotIndicator.gameObject.SetActive(true);
    }

    public void StopIndicate()
    {
        Transform slotIndicator = ObjectPooler.Instance.SlotIndicator;
        slotIndicator.gameObject.SetActive(false);
    }
}

[System.Serializable]
public class SlotControllerData
{
    public int Id;
    public int Level;
    public bool IsUnlocked;
    public int UnlockPrice;
    public int UpgradePrice;
}
