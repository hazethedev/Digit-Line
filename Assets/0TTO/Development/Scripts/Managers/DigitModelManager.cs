using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[DefaultExecutionOrder(-1)]
public class DigitModelManager : Singleton<DigitModelManager>
{
    public static readonly Vector3 SCALE_BIG = Vector3.one * 8f;
    public static readonly Vector3 SCALE_SMALL = Vector3.one * 5f;
    public static readonly Color COLOR_RED = new Color(0.7921569f, 0.06274508f, 0f, 1f);
    public static readonly Color COLOR_GREEN = new Color(0f, 0.7924528f, 0.03031243f, 1f);
    public static readonly string SHADER_COLOR_PROPERTY_NAME = "_AlbedoColor";

    [SerializeField] private int m_CountPerDigitModel;
    [SerializeField] private Material m_AllyMaterial;
    [SerializeField] private Material m_EnemyMaterial;
    [field: SerializeField] public List<DigitModel> DigitModels { get; private set; }

    private Dictionary<int, Queue<Transform>> m_DigitDictionary;

    public Material AllyMaterial => m_AllyMaterial;
    public Material EnemyMaterial => m_EnemyMaterial;

    private void Start()
    {
        m_DigitDictionary = new Dictionary<int, Queue<Transform>>();

        foreach (DigitModel digitModel in DigitModels)
        {
            Queue<Transform> poolQueue = new Queue<Transform>();

            for (int i = 0; i < m_CountPerDigitModel; i++)
            {
                Transform digitModelTransform = Instantiate(digitModel.DigitPrefab);

                digitModelTransform.gameObject.SetActive(false);
                poolQueue.Enqueue(digitModelTransform);
            }

            m_DigitDictionary.Add(digitModel.Value, poolQueue);
        }
    }

    public Transform Get(int value, DigitModelScaleType scaleType = DigitModelScaleType.Big, bool useDefaultMat = true)
    {
        Vector3 scale = scaleType switch
        {
            DigitModelScaleType.Small => SCALE_SMALL,
            _ => SCALE_BIG,
        };

        Transform digit = GetDigitTransform(value, scale, useDefaultMat);

        return digit;
    }

    public Transform Get(int value, Vector3 scale, bool useDefaultMat = true) => GetDigitTransform(value, scale, useDefaultMat);

    private Transform GetDigitTransform(int value, Vector3 scale, bool useDefaultMat = true)
    {
        Transform digit = m_DigitDictionary[value].Dequeue();

        digit.localScale = scale;
        if (!useDefaultMat) digit.GetComponent<Renderer>().material = m_EnemyMaterial;

        return digit;
    }

    public void Return(int value, Transform digitTransform, bool clearParent = true)
    {
        if (clearParent) digitTransform.SetParent(null, true);
        digitTransform.gameObject.SetActive(false);
        digitTransform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
        digitTransform.localScale = SCALE_BIG;
        Renderer renderer = digitTransform.GetComponent<Renderer>();
        renderer.material = m_AllyMaterial;
        renderer.material.SetColor(SHADER_COLOR_PROPERTY_NAME, COLOR_GREEN);
        m_DigitDictionary[value].Enqueue(digitTransform);
    }
}

[System.Serializable]
public struct DigitModel
{
    [Range(0, 9)] public int Value;
    public Transform DigitPrefab;
}

public enum DigitModelScaleType
{
    Big,
    Small
}

public enum DigitModelColorType
{
    Green,
    Red
}
