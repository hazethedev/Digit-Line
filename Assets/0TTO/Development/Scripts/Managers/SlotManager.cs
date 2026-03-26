using System.Collections.Generic;
using UnityEngine;

public class SlotManager : Singleton<SlotManager>, IPausable
{
    [SerializeField] private List<SlotController> m_Slots;
    [SerializeField] private float m_RaycastMaxDistance = 10f;
    [field: SerializeField] public PointerActionEventChannel PointerActionEventChannel { get; private set; }

    private ISnapper m_CurrentSnapper;

    protected override void Awake()
    {
        base.Awake();

        PointerActionEventChannel.PointerDownEvent += OnPointerDown;
        PointerActionEventChannel.PointerUpEvent += OnPointerUp;
        PointerActionEventChannel.BeginDragEvent += OnSlotBeginDrag;
        PointerActionEventChannel.DragEvent += OnSlotDrag;
        PointerActionEventChannel.EndDragEvent += OnSlotEndDrag;
        PointerActionEventChannel.UnlockButtonClick += OnSlotUnlockButtonClick;
        PointerActionEventChannel.UpgradeButtonClick += OnSlotUpgradeButtonClick;
    }

    private void Start()
    {
        int id = 0;
        m_Slots.ForEach(slot => slot.Data.Id = id++);

        JSONDataManager.Instance.data.SlotDatas.ForEach(slotData => m_Slots.Find(slot => slot.Data.Id == slotData.Id).Initialize(slotData));
    }

    private void OnDestroy()
    {
        PointerActionEventChannel.PointerDownEvent -= OnPointerDown;
        PointerActionEventChannel.PointerUpEvent -= OnPointerUp;
        PointerActionEventChannel.BeginDragEvent -= OnSlotBeginDrag;
        PointerActionEventChannel.DragEvent -= OnSlotDrag;
        PointerActionEventChannel.EndDragEvent -= OnSlotEndDrag;
        PointerActionEventChannel.UnlockButtonClick -= OnSlotUnlockButtonClick;
        PointerActionEventChannel.UpgradeButtonClick -= OnSlotUpgradeButtonClick;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            GameManager.Instance.UpdateMoney(100);
        }
    }

    private void OnPointerDown(SlotController selectedSlot)
    {
        LaneManager.Instance.ToggleDroppables();
    }

    private void OnPointerUp(SlotController selectedSlot)
    {
        LaneManager.Instance.ToggleDroppables();
    }

    private void OnSlotBeginDrag(SlotController selectedSlot)
    {
        selectedSlot.MoneyChar.ToggleCollider(false);
        m_Slots.FindAll(slot => !slot.Equals(selectedSlot)).ForEach(slot => slot.Constraints = DragHandlerConstraints.All);
    }

    private void OnSlotDrag(SlotController slot)
    {
        if (Physics.Raycast(slot.MoneyChar.CachedTransform.position, Vector3.down, out RaycastHit hit, m_RaycastMaxDistance))
        {
            if (hit.collider.TryGetComponent(out ISnapper snapper))
            {
                if (m_CurrentSnapper != null)
                {
                    if (m_CurrentSnapper != snapper)
                    {
                        m_CurrentSnapper.StopIndicate();
                        m_CurrentSnapper = snapper;
                        if (snapper.CanSnap(slot.MoneyChar)) m_CurrentSnapper.StartIndicate();
                    }
                }
                else
                {
                    m_CurrentSnapper = snapper;
                    if (snapper.CanSnap(slot.MoneyChar)) m_CurrentSnapper.StartIndicate();
                }
            }
            else StopIndicate();
        }
        else StopIndicate();
    }

    private void OnSlotEndDrag(SlotController selectedSlot)
    {
        if (Physics.Raycast(selectedSlot.MoneyChar.CachedTransform.position, Vector3.down, out RaycastHit hit, m_RaycastMaxDistance))
        {
            if (hit.collider.TryGetComponent(out ISnapper snapper) && snapper.CanSnap(selectedSlot.MoneyChar))
            {
                selectedSlot.ForceCancelSnap();
                MoneyCharController moneyChar = selectedSlot.Pop();
                snapper.Push(moneyChar);

                //if (m_AllowToSpawn) selectedSlot.ButtonUp();

                Taptic.Light();

            }
        }

        m_Slots.ForEach(slot => slot.Constraints = DragHandlerConstraints.None);
        StopIndicate();
    }

    private void OnSlotUnlockButtonClick(SlotController slot)
    {
        slot.ChangeButtonState(false);

        int currentMoney = GameManager.Instance.CurrentMoney;
        int unlockPrice = slot.Data.UnlockPrice;

        m_Slots.ForEach(slot => slot.HandleButtonsWhenMoneyAboutToChange(currentMoney, unlockPrice));

        slot.Unlock();
        slot.HandleButtonsWhenMoneyAboutToChange(currentMoney, unlockPrice);
        GameManager.Instance.UpdateMoney(-unlockPrice);

        Taptic.Light();
    }

    private void OnSlotUpgradeButtonClick(SlotController slot)
    {
        slot.ChangeButtonState(false);

        int currentMoney = GameManager.Instance.CurrentMoney;
        int upgradePrice = slot.Data.UpgradePrice;

        m_Slots.ForEach(slot => slot.HandleButtonsWhenMoneyAboutToChange(currentMoney, upgradePrice));

        slot.Upgrade();
        slot.HandleButtonsWhenMoneyAboutToChange(currentMoney, upgradePrice);
        GameManager.Instance.UpdateMoney(-upgradePrice);

        Taptic.Light();
    }

    private void StopIndicate()
    {
        if (m_CurrentSnapper != null)
        {
            m_CurrentSnapper.StopIndicate();
            m_CurrentSnapper = null;
        }
    }

    public void Pause()
    {
        enabled = false;
    }

    public void Resume()
    {
        enabled = true;
    }
}
