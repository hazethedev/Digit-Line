using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyWallBuilder : WallBuilder
{
    [SerializeField] private Transform m_CaseTransform;
    [SerializeField] private Transform m_CaseDoor;

    protected override void HandleBrickInitOffset(Transform brick, Vector3 initPosition)
    {
        brick.position = m_CaseTransform.position;
    }

    protected override void OnCreateBuildSequence(Sequence sequence, ref float timePosition, ref float duration)
    {
        Vector3 rot = new Vector3(0f, -120f, 0f);
        Tween doorRotationTween = m_CaseDoor.DOLocalRotate(rot, .2f);

        sequence.Insert(0f, doorRotationTween);
        timePosition += .2f;

        sequence
            .OnStart(() => GameManager.Instance.InGameEventChannel.RaiseWallHealthChangedEvent(new WallHealthChangedEventArgs { Progress = 1.0f, WallType = WallType.Enemy, IsManual = true }))
            .OnComplete(() => m_CaseDoor.DOLocalRotate(Vector3.zero, .2f));
    }
}