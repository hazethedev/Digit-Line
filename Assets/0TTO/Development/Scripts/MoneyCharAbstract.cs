using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class MoneyCharAbstract : MonoBehaviour, IPausable
{
    public static readonly float DEFAULT_SPACE_BETWEEN_DIGITS = 1.25f;

    [Header("Initialization")]
    [SerializeField] private Transform m_DigitsParent;
    [field: SerializeField] public Transform CachedTransform { get; private set; }
    [field: SerializeField] public int Value { get; private set; }
    public int AbsoluteValue => Mathf.Abs(Value);
    public bool IsNegativeValue => Value < 0;

    private int m_DigitCount;
    // digit datas kept with same index values.
    private Transform[] m_DigitTransformArray;
    private int[] m_DigitArray;

    public abstract void ReturnToPool();
    public virtual float SpaceBetweenDigits { get; protected set; } = DEFAULT_SPACE_BETWEEN_DIGITS;
    protected virtual void OnBeforeGenerateDigits() { }
    protected virtual void OnAfterGenerateDigits() { }
    protected virtual float ConfigureInitOffset(float offset) => offset;
    protected virtual int ConfigureInitCharOrder() => 0;
    protected virtual Transform GetDigitTransform(int value) => DigitModelManager.Instance.Get(value);

    protected void Clear()
    {
        for (int i = 0; i < m_DigitCount; i++)
        {
            int digit = m_DigitArray[i];
            Transform digitTransform = m_DigitTransformArray[i];

            DigitModelManager.Instance.Return(digit, digitTransform);
        }

        Value = 0;
        m_DigitArray = null;
        m_DigitTransformArray = null;
        m_DigitCount = 0;
    }

    protected void ForEach(System.Action<Transform> action)
    {
        if (m_DigitTransformArray != null)
        {
            foreach (Transform t in m_DigitTransformArray)
            {
                action.Invoke(t);
            }
        }
    }

    public void ChangeValue(int value, ValueChangeType changeType = ValueChangeType.Assign)
    {
        Value = changeType switch
        {
            ValueChangeType.Increase => Value + value,
            ValueChangeType.Decrease => Value - value,
            _ => value,
        };

        Value = Value == 0 ? 1 : Value;

        OnBeforeGenerateDigits();

        string valueAsString = Mathf.Abs(Value).ToString();
        int digitCount = valueAsString.Length;

        if (digitCount == m_DigitCount)
        {
            for (int i = 0; i < m_DigitCount; i++)
            {
                int digit = m_DigitArray[i];
                int newDigit = (int)char.GetNumericValue(valueAsString[i]);

                if (digit != newDigit)
                {
                    Vector3 digitLocalPosition = m_DigitTransformArray[i].localPosition;
                    DigitModelManager.Instance.Return(digit, m_DigitTransformArray[i]);

                    m_DigitArray[i] = newDigit;

                    Transform newDigitTransform = GetDigitTransform(newDigit);
                    m_DigitTransformArray[i] = newDigitTransform;

                    newDigitTransform.SetParent(m_DigitsParent, false);
                    newDigitTransform.localPosition = digitLocalPosition;
                    newDigitTransform.gameObject.SetActive(true);
                }
            }
        }
        else
        {
            if (m_DigitTransformArray != null && m_DigitArray != null)
            {
                for (int i = 0; i < m_DigitArray.Length; i++)
                {
                    int digit = m_DigitArray[i];
                    Transform digitTransform = m_DigitTransformArray[i];
                    DigitModelManager.Instance.Return(digit, digitTransform);
                }
            }

            int configured = ConfigureInitCharOrder();
            digitCount += configured;

            float spaceBetweenDigits = SpaceBetweenDigits;

            bool isDigitCountEven = digitCount % 2 == 0;
            float positionX = isDigitCountEven ? spaceBetweenDigits * .5f : 0f;
            positionX -= Mathf.FloorToInt(digitCount * .5f) * spaceBetweenDigits;
            positionX = ConfigureInitOffset(positionX);

            digitCount -= configured;

            m_DigitArray = new int[digitCount];
            m_DigitTransformArray = new Transform[digitCount];
            m_DigitCount = digitCount;

            for (int i = 0; i < digitCount; i++)
            {
                int newDigit = (int)char.GetNumericValue(valueAsString[i]);
                Transform newDigitTransform = GetDigitTransform(newDigit);
                m_DigitArray[i] = newDigit;
                m_DigitTransformArray[i] = newDigitTransform;

                newDigitTransform.SetParent(m_DigitsParent, false);
                Vector3 localPosition = Vector3.zero;
                localPosition.x = positionX;
                newDigitTransform.localPosition = localPosition;

                newDigitTransform.gameObject.SetActive(true);

                positionX += spaceBetweenDigits;
            }
        }

        OnAfterGenerateDigits();
    }

    public virtual void Pause()
    {
        enabled = false;
    }

    public virtual void Resume()
    {
        enabled = true;
    }
}

public enum ValueChangeType
{
    Assign,
    Increase,
    Decrease,
}
