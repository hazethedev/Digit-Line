using System.Collections;
using System.Collections.Generic;

using UnityEngine;
using UnityEngine.Events;

[CreateAssetMenu(menuName = "Event Channels/In Game Event Channel")]
public class InGameEventChannel : ScriptableObject
{
    // Game states
    public UnityAction GameStartedEvent;
    public UnityAction LevelStartedEvent;
    public UnityAction LevelAccomplishedEvent;
    public UnityAction LevelFailedEvent;
    public UnityAction<GameStateChangedEventArgs> GameStateChangedEvent;
    public UnityAction GamePausedForSelectionEvent;
    public UnityAction GameResumedForSelectionEvent;

    public UnityAction NextLevelRequestEvent;

    public UnityAction<int> MoneyUpdatedEvent;
    //public UnityAction<Incremental> IncrementalUpgradeEvent;

    public UnityAction<BulletHitEventArgs> BulletHitEvent;
    public UnityAction<MoneyCharHitWallEventArgs> WallHitEvent;
    public UnityAction<LevelProgressEventArgs> LevelProgressEvent;

    public UnityAction<WallHealthChangedEventArgs> WallHealthChangedEvent;

    public void RaiseGameStartedEvent() => GameStartedEvent?.Invoke();

    public void RaiseLevelStartedEvent() => LevelStartedEvent?.Invoke();

    public void RaiseLevelAccomplishedEvent() => LevelAccomplishedEvent?.Invoke();

    public void RaiseLevelFailedEvent() => LevelFailedEvent?.Invoke();

    public void RaiseGameStateChangedEvent(GameStateChangedEventArgs eventArgs) => GameStateChangedEvent?.Invoke(eventArgs);

    public void RaiseGamePausedForSelectionEvent() => GamePausedForSelectionEvent?.Invoke();

    public void RaiseGameResumedForSelectionEvent() => GameResumedForSelectionEvent?.Invoke();

    public void RaiseNextLevelRequestEvent() => NextLevelRequestEvent?.Invoke();

    public void RaiseMoneyUpdatedEvent(int updateAmount) => MoneyUpdatedEvent?.Invoke(updateAmount);

    //public void RaiseIncrementalUpgradeEvent(Incremental incremental)
    //{
    //    IncrementalUpgradeEvent?.Invoke(incremental);
    //}

    public void RaiseBulletHitEvent(BulletHitEventArgs eventArgs) => BulletHitEvent?.Invoke(eventArgs);
    public void RaiseWallHitEvent(MoneyCharHitWallEventArgs eventArgs) => WallHitEvent?.Invoke(eventArgs);
    public void RaiseLevelProgressEvent(LevelProgressEventArgs evenArgs) => LevelProgressEvent?.Invoke(evenArgs);
    public void RaiseWallHealthChangedEvent(WallHealthChangedEventArgs eventArgs) => WallHealthChangedEvent?.Invoke(eventArgs);
}

public struct GameStateChangedEventArgs
{
    public GameState FromState;
    public GameState ToState;
}

public struct BulletHitEventArgs
{
    public BulletController Bulllet;
    public MoneyCharController FiredBy;
    public EnemyMoneyCharController Target;
}

public struct MoneyCharHitWallEventArgs
{
    public MoneyCharAbstract MoneyChar;
    public WallType WallType;
    public Vector3 HitPositionWorld;
    public WallBuilder WallBuilder;
}

public struct WallHealthChangedEventArgs
{
    public MoneyCharHitWallEventArgs RawData;
    public WallType WallType;
    public float HitValue;
    public float CurrentHealth;
    public float Progress;
    public bool IsManual;
}

public struct LevelProgressEventArgs
{
    public float Progress;
}