using UnityEngine;

public interface ISnapper
{
    public Vector3 GetSnapPoint();
    public bool CanSnap(ISnappable snappable);
    public void Push(ISnappable snappable);

    public void StartIndicate();
    public void StopIndicate();
}
