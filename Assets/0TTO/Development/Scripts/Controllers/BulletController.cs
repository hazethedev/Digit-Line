using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class BulletController : MoneyCharAbstract
{
    private static readonly float SPACE_BETWEEN_DIGITS = .75f;

    [SerializeField] private Transform m_Sign;
    private MoneyCharController m_FiredBy;

    public void Initialize(MoneyCharController firedBy, int value)
    {
        m_FiredBy = firedBy;
        ChangeValue(value);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out EnemyMoneyCharController enemyMoneyChar))
        {
            GameManager.Instance.InGameEventChannel.RaiseBulletHitEvent(new BulletHitEventArgs { Bulllet = this, FiredBy = m_FiredBy, Target = enemyMoneyChar });

            enemyMoneyChar.ChangeValue(Value, ValueChangeType.Increase);
            DOTween.Kill(transform);
        }
    }

    public override void ReturnToPool()
    {
        m_FiredBy = null;

        Clear();
        ObjectPooler.Instance.PushToQueue(MoneyCharController.BULLET_POOL_TAG, gameObject);
    }

    public override float SpaceBetweenDigits { get => SPACE_BETWEEN_DIGITS; protected set => base.SpaceBetweenDigits = value; }
    protected override int ConfigureInitCharOrder() => 1;
    protected override Transform GetDigitTransform(int value) => DigitModelManager.Instance.Get(value, DigitModelScaleType.Small);
    protected override float ConfigureInitOffset(float offset)
    {
        Vector3 signLocalPosition = m_Sign.localPosition;
        signLocalPosition.x = offset;
        m_Sign.localPosition = signLocalPosition;

        return offset + SpaceBetweenDigits;
    }

    public override void Pause()
    {
        base.Pause();
        DOTween.Pause(transform);
    }

    public override void Resume()
    {
        DOTween.Play(transform);
        base.Resume();
    }
}
