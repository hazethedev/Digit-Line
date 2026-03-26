using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WallBehaviour : MonoBehaviour
{
    [field: SerializeField] public WallBuilder WallBuilder { get; private set; }
    [SerializeField] private WallType m_WallType;

    private Vector3 m_WallPositionConstant;

    private void Start()
    {
        m_WallPositionConstant = transform.position;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (m_WallType == WallType.Enemy)
        {
            if (other.TryGetComponent(out MoneyCharController moneyChar))
            {
                Vector3 hitPosition = moneyChar.CachedTransform.position;
                hitPosition.z = m_WallPositionConstant.z;
                GameManager.Instance.InGameEventChannel.RaiseWallHitEvent(new MoneyCharHitWallEventArgs { MoneyChar = moneyChar, WallType = m_WallType, HitPositionWorld = hitPosition, WallBuilder = WallBuilder });
            }
        }
        else
        {
            if (other.TryGetComponent(out EnemyMoneyCharController enemyMoneyChar))
            {
                Vector3 hitPosition = enemyMoneyChar.CachedTransform.position;
                hitPosition.z = m_WallPositionConstant.z;
                GameManager.Instance.InGameEventChannel.RaiseWallHitEvent(new MoneyCharHitWallEventArgs { MoneyChar = enemyMoneyChar, WallType = m_WallType, HitPositionWorld = hitPosition, WallBuilder = WallBuilder });
            }
        }
    }
}

public enum WallType
{
    Enemy,
    Self
}
