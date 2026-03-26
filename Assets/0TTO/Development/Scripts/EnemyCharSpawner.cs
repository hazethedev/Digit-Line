using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyCharSpawner : Singleton<EnemyCharSpawner>, IPausable
{
    public static readonly string ENEMY_MONEY_CHAR_POOL_TAG = "enemyMoneyChar";
    [field: SerializeField] public bool IsActive { get; set; } = true;
    [SerializeField] private InGameEventChannel m_InGameEventChannel;

    [SerializeField] private float m_SpawnRate;
    private float m_SpawnElapsedTime;

    public int MinLevel = 1;
    public int MaxLevel = 15;

    private void Update()
    {
        if (IsActive)
        {
            Utils.WithCooldownPassOneParam(m_SpawnRate, ref m_SpawnElapsedTime, GenerateCharLevel(), SpawnEnemyChar);
        }
    }

    public void SpawnEnemyChar(int value)
    {
        GameObject enemyMoneyCharGO = ObjectPooler.Instance.SpawnFromPool(ENEMY_MONEY_CHAR_POOL_TAG, Vector3.zero, Quaternion.identity, false);
        EnemyMoneyCharController enemyMoneyChar = enemyMoneyCharGO.GetComponent<EnemyMoneyCharController>();

        enemyMoneyChar.ChangeValue(value);
        Vector3 pos = GetSpawnPosition();
        enemyMoneyChar.CachedTransform.position = pos;
        enemyMoneyChar.gameObject.SetActive(true);
    }

    private Vector3 GetSpawnPosition()
    {
        return LaneManager.Instance.GetRandomLane().EndPosition;
    }

    private int GenerateCharLevel()
    {
        int level = Random.Range(MinLevel, MaxLevel);
        return level * -1;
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
