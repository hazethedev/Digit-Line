using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LaneController : MonoBehaviour, ISnapper
{
    [SerializeField] private SpriteRenderer m_DropSprite;

    public Vector3 StartPosition => transform.GetChild(0).position;
    public Vector3 EndPosition => transform.GetChild(1).position;

    private Coroutine m_ParticleSpeedRoutine;

    public bool CanSnap(ISnappable snappable) => true;

    public Vector3 GetSnapPoint()
    {
        Vector3 pos = transform.position;
        pos.z += 5f;
        return pos;
    }

    public void ToggleDroppable() => m_DropSprite.gameObject.SetActive(!m_DropSprite.gameObject.activeSelf);

    public void Push(ISnappable snappable)
    {
        MoneyCharController moneyChar = snappable as MoneyCharController;
        moneyChar.CachedTransform.parent = transform;

        Sequence sequence = DOTween.Sequence();

        Tween moveTween = moneyChar.CachedTransform.DOJump(GetSnapPoint(), 3f, 1, .5f);
        Tween localMoveTween = moneyChar.Core.DOLocalMove(Vector3.zero, .5f);

        sequence.Join(moveTween).Join(localMoveTween)
            .OnComplete(() => 
            {
                moneyChar.Move();
                moneyChar.ToggleCollider(true);
            });
    }

    public void StartIndicate()
    {
        ParticleSystem laneParticle = ObjectPooler.Instance.LaneIndicatorParticle;
        laneParticle.transform.position = GetSnapPoint();

        ParticleSystem.MainModule main = laneParticle.main;
        main.simulationSpeed = 2f;
        this.StopCoroutineIfActive(ref m_ParticleSpeedRoutine);
        m_ParticleSpeedRoutine = StartCoroutine(ChangeParticleSpeed(laneParticle, 1f));

        laneParticle.gameObject.SetActive(true);
    }

    public void StopIndicate()
    {
        ParticleSystem laneParticle = ObjectPooler.Instance.LaneIndicatorParticle;
        ParticleSystem.MainModule main = laneParticle.main;
        main.simulationSpeed = 1f;
        this.StopCoroutineIfActive(ref m_ParticleSpeedRoutine);
        laneParticle.gameObject.SetActive(false);
    }

    private IEnumerator ChangeParticleSpeed(ParticleSystem particle, float speed)
    {
        yield return Utils.GetWaitForSeconds(.5f);
        ParticleSystem.MainModule main = particle.main;
        main.simulationSpeed = speed;
    }
}
