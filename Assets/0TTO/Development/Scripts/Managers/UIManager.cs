using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System;

[DefaultExecutionOrder(-1)]
public class UIManager : Singleton<UIManager>
{
    [SerializeField] private Canvas m_Canvas;

    [Space(5)]
    [Header("Start Screen")]
    [SerializeField] private RectTransform m_StartScreen;

    [Space(5)]
    [Header("In-Game Screen")]
    [SerializeField] private RectTransform m_InGameScreen;
    [SerializeField] private RectTransform m_InGameScreen_MoneyBG;
    [SerializeField] private TextMeshProUGUI m_InGameScreen_MoneyText;
    [SerializeField] private TextMeshProUGUI m_InGameScreen_LevelText;
    [SerializeField] private RectTransform m_InGameScreen_moneyImageRef;

    [Space(5)]
    [Header("PauseScreen")]
    [SerializeField] private RectTransform m_PauseScreen;
    [SerializeField] private RectTransform m_IncrementalParent;

    [Space(5)]
    [Header("Progress Bar Initialization")]
    [SerializeField] private RectTransform m_StageProgressBarParent;
    [SerializeField] private Image m_StageProgressBarFillerImage;
    [SerializeField] private RectTransform m_LevelProgressBarParent;
    [SerializeField] private Image m_LevelProgressBarFillerImage;

    [Space(5)]
    [Header("Spawn Button")]

    [Space(5)]
    [Header("Incrementals")]
    [SerializeField] private List<IncrementalController> m_Incrementals;

    [Header("Event Channels")]
    [SerializeField] private InGameEventChannel m_InGameEventChannel;

    private Tween m_MoneyNumaretorTween;

    protected override void Awake()
    {
        base.Awake();

        m_InGameEventChannel.GameStartedEvent += OnGameStarted;
        m_InGameEventChannel.LevelStartedEvent += OnLevelStarted;
        m_InGameEventChannel.LevelAccomplishedEvent += OnLevelAccomplished;
        m_InGameEventChannel.LevelFailedEvent += OnLevelFailed;
        m_InGameEventChannel.MoneyUpdatedEvent += OnMoneyUpdated;

        m_InGameEventChannel.GamePausedForSelectionEvent += OnSelectionPause;
        m_InGameEventChannel.GameResumedForSelectionEvent += OnSelectionResume;

        m_InGameEventChannel.WallHealthChangedEvent += OnWallHealthChanged;
        m_InGameEventChannel.LevelProgressEvent += OnLevelProgress;
    }

    private void OnDestroy()
    {
        m_InGameEventChannel.GameStartedEvent -= OnGameStarted;
        m_InGameEventChannel.LevelStartedEvent -= OnLevelStarted;
        m_InGameEventChannel.LevelAccomplishedEvent -= OnLevelAccomplished;
        m_InGameEventChannel.LevelFailedEvent -= OnLevelFailed;
        m_InGameEventChannel.MoneyUpdatedEvent -= OnMoneyUpdated;

        m_InGameEventChannel.GamePausedForSelectionEvent -= OnSelectionPause;
        m_InGameEventChannel.GameResumedForSelectionEvent -= OnSelectionResume;

        m_InGameEventChannel.WallHealthChangedEvent -= OnWallHealthChanged;
        m_InGameEventChannel.LevelProgressEvent -= OnLevelProgress;
    }

    private void Start()
    {
        m_InGameScreen_LevelText.text = "Level " + GameManager.Instance.Level.ToString();

        //m_StageProgressBarFillerImage.fillAmount = 1f;
        m_LevelProgressBarFillerImage.fillAmount = 0f;

        m_Incrementals.ForEach(incrementalController => incrementalController.AddListener(() => OnIncrementalClick(incrementalController)));
    }

    private void OnIncrementalClick(IncrementalController clicked)
    {
        //int currentMoney = GameManager.Instance.CurrentMoney;
        //int upgradePrice = clicked.Data.CalculateUpgradePrice(clicked.Data.Level + 1);
        //int nextUpgradePrice = clicked.Data.CalculateUpgradePrice(clicked.Data.Level + 2);

        //bool selfState = currentMoney - upgradePrice >= nextUpgradePrice;
        //clicked.ChangeState(selfState);

        m_Incrementals
            //.FindAll(incremental => !incremental.Equals(clicked))
            .ForEach(other =>
            {
                //bool state = currentMoney - upgradePrice >= other.Data.CalculateUpgradePrice(other.Data.Level + 1);
                other.ChangeState(false);
            });

        //GameManager.Instance.UpdateMoney(-upgradePrice);
        clicked.Upgrade();

        GameManager.Instance.Incrementals.ForEach(incremental =>
        {
            float value = incremental.GetFloatValue(incremental.Level);
        });

        GameManager.Instance.PauseGame(true);
    }

