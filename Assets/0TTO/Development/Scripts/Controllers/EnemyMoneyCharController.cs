using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class EnemyMoneyCharController : MoneyCharAbstract
{
    [Space(5)]
    [Header("MoneyChar")]
    [SerializeField] private Transform m_Sign;
    [SerializeField] private Transform m_SignMinus;
    [SerializeField] private Transform m_SignPlus;

    public EnemyMoneyCharState State { get; private set; } = EnemyMoneyCharState.MovingForward;

    private Sequence m_ThrowbackSequence;

    private void Update()
    {
        if (State == EnemyMoneyCharState.MovingForward)
        {
            CachedTransform.position += -1 * 3f * Time.deltaTime * CachedTransform.forward;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out BulletController _))
        {
            Throwback(1f);
        }
        else if (other.TryGetComponent(out EnemyMoneyCharController enemyChar) && enemyChar.State == EnemyMoneyCharState.Throwingback)
        {
            Throwback(.5f);
        }
    }

    private void Throwback(float throwbackRate)
    {
        State = EnemyMoneyCharState.Throwingback;

        Utils.KillTweenIfActive(ref m_ThrowbackSequence);

        Vector3 threwPos = CachedTransform.position;
        threwPos += CachedTransform.forward * throwbackRate;

        m_ThrowbackSequence = DOTween.Sequence();

        Tween jumpTween = CachedTransform.DOJump(threwPos, .5f, 1, .25f);
        m_ThrowbackSequence.Join(jumpTween)
            .OnComplete(() => State = EnemyMoneyCharState.MovingForward);
    }

    protected override Transform GetDigitTransform(int value)
    {
        return DigitModelManager.Instance.Get(value, useDefaultMat: false);
    }

    public override void ReturnToPool()
    {
        Clear();
        ObjectPooler.Instance.PushToQueue(EnemyCharSpawner.ENEMY_MONEY_CHAR_POOL_TAG, gameObject);
        State = EnemyMoneyCharState.Pooled;
    }

    protected override void OnBeforeGenerateDigits()
    {
        m_Sign.gameObject.SetActive(false);

        if (Value > -1)
        {
            m_SignMinus.gameObject.SetActive(false);
            m_SignPlus.gameObject.SetActive(true);
        }
        else
        {
            m_SignMinus.gameObject.SetActive(true);
            m_SignPlus.gameObject.SetActive(false);
        }
    }

    protected override void OnAfterGenerateDigits()
    {
        if (IsNegativeValue)
        {
            ForEach((t) => t.GetComponent<Renderer>().material = DigitModelManager.Instance.EnemyMaterial);
        }
        else
        {
            // MARKED
            // bura kaldýrýlacak! gereksiz iþlem. -1 'den 1 e geçerken renk deðiþmiyor diye eklendi.
            ForEach((t) => t.GetComponent<Renderer>().material = DigitModelManager.Instance.AllyMaterial);
        }

        m_Sign.gameObject.SetActive(true);
    }
    protected override int ConfigureInitCharOrder() => 1;
    protected override float ConfigureInitOffset(float offset)
    {
        Vector3 dollarSignLocalPosition = m_Sign.localPosition;
        dollarSignLocalPosition.x = offset;
        m_Sign.localPosition = dollarSignLocalPosition;

        return offset + DEFAULT_SPACE_BETWEEN_DIGITS;
    }
}

public enum EnemyMoneyCharState
{
    MovingForward,
    Throwingback,
    Pooled,
}
