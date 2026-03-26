using System.Collections.Generic;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using DG.Tweening;
using System.Linq;

[DefaultExecutionOrder(-5)]
public class GameManager : Singleton<GameManager>
{
    public int Level { get; private set; } = 1;
    [field: SerializeField] public GameState State { get; private set; }
    public int CurrentMoney = 0;
    public int MoneyEarnedInLevel = 0;
    public int Multiplier = 1;

    private IPausable[] m_Pausables;

    public int SelfHealthMax { get; private set; } = 100;
    public int EnemyHealthMax { get; private set; } = 100;
    [field: SerializeField] public int SelfHealth { get; private set; } = 100;
    [field: SerializeField] public int EnemyHealth { get; private set; } = 100;
    [field: SerializeField] public WallBuilder SelfWallBuilder { get; private set; }

    [field: SerializeField] public List<IncrementalBase> Incrementals { get; private set; }

    public int HitTimeToPause = 10;
    private int m_HitTime;

    [field: SerializeField] public InGameEventChannel InGameEventChannel { get; private set; }

    protected override void Awake()
    {
        InGameEventChannel.WallHitEvent += OnWallHit;
    }

    private void OnDestroy()
    {
        InGameEventChannel.WallHitEvent -= OnWallHit;
    }

    private void OnWallHit(MoneyCharHitWallEventArgs eventArgs)
    {
        int value = eventArgs.MoneyChar.AbsoluteValue;
        float currentHealth;
        float progress;

        if (eventArgs.WallType == WallType.Enemy)
        {
            EnemyHealth -= value;

            if (EnemyHealth <= 0)
            {
                foreach (IPausable pausable in m_Pausables) pausable.Pause();
                UIAnimationManager.Instance.LevelWinLoseScreenOpen(true);
                return;
            }

            currentHealth = EnemyHealth;
            progress = (float)EnemyHealth / EnemyHealthMax;

            m_HitTime += value;

            float levelProgress = (float)m_HitTime / HitTimeToPause;
            InGameEventChannel.RaiseLevelProgressEvent(new LevelProgressEventArgs { Progress = levelProgress });

            if (m_HitTime >= HitTimeToPause)
            {
                m_HitTime -= HitTimeToPause;
                PauseGame(true);
                InGameEventChannel.RaiseGamePausedForSelectionEvent();
            }
        }
        else
        {
            SelfHealth -= value;

            if (SelfHealth <= 0)
            {
                foreach (IPausable pauseable in m_Pausables) pauseable.Pause();
                UIAnimationManager.Instance.LevelWinLoseScreenOpen(false);
                return;
            }

            currentHealth = SelfHealth;
            progress = SelfHealth / SelfHealthMax;
        }

        InGameEventChannel.RaiseWallHealthChangedEvent(new WallHealthChangedEventArgs { WallType = eventArgs.WallType, CurrentHealth = currentHealth, HitValue = value, RawData = eventArgs, Progress = progress, IsManual = false });

        eventArgs.MoneyChar.ReturnToPool();

        eventArgs.WallBuilder.DestroyBricks(value);
    }

    private void Start()
    {
        //Application.targetFrameRate = 60;
        InputManager.Instance.isActive = false;
        EnemyCharSpawner.Instance.IsActive = false;
        HandleSettings();
        HandleData();
        StartGame();
        SelfHealthMax = GetIncrementalValueInt(IncrementalType.BaseMoney);
        SelfHealth = SelfHealthMax;
        SelfWallBuilder.BrickCountToBuild = SelfHealth;

        Taptic.Heavy();


        StartCoroutine(GetPausables());
    }

    private void OnNextLevelRequest()
    {
        InputManager.Instance.isActive = false;
        EnemyCharSpawner.Instance.IsActive = false;

        Taptic.Light();

        UIAnimationManager.Instance.LevelWinLoseScreenOpen(true);
    }

    private void HandleData()
    {
        Level = JSONDataManager.Instance.data.InGameLevel;
        CurrentMoney = JSONDataManager.Instance.data.TotalMoney;

        JSONDataManager.Instance
            .data
            .IncrementalLevels
            .ForEach(levelData => Incrementals.Find(inc => inc.Type == levelData.Type).Level = levelData.Level);
    }

    public int GetIncrementalValueInt(IncrementalType type)
    {
        IncrementalBase inc = Incrementals.Find(inc => inc.Type == type);
        return inc.GetIntValue(inc.Level);
    }

