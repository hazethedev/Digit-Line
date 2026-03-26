using UnityEngine;
using UnityEngine.Events;

[CreateAssetMenu(menuName = "Event Channels/Pointer Action Event Channel")]
public class PointerActionEventChannel : ScriptableObject
{
    public UnityAction<SlotController> PointerDownEvent;
    public UnityAction<SlotController> PointerUpEvent;
    public UnityAction<SlotController> BeginDragEvent;
    public UnityAction<SlotController> DragEvent;
    public UnityAction<SlotController> EndDragEvent;
    public UnityAction<NullTransfromActionEventArgs> NullTransformActionEvent;
    public UnityAction<SlotController> UnlockButtonClick;
    public UnityAction<SlotController> UpgradeButtonClick;

    public void RaisePointerDownEvent(SlotController slot) => PointerDownEvent?.Invoke(slot);
    public void RaisePointerUpEvent(SlotController slot) => PointerUpEvent?.Invoke(slot);
    public void RaiseBeginDragEvent(SlotController slot) => BeginDragEvent?.Invoke(slot);
    public void RaiseDragEvent(SlotController slot) => DragEvent?.Invoke(slot);
    public void RaiseEndDragEvent(SlotController slot) => EndDragEvent?.Invoke(slot);
    public void RaiseNullTransformActionEvent(NullTransfromActionEventArgs eventArgs) => NullTransformActionEvent?.Invoke(eventArgs);
    public void RaiseUnlockButtonClick(SlotController slot) => UnlockButtonClick?.Invoke(slot);
    public void RaiseUpgradeButtonClick(SlotController slot) => UpgradeButtonClick?.Invoke(slot);
}

public struct NullTransfromActionEventArgs
{
    public SlotController Slot;
    public PointerActionType ActionType;
}
