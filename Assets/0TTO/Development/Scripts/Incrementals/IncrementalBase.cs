using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

[CreateAssetMenu(menuName = "Incremental Settings")]
public class IncrementalBase : ScriptableObject
{
    public UnityAction<IncrementalUpgradeEventArgs> IncrementalUpgradeEvent;

    public int Level { get; set; } = 1;

    [field: SerializeField] public Sprite ActiveUISprite { get; private set; }
    [field: SerializeField] public Sprite DeactiveUISprite { get; private set; }
    [field: SerializeField] public string DisplayName { get; private set; }
    [field: SerializeField] public string Description { get; private set; }
    [field: SerializeField] public IncrementalType Type { get; private set; }
    [field: SerializeField] public int MaxLevel { get; private set; } = 10;
    [SerializeField] private int m_BaseUpgradePrice = 100;
    [SerializeField] private float m_BaseValue;
    [field: SerializeField] public IncrementalValueType ValueType { get; private set; }

    [SerializeField] private List<LevelUpgradePrice> m_LevelUpgradePriceList;
    public AnimationCurve Curve;

    public int CalculateUpgradePrice(int level)
    {
        LevelUpgradePrice levelUpgradePrice = m_LevelUpgradePriceList.Find(lvlUpgradePrice => lvlUpgradePrice.Level == level);

        if (levelUpgradePrice != null)
        {
            return levelUpgradePrice.UpgradePrice;
        }

        return CalculateDefaultUpgradePrice(level);
    }

    protected virtual int CalculateDefaultUpgradePrice(int level) => level > 1 ? m_BaseUpgradePrice * (level - 1) : 0;

    public float GetFloatValue(int level)
    {
        float value = Curve.Evaluate(level);
        return value;
    }

    public int GetIntValue(int level)
    {
        float evaluated = Curve.Evaluate(level);
        int value = (int)(evaluated + m_BaseValue);
        return value;
    }

    public void Initialize(int level) => Level = level;

    public void Upgrade()
    {
        Level++;
        AudioManager.Instance.Play(AudioClipType.ButtonClick);
        IncrementalUpgradeEvent?.Invoke(new IncrementalUpgradeEventArgs { Incremental = this });

        JSONDataManager.Instance.data.IncrementalLevels.Find(incData => incData.Type == Type).Level = Level;
        JSONDataManager.Instance.SaveData();
        GameManager.Instance.OnUpgradeIncremental(Type);
    }

    private void OnDisable() => Level = 1;
}

[System.Serializable]
public class LevelUpgradePrice
{
    public int Level;
    public int UpgradePrice;
}

public enum IncrementalValueType
{
    Int,
    Float,
}

public enum IncrementalType
{
    BaseMoney,
    FireRate,
    FireRange,
    GrowthSpeed,
    Power,
    StartLevel,
}

public struct IncrementalUpgradeEventArgs
{
    public IncrementalBase Incremental;
}
