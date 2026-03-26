using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SettingUIScript : MonoBehaviour
{
    public bool settingsOnOff;
    //public AudioSource[] audioSource;
    public Image gearImage;
    public Image audioImage;
    public Image vibrationImage;
    //bool audioOnOff;
    bool vibrationOnOff;
    private void Awake()
    {
        //if (!PlayerPrefs.HasKey("Audio"))
        //{
        //    PlayerPrefs.SetInt("Audio", 1);
        //}
        if (!PlayerPrefs.HasKey("Vibration"))
        {
            PlayerPrefs.SetInt("Vibration", 1);
        }
        //audioOnOff = PlayerPrefs.GetInt("Audio") == 1 ? true : false;
        vibrationOnOff = PlayerPrefs.GetInt("Vibration") == 1 ? true : false;
    }
    void Start()
    {
        if (GameObject.FindObjectOfType<AudioSource>() != null)
        {
            //audioSource = GameObject.FindObjectsOfType<AudioSource>();
        }
        else
        {
            audioImage.color = new Color(0.5f, 0.5f, 0.5f, 1);
            audioImage.GetComponent<Button>().interactable = false;
        }
        audioVibrationStartState();
    }

    public void audioVibrationStartState()
    {
        if (JSONDataManager.Instance.data.Sound)
        {
            audioImage.color = new Color(1, 1, 1, 1);
            //for (int i = 0; i < audioSource.Length; i++)
            //{
            //    audioSource[i].mute = false;
            //}
        }
        else
        {
            audioImage.color = new Color(0.5f, 0.5f, 0.5f, 1);
            //for (int i = 0; i < audioSource.Length; i++)
            //{
            //    audioSource[i].mute = true;
            //}
        }
        if (vibrationOnOff)
        {
            vibrationImage.color = new Color(1, 1, 1, 1);
            Taptic.tapticOn = true;
        }
        else
        {
            vibrationImage.color = new Color(0.5f, 0.5f, 0.5f, 1);
            Taptic.tapticOn = false;
        }
    }

    public void OpenSettingToogle(Image image)
    {
        settingsOnOff = !settingsOnOff;

        if (settingsOnOff)
        {
            image.rectTransform.DOAnchorPos(new Vector2(0, 424), 0.4f).SetEase(Ease.OutBounce);
            gearImage.rectTransform.DORotateQuaternion(Quaternion.Euler(0, 0, 180), 0.4f).SetEase(Ease.Linear);

        }
        else
        {
            image.rectTransform.DOAnchorPos(new Vector2(0, 1050), 0.4f).SetEase(Ease.Linear);
            gearImage.rectTransform.DORotateQuaternion(Quaternion.Euler(0, 0, 0), 0.4f).SetEase(Ease.Linear);

        }
        Taptic.Selection();

    }

    public void audioToogle(Image image)
    {
        if (!JSONDataManager.Instance.data.Sound)
        {
            image.color = new Color(0.5f, 0.5f, 0.5f, 1);
        }
        else
        {
            image.color = new Color(1, 1, 1, 1);
        }
        //for (int i = 0; i < audioSource.Length; i++)
        //{
        //    if (audioSource[i].mute)
        //    {
        //        audioSource[i].mute = false;
        //        PlayerPrefs.SetInt("Audio", 1);


        //    }
        //    else
        //    {
        //        audioSource[i].mute = true;
        //        PlayerPrefs.SetInt("Audio", 0);

        //    }
        //}

        JSONDataManager.Instance.data.Sound = !JSONDataManager.Instance.data.Sound;
        JSONDataManager.Instance.SaveData();

        Taptic.Selection();

    }
    public void vibrationToogle(Image image)
    {
        Taptic.tapticOn = !Taptic.tapticOn;

        if (!Taptic.tapticOn)
        {
            image.color = new Color(0.5f, 0.5f, 0.5f, 1);
            PlayerPrefs.SetInt("Vibration", 0);

        }
        else
        {
            image.color = new Color(1, 1, 1, 1);
            PlayerPrefs.SetInt("Vibration", 1);

        }
        Taptic.Selection();
    }
    public void privacyPanel()
    {
        //Elephant.ShowSettingsView();
    }

}
