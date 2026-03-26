using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SwerveBehaviour : MonoBehaviour
{
    
    public Transform PlayerTransform; // Path Follower'ýn ilk child objesi 
    
    public float SwerveFactor; // Hareket hýzý 
    public float SwerveRange; // Hareket sýnýrý

    public RectTransform rectZero; // Ýlk týklama konumunu tutan ui
    public RectTransform rectDynamic; // Deðiþen týklama konumunu tutan ui

    float startX; // Obje baþlangýç konumu
    float rangeX; // Deðiþen konum


    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            startX = PlayerTransform.localPosition.x;

            Vector3 tempPos = (Input.mousePosition);
            tempPos.y = 0;

            rectZero.position = tempPos;

        }

        else if (Input.GetMouseButton(0))
        {
            Vector3 tempPos = (Input.mousePosition);
            tempPos.y = 0;

            rectDynamic.position = tempPos;

            rangeX = ((rectDynamic.anchoredPosition.x - rectZero.anchoredPosition.x) / Screen.width) * SwerveFactor;

            float tempX = (startX + rangeX);

            tempX = Mathf.Clamp(tempX, -SwerveRange, SwerveRange);
            Vector3 localTempPos = new Vector3(tempX, 0, 0);


            PlayerTransform.localPosition = localTempPos;

        }
        else if (Input.GetMouseButtonUp(0))
        {
            rectZero.position = Vector3.zero;
            rectDynamic.position = Vector3.zero;
        }

    }
}
