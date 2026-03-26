using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;

public class MoneyCharController : MoneyCharAbstract, ISnappable, IPausable
{
    public static readonly string BULLET_POOL_TAG = "bullet";
    public static readonly string MONEYCHAR_POOL_TAG = "moneyChar";

    [SerializeField] private Collider m_Collider;

    [Space(5)]
    [Header("MoneyChar Settings")]
    [SerializeField] private Transform m_DollarSign;
    [SerializeField] private Transform m_ShootingRefPoint;
    [field: SerializeField] public Transform Core { get; private set; }
    [SerializeField] private RectTransform m_Canvas;
    [SerializeField] private Image m_CooldownFillerImage;

    private float m_ValueIncreaseElapsedTime;

    [Space(5)]
    [Header("Shooting Settings")]
    private float m_ShootElapsedTime;

    public bool Resting = true;

    private void Update()
    {
        if (Resting)
        {
            float growthSpeed = GameManager.Instance.GetIncrementalValueFloat(IncrementalType.GrowthSpeed);
            m_CooldownFillerImage.fillAmount = m_ValueIncreaseElapsedTime / growthSpeed;
            Utils.WithCooldown(growthSpeed, ref m_ValueIncreaseElapsedTime, PowerUp);
        }
        else
        {
            CachedTransform.position += 3f * Time.deltaTime * CachedTransform.forward;
            Utils.WithCooldown(GameManager.Instance.GetIncrementalValueFloat(IncrementalType.FireRate), ref m_ShootElapsedTime, FireBullet);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out EnemyMoneyCharController enemy))
        {
            int enemyValue = enemy.AbsoluteValue;
            int value = AbsoluteValue;
            float enemySign = Mathf.Sign(enemy.Value);

            if (enemySign == 1)
            {
                enemy.ReturnToPool();
                ChangeValue(enemyValue, ValueChangeType.Increase);
            }
            else
            {
                if (enemyValue > value)
                {
                    Clear();
                    ObjectPooler.Instance.PushToQueue(MONEYCHAR_POOL_TAG, gameObject);

                    enemy.ChangeValue(value, ValueChangeType.Increase);
                }
                else
                {
                    enemy.ReturnToPool();

                    ChangeValue(enemyValue, ValueChangeType.Decrease);
                }
            }
        }
    }

    public override void ReturnToPool()
    {
        Clear();
        ObjectPooler.Instance.PushToQueue(MONEYCHAR_POOL_TAG, gameObject);
    }

    public void Move()
    {
        m_Canvas.gameObject.SetActive(false);
        Resting = false;
    }

    public void ToggleCollider(bool enable)
    {
        m_Collider.enabled = enable;
    }

    protected override float ConfigureInitOffset(float offset)
    {
        Vector3 dollarSignLocalPosition = m_DollarSign.localPosition;
        dollarSignLocalPosition.x = offset;
        m_DollarSign.localPosition = dollarSignLocalPosition;

        return offset + SpaceBetweenDigits;
    }

    protected override void OnBeforeGenerateDigits() => m_DollarSign.gameObject.SetActive(false);
    protected override void OnAfterGenerateDigits()
    {
        m_DollarSign.gameObject.SetActive(true);
        m_CooldownFillerImage.fillAmount = 0f;
    }

    protected override int ConfigureInitCharOrder() => 1;

    private void FireBullet()
    {
        GameObject bulletGO = ObjectPooler.Instance.SpawnFromPool(BULLET_POOL_TAG, Vector3.zero, Quaternion.identity, false);
        Transform bulletTransform = bulletGO.transform;

        BulletController bullet = bulletGO.GetComponent<BulletController>();

        bulletTransform.position = m_ShootingRefPoint.position;

        Vector3 targetPosition = m_ShootingRefPoint.position;
        targetPosition.z += GameManager.Instance.GetIncrementalValueFloat(IncrementalType.FireRange);

        bulletGO.SetActive(true);

        Tween bulletTween = bulletTransform.DOMove(targetPosition, .5f)
            .SetEase(Ease.Linear)
            .OnKill(() => bullet.ReturnToPool());

        bullet.Initialize(this, GameManager.Instance.GetIncrementalValueInt(IncrementalType.Power));
    }

    private void PowerUp()
    {
        ChangeValue(1, ValueChangeType.Increase);

        Transform powerUpParticleTransform = ObjectPooler.Instance.SpawnFromPool("powerUpParticle", Vector3.zero, Quaternion.identity, false, true).transform;
        ParticleSystem powerUpParticle = powerUpParticleTransform.GetComponent<ParticleSystem>();

        powerUpParticleTransform.parent = Core;
        powerUpParticleTransform.localPosition = Vector3.zero;
        powerUpParticleTransform.gameObject.SetActive(true);
        powerUpParticle.Play();
    }
}
