using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class IncrementalController : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI m_DisplayName;
    [SerializeField] private TextMeshProUGUI m_Description;
    //[SerializeField] private TextMeshProUGUI m_Level;
    //[SerializeField] private TextMeshProUGUI m_Price;

    [SerializeField] private Button m_Button;
    [SerializeField] private Image m_Active;

    [SerializeField] private Image m_Deactive;

    [field: SerializeField] public IncrementalBase Data { get; private set; }

    public void AddListener(UnityEngine.Events.UnityAction action) => m_Button.onClick.AddListener(action);
    public void RemoveListener(UnityEngine.Events.UnityAction action) => m_Button.onClick.RemoveListener(action);

    private void Start()
    {
        Initialize(Data);
    }

    public void Initialize(IncrementalBase data)
    {
        if (data)
        {
            Data = data;
        }

        m_Active.sprite = Data.ActiveUISprite;
        m_Deactive.sprite = Data.ActiveUISprite;
        m_DisplayName.text = Data.DisplayName;
        m_Description.text = Data.Description;
        //m_Level.text = "Level " + Data.Level;
    }

    public void ChangeState(bool state)
    {
        m_Button.interactable = state;
        m_Deactive.gameObject.SetActive(!state);
    }

    public void Upgrade()
    {
        Data.Upgrade();

        //m_Level.text = "Level " + Data.Level;
        //m_Price.text = Data.CalculateUpgradePrice(Data.Level + 1).ToString();
    }
}
