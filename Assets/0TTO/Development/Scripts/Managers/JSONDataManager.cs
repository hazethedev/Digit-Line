using System.IO;
using System.Collections.Generic;
using UnityEngine;

[DefaultExecutionOrder(-9)]
public class JSONDataManager : Singleton<JSONDataManager>
{
    public string DataFilePath;
    public bool Refresh = false;
    private string m_Path;
    private DataModel m_Data;

    public DataModel data => m_Data;

    protected override void Awake()
    {
        base.Awake();

        PlayerPrefs.SetInt("EntryAnimDontPlay", 0);

        m_Path = Path.Combine(Application.persistentDataPath, DataFilePath + ".json");
        m_Data = new DataModel();

        if (Refresh)
        {
            DeleteFile();
        }

        if (GetData() == null)
        {
            m_Data.RealLevel = 1;
            m_Data.InGameLevel = 1;
            m_Data.TotalMoney = 300;
            m_Data.TotalGem = 0;
            m_Data.OnboardingDone = false;
            m_Data.Sound = false;

            List<IncrementalData> incrementals = new List<IncrementalData>();

            incrementals.Add(new IncrementalData(IncrementalType.BaseMoney));
            incrementals.Add(new IncrementalData(IncrementalType.FireRate));
            incrementals.Add(new IncrementalData(IncrementalType.FireRange));
            incrementals.Add(new IncrementalData(IncrementalType.GrowthSpeed));
            incrementals.Add(new IncrementalData(IncrementalType.StartLevel));
            incrementals.Add(new IncrementalData(IncrementalType.Power));

            m_Data.IncrementalLevels = incrementals;

            List<SlotData> slotDatas = new List<SlotData>();

            slotDatas.Add(new SlotData(0, 0, 500, 500));
            slotDatas.Add(new SlotData(1, 1, 0, 100));
            slotDatas.Add(new SlotData(2, 0, 100, 100));
            slotDatas.Add(new SlotData(3, 0, 200, 200));
            slotDatas.Add(new SlotData(4, 0, 400, 400));
            slotDatas.Add(new SlotData(5, 0, 300, 300));

            m_Data.SlotDatas = slotDatas;
        }

        SaveData();
    }

    public DataModel GetData()
    {
        if (!File.Exists(m_Path))
            return null;

        string json = File.ReadAllText(m_Path);
        m_Data = JsonUtility.FromJson<DataModel>(json);

        return m_Data;
    }

    public void SaveData()
    {
        string json = JsonUtility.ToJson(m_Data, true);
        File.WriteAllText(m_Path, json);
    }

    public void DeleteFile()
    {
        if (File.Exists(m_Path))
        {
            File.Delete(m_Path);
        }
    }
}

[System.Serializable]
public class DataModel
{
    public int RealLevel;
    public int InGameLevel;
    public int TotalMoney;
    public int TotalGem;
    public bool OnboardingDone;
    public bool Sound;
    public List<IncrementalData> IncrementalLevels;
    public List<SlotData> SlotDatas;
}

[System.Serializable]
public class IncrementalData
{
    public IncrementalType Type;
    public int Level;

    public IncrementalData(IncrementalType type, int level = 1)
    {
        Type = type;
        Level = level;
    }
}

[System.Serializable]
public class SlotData
{
    public int Id;
    public bool IsUnlocked;
    public int Level;
    public int UnlockPrice;
    public int UpgradePrice;

    public SlotData(int id, int level = 0, int unlockPrice = 100, int upgradePrice = 100)
    {
        Id = id;
        IsUnlocked = level > 0;
        Level = level;
        UnlockPrice = unlockPrice;
        UpgradePrice = upgradePrice;
    }
}