    private void Update()
    {
        //UpdateTargetIndicators();
    }

    private void OnGameStarted()
    {
        m_InGameScreen_MoneyText.text = GameManager.Instance.CurrentMoney.ToString();
        m_InGameScreen_LevelText.text = "Level " + GameManager.Instance.Level.ToString();

        m_IncrementalParent.localScale = Vector3.zero;
    }

    private void OnLevelStarted()
    {
        m_InGameScreen_LevelText.text = "Level " + GameManager.Instance.Level.ToString();
    }

    private void OnLevelAccomplished()
    {
        //winScreen_MoneyText.text = GameManager.Instance.currentMoney.ToString();
        //winScreen_LevelEndMoneyText.text = Mathf.RoundToInt(GameManager.Instance.moneyEarnedInLevel * .5f) + " x " + GameManager.Instance.multiplier;
        //winScreen_LightImage.DORotate(new Vector3(0, 0, 360), 10f, RotateMode.FastBeyond360)
        //    .SetLoops(-1)
        //    .SetEase(Ease.Linear);

        //inGameScreen.gameObject.SetActive(false);
        //winScreen.gameObject.SetActive(true);

        //float firstPartDuration = .5f;
        //float secondPartDuration = .75f;
        //int index = 0;
        //float timePosition = 0f;
        //Sequence sequence = DOTween.Sequence();

        //foreach (RectTransform moneyRefPoint in winScreen_moneyAnimImageRefPoints)
        //{
        //    GameObject moneyImageGO = ObjectPooler.Instance.SpawnFromPool("moneyUI", winScreen_LevelEndMoneyImage.rectTransform.position, Quaternion.identity, false);
        //    RectTransform moneyImageTransform = moneyImageGO.GetComponent<RectTransform>();

        //    moneyImageTransform.localScale = Vector3.one * .512f;

        //    Tween moneyFirstMoveTween = moneyImageTransform.DOMove(moneyRefPoint.position, firstPartDuration);
        //    Tween moneyFirstScaleTween = moneyImageTransform.DOScale(Vector3.one, firstPartDuration).OnStart(() => moneyImageGO.SetActive(true));
        //    Tween moneySecondMoveTween = moneyImageTransform.DOMove(moneyAnimDestinationRefPoint.position, secondPartDuration).SetEase(Ease.InExpo);
        //    Tween moneySecondScaleTween = moneyImageTransform.DOScale(Vector3.one * .9f, secondPartDuration)
        //        .OnComplete(() =>
        //        {
        //            // Taptic.Light();
        //            ObjectPooler.Instance.PushToQueue("moneyUI", moneyImageGO);
        //            winScreen_MoneyBG.DORewind();
        //            winScreen_MoneyBG.DOPunchScale(Vector3.one * .25f, .25f, 1, .1f);
        //        });

        //    timePosition = firstPartDuration * ((float)index++ / winScreen_moneyAnimImageRefPoints.Length);

        //    sequence.Insert(timePosition, moneyFirstMoveTween).Insert(timePosition, moneyFirstScaleTween)
        //        .Insert(timePosition + 1f, moneySecondMoveTween).Insert(timePosition + 1f, moneySecondScaleTween);
        //}
    }

    private void OnLevelFailed()
    {
        //inGameScreen.gameObject.SetActive(false);
        //loseScreen.gameObject.SetActive(true);
    }

    private void OnMoneyUpdated(int updatedAmount)
    {
        Utils.KillTweenIfActive(ref m_MoneyNumaretorTween);

        m_MoneyNumaretorTween = DOVirtual.Int(int.Parse(m_InGameScreen_MoneyText.text), GameManager.Instance.CurrentMoney, .5f, intValue =>
        {
            m_InGameScreen_MoneyText.text = intValue.ToString();
        }).OnComplete(() => m_MoneyNumaretorTween = null);
    }

    private void OnSelectionResume()
    {
        m_IncrementalParent.DOScale(Vector3.zero, .25f)
            .OnComplete(() => m_PauseScreen.gameObject.SetActive(false));
    }

