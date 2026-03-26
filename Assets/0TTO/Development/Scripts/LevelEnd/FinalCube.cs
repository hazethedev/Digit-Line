using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class FinalCube : MonoBehaviour
{
    public TextMeshProUGUI FinalAmountTMP;
    public int FinalAmount;
    void Start()
    {
        FinalAmountTMP.text = FinalAmount + "";
    }

}