    public float GetIncrementalValueFloat(IncrementalType type)
    {
        IncrementalBase inc = Incrementals.Find(inc => inc.Type == type);
        return inc.GetFloatValue(inc.Level);
    }

    public void StartLevel()
    {
        ChangeState(GameState.Playing);
        ElephantSDK.Elephant.LevelStarted(JSONDataManager.Instance.data.InGameLevel);
        InputManager.Instance.isActive = true;
        EnemyCharSpawner.Instance.IsActive = true;
        InGameEventChannel.RaiseLevelStartedEvent();

        Taptic.Light();

    }

    private void StartGame()
    {
        InGameEventChannel.RaiseGameStartedEvent();
        ChangeState(GameState.Started);
    }

    public void NextLevel()
    {
        DOTween.KillAll();

        ElephantSDK.Elephant.LevelCompleted(JSONDataManager.Instance.data.InGameLevel);
        JSONDataManager.Instance.data.InGameLevel++;

        if (JSONDataManager.Instance.data.InGameLevel >= SceneManager.sceneCountInBuildSettings - 1)
        {
            int selectedLevel = UnityEngine.Random.Range(1, SceneManager.sceneCountInBuildSettings);
            JSONDataManager.Instance.data.RealLevel = selectedLevel;

            SceneManager.LoadScene(selectedLevel);
        }
        else
        {
            JSONDataManager.Instance.data.RealLevel++;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }

        JSONDataManager.Instance.SaveData();
    }

    public void EndLevel(bool success = true)
    {
        if (State == GameState.Ended)
            return;

        ChangeState(GameState.Ended);

        if (success)
        {
            InGameEventChannel.RaiseLevelAccomplishedEvent();
            //ElephantSDK.Elephant.LevelCompleted(JSONDataManager.Instance.data.InGameLevel);
        }
        else
        {
            InGameEventChannel.RaiseLevelFailedEvent();
            //ElephantSDK.Elephant.LevelFailed(JSONDataManager.Instance.data.InGameLevel);
        }
    }

    public void RestartLevel()
    {
        DOTween.KillAll();
        ElephantSDK.Elephant.LevelFailed(JSONDataManager.Instance.data.InGameLevel);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void PauseGame(bool selectionPause)
    {
        if (State == GameState.Paused)
        {
            foreach (IPausable pauseable in m_Pausables) pauseable.Resume();

            ChangeState(GameState.Playing);

            if (selectionPause) InGameEventChannel.RaiseGameResumedForSelectionEvent();
        }
        else if (State == GameState.Playing)
        {
            foreach (IPausable pauseable in m_Pausables) pauseable.Pause();

            ChangeState(GameState.Paused);
            if (selectionPause) InGameEventChannel.RaiseGamePausedForSelectionEvent();
        }
    }

    public void ChangeState(GameState state)
    {
        if (State == state) return;

        GameState previousState = State;
        State = state;
        InGameEventChannel.RaiseGameStateChangedEvent(new GameStateChangedEventArgs { FromState = previousState, ToState = State });
    }

    public void UpdateMoney(int amount)
    {
        CurrentMoney += amount;
        JSONDataManager.Instance.data.TotalMoney = CurrentMoney;
        JSONDataManager.Instance.SaveData();

        if (amount > 0)
        {
            MoneyEarnedInLevel += amount;
        }

        InGameEventChannel.RaiseMoneyUpdatedEvent(amount);
    }

    private void OnDisable() => JSONDataManager.Instance.SaveData();

    private void HandleSettings()
    {
        System.Threading.Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo("en-US");
        DOTween.useSafeMode = false;
        DOTween.SetTweensCapacity(750, 125);
        Input.multiTouchEnabled = false;
    }

    public void OnUpgradeIncremental(IncrementalType type)
    {
        if (type == IncrementalType.BaseMoney)
        {
            IncrementalBase incremental = Incrementals.Find(inc => inc.Type == IncrementalType.BaseMoney);

            int preValue = incremental.GetIntValue(incremental.Level - 1);
            int currentValue = incremental.GetIntValue(incremental.Level);
            int addValue = currentValue - preValue;

            SelfWallBuilder.AddBricks(addValue);
        }
    }

    private IEnumerator GetPausables()
    {
        yield return Utils.GetWaitForSeconds(.1f);

        m_Pausables = FindObjectsOfType<MonoBehaviour>(true).OfType<IPausable>().ToArray();
    }
}

public enum GameState
{
    None,
    Started,
    Playing,
    Paused,
    Ended,
}