    private void OnSelectionPause()
    {
        List<int> indexPool = GameManager.Instance.Incrementals.ConvertAll(inc => GameManager.Instance.Incrementals.IndexOf(inc));

        for (int i = 0; i < m_Incrementals.Count; i++)
        {
            int randomIndex = indexPool[UnityEngine.Random.Range(0, indexPool.Count)];
            indexPool.Remove(randomIndex);

            m_Incrementals[i].Initialize(GameManager.Instance.Incrementals[randomIndex]);
        }

        m_LevelProgressBarFillerImage.fillAmount = 0f;

        m_IncrementalParent.DOScale(Vector3.one, .25f)
            .OnStart(() => m_PauseScreen.gameObject.SetActive(true))
            .OnComplete(() =>
            {
                m_Incrementals.ForEach(incremental => incremental.ChangeState(true));
            });
    }

    private void OnWallHealthChanged(WallHealthChangedEventArgs eventArgs)
    {
        if (eventArgs.WallType == WallType.Enemy)
        {
            if (eventArgs.IsManual)
            {
                m_StageProgressBarFillerImage.fillAmount = 0f;
                DOVirtual.Float(0f, 1f, 2.25f, floatValue => m_StageProgressBarFillerImage.fillAmount = floatValue).SetDelay(1f);
                return;
            }

            m_StageProgressBarFillerImage.fillAmount = eventArgs.Progress;
        }
    }

    private void OnLevelProgress(LevelProgressEventArgs eventArgs)
    {
        m_LevelProgressBarFillerImage.fillAmount = eventArgs.Progress;
    }



#region TargetIndicators

    //public TargetIndicator AddTargetIndicator(GameObject target, Color color, Sprite inScreenImage, Sprite offScreenImage)
    //{
    //    Canvas canvas = GetComponent<Canvas>();
    //    //TargetIndicator indicator = Instantiate(targetIndicatorPrefab, canvas.transform);
    //    TargetIndicator indicator = ObjectPooler.Instance.SpawnFromPool("targetIndicator", transform.position, Quaternion.identity, false).GetComponent<TargetIndicator>();
    //    indicator.InitialiseTargetIndicator(target, CameraController.Instance.cam, canvas);
    //    indicator.SetImageAndColors(color, inScreenImage, offScreenImage);
    //    indicator.transform.SetParent(targetIndicatorsParent, false);
    //    indicator.rectTransform.localScale = Vector3.one * .45f;
    //    targetIndicators.Add(indicator);

    //    indicator.gameObject.SetActive(true);

    //    return indicator;
    //}

    //void UpdateTargetIndicators()
    //{
    //    if (targetIndicators.Count > 0)
    //    {
    //        targetIndicators.ForEach(targetIndicator => targetIndicator.UpdateTargetIndicator());
    //    }
    //}

    //public void ChangeIndicatorTarget(TargetIndicator indicator, GameObject target)
    //{
    //    indicator.InitialiseTargetIndicator(target, CameraController.Instance.cam, GetComponent<Canvas>());
    //}

    //public void RemoveTargetIndicator(TargetIndicator indicator)
    //{
    //    indicator.gameObject.SetActive(false);
    //    targetIndicators.Remove(indicator);

    //    ObjectPooler.Instance.PushToQueue("targetIndicator", indicator.gameObject, false);
    //}

#endregion

#region Button Clicks

    //public void TapToStartButtonClick()
    //{
    //    //Taptic.Light();

    //    startScreen.gameObject.SetActive(false);
    //    inGameScreen.gameObject.SetActive(true);
    //    //tapToStartTween.Kill();

    //    GameManager.Instance.StartLevel();

    //}

    //public void RetryButtonClick()
    //{
    //    //Taptic.Light();
    //    retryButton.interactable = false;
    //    GameManager.Instance.RestartLevel();
    //}

    //public void NextLevelButtonClick()
    //{
    //    //Taptic.Light();
    //    nextButton.interactable = false;
    //    GameManager.Instance.NextLevel();
    //}

#endregion

#region Incrementals

    IEnumerator IncrementalsAnimationCoroutine(params Transform[] boosts)
    {
        yield return new WaitForSeconds(2.0f);

        Sequence sequence = DOTween.Sequence();

        Ease ease = Ease.InOutBounce;
        Vector3 punchScale = Vector3.one * .1f;
        float duration = .5f;
        int vibrato = 1;


        foreach (Transform boost in boosts)
        {
            sequence.Join(boost.DOPunchScale(punchScale, duration, vibrato).SetEase(ease));
        }

        sequence.SetLoops(-1, LoopType.Yoyo);
        sequence.SetDelay(1.5f);
    }

#endregion
}
