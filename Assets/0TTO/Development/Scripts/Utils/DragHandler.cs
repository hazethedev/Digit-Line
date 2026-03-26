using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using DG.Tweening;

public class DragHandler : MonoBehaviour, IPointerClickHandler, IPointerDownHandler, IPointerUpHandler, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    #region Drag Events
    public UnityAction PointerClickEvent;
    public UnityAction PointerDownEvent;
    public UnityAction PointerUpEvent;
    public UnityAction BeginDragEvent;
    public UnityAction DragEvent;
    public UnityAction EndDragEvent;

    public UnityAction<PointerActionType> NullTransformActionEvent;
    public UnityAction BeforePointerDownEvent;
    public UnityAction BeginSnapEvent;
    public UnityAction SnapEvent;
    public UnityAction EndSnapEvent;

    public UnityAction<SequenceCreateEventArgs> SnapSequenceCreateEvent;
    public UnityAction<SequenceCreateEventArgs> BeginDragSequenceCreateEvent;
    public UnityAction<SequenceCreateEventArgs> PointerDownSequenceCreateEvent;
    #endregion

    public Transform Target => m_TargetTransform;

    [Header("Drag Handler Settings")]
    [Space(5)]

    public bool Active = true;
    public SnapPolicy SnapPolicy = SnapPolicy.None;
    public bool UseTweenOnSnap = true;
    public float MainSnapTweenDuration = .1f;
    public DragHandlerConstraints Constraints = DragHandlerConstraints.None;

    public bool IsDragging { get; private set; }

    private Camera m_MainCamera;
    private Transform m_TargetTransform;

    private float m_ZCoord;
    private Vector3 m_Offset;
    private Vector3 m_SnapPoint;
    private Sequence m_DragSnapSequence;
    private Sequence m_PointerDownSequence;
    private bool m_SnapCanceled = false;

    protected virtual void Awake()
    {
        PointerDownEvent += OnPointerDown;
        BeginDragEvent += OnBeginDrag;
        DragEvent += OnDrag;
        EndDragEvent += OnEndDrag;
        PointerUpEvent += OnPointerUp;
        PointerClickEvent += OnPointerClick;

        BeforePointerDownEvent += OnBeforePointerDown;

        BeginSnapEvent += OnBeginSnap;
        SnapEvent += OnSnap;
        EndSnapEvent += OnEndSnap;

        SnapSequenceCreateEvent += OnSnapSequenceCreate;
        BeginDragSequenceCreateEvent += OnBeginDragSequenceCreate;
        PointerDownSequenceCreateEvent += OnPointerDownSequenceCreate;

        NullTransformActionEvent += OnNullTransformAction;
    }

    protected virtual void Start() => m_MainCamera = Camera.main;

    protected virtual void OnDestroy()
    {
        PointerDownEvent -= OnPointerDown;
        BeginDragEvent -= OnBeginDrag;
        DragEvent -= OnDrag;
        EndDragEvent -= OnEndDrag;
        PointerUpEvent -= OnPointerUp;
        PointerClickEvent -= OnPointerClick;

        BeforePointerDownEvent -= OnBeforePointerDown;

        BeginSnapEvent -= OnBeginSnap;
        SnapEvent -= OnSnap;
        EndSnapEvent -= OnEndSnap;

        SnapSequenceCreateEvent -= OnSnapSequenceCreate;
        BeginDragSequenceCreateEvent -= OnBeginDragSequenceCreate;
        PointerDownSequenceCreateEvent -= OnPointerDownSequenceCreate;

        NullTransformActionEvent -= OnNullTransformAction;
    }

    protected void SetTransform(Transform t) => m_TargetTransform = t;
    protected void SetSnapPoint(Vector3 snapPoint) => m_SnapPoint = snapPoint;
    protected virtual Tween CreateSnapTween(Transform currentDraggableTransform, Vector3 currentSnapPoint, float duration) => null;

    private void Snap()
    {
        if (m_DragSnapSequence != null && m_DragSnapSequence.IsActive())
        {
            m_DragSnapSequence.Kill();
        }

        if (m_SnapCanceled)
        {
            m_SnapCanceled = false;
            return;
        }

        m_DragSnapSequence = DOTween.Sequence();

        SequenceCreateEventArgs eventArgs = new SequenceCreateEventArgs(m_DragSnapSequence);
        SnapSequenceCreateEvent?.Invoke(eventArgs);

        Tween mainSnapTween = CreateSnapTween(m_TargetTransform, m_SnapPoint, MainSnapTweenDuration);

        if (mainSnapTween == null)
        {
            mainSnapTween = m_TargetTransform.DOMove(m_SnapPoint, MainSnapTweenDuration);
        }

        m_DragSnapSequence
            .Insert(0f, mainSnapTween)
            .OnStart(() =>
            {
                BeginSnapEvent?.Invoke();
                eventArgs.OnStart?.Invoke();
            })
            .OnUpdate(() => SnapEvent?.Invoke())
            .OnComplete(() =>
            {
                m_DragSnapSequence = null;
                EndSnapEvent?.Invoke();
                eventArgs.OnComplete?.Invoke();
                //m_TargetTransform = null;
            })
            .OnKill(() => eventArgs.OnKill?.Invoke());
    }

    protected void StartExternalSnap(Transform transformToSnap, Vector3 snapPoint)
    {
        SetTransform(transformToSnap);
        SetSnapPoint(snapPoint);
        Snap();
    }

    public void ForceCancelSnap() => m_SnapCanceled = true;

    #region Handlers
    public void OnPointerDown(PointerEventData eventData)
    {
        if (!Active) return;
        BeforePointerDownEvent?.Invoke();
        if (Constraints.HasFlag(DragHandlerConstraints.Down)) return;
        if (!m_TargetTransform)
        {
            NullTransformActionEvent?.Invoke(PointerActionType.Down);
            return;
        }

        if (m_PointerDownSequence != null && m_PointerDownSequence.IsActive())
        {
            m_PointerDownSequence.Kill();
        }

        PointerDownEvent?.Invoke();

        m_PointerDownSequence = DOTween.Sequence();

        SequenceCreateEventArgs eventArgs = new SequenceCreateEventArgs(m_PointerDownSequence);
        PointerDownSequenceCreateEvent?.Invoke(eventArgs);

        m_PointerDownSequence
            .OnStart(() => eventArgs.OnStart?.Invoke())
            .OnComplete(() =>
            {
                m_PointerDownSequence = null;
                eventArgs.OnComplete?.Invoke();
            })
            .OnKill(() =>
            {
                m_PointerDownSequence = null;
                eventArgs.OnKill?.Invoke();
            });
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (!Active || Constraints.HasFlag(DragHandlerConstraints.Click)) return;
        if (!m_TargetTransform)
        {
            NullTransformActionEvent?.Invoke(PointerActionType.Click);
            return;
        }
        else
        {
            if (!IsDragging) m_TargetTransform = null;
        }

        PointerClickEvent?.Invoke();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (!Active || Constraints.HasFlag(DragHandlerConstraints.Drag)) return;
        if (!m_TargetTransform)
        {
            NullTransformActionEvent?.Invoke(PointerActionType.BeginDrag);
            return;
        }

        if (m_DragSnapSequence != null && m_DragSnapSequence.IsActive())
        {
            m_DragSnapSequence.Kill();
        }

        m_DragSnapSequence = DOTween.Sequence();

        SequenceCreateEventArgs eventArgs = new SequenceCreateEventArgs(m_DragSnapSequence);
        BeginDragSequenceCreateEvent?.Invoke(eventArgs);

        m_DragSnapSequence
            .OnStart(() => eventArgs.OnStart?.Invoke())
            .OnComplete(() =>
            {
                m_DragSnapSequence = null;
                eventArgs.OnComplete?.Invoke();
            })
            .OnKill(() =>
            {
                m_DragSnapSequence = null;
                eventArgs.OnKill?.Invoke();
            });

        BeginDragEvent?.Invoke();
        m_ZCoord = m_MainCamera.WorldToScreenPoint(m_TargetTransform.position).z;
        m_Offset = m_TargetTransform.position - GetWorldPoint();
        m_TargetTransform.position = GetWorldPoint() + m_Offset;
        IsDragging = true;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!Active || Constraints.HasFlag(DragHandlerConstraints.Drag)) return;
        if (!m_TargetTransform)
        {
            NullTransformActionEvent?.Invoke(PointerActionType.Drag);
            return;
        }

        DragEvent?.Invoke();
        m_TargetTransform.position = GetWorldPoint() + m_Offset;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (!Active || Constraints.HasFlag(DragHandlerConstraints.Up)) return;

        if (!m_TargetTransform)
        {
            NullTransformActionEvent?.Invoke(PointerActionType.Up);
            return;
        }

        PointerUpEvent?.Invoke();

        if (!IsDragging && SnapPolicy.HasFlag(SnapPolicy.PointerUp))
        {
            if (UseTweenOnSnap)
            {
                Snap();
            }
            else
            {
                m_TargetTransform.position = m_SnapPoint;
                m_TargetTransform = null;
            }
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (!Active || Constraints.HasFlag(DragHandlerConstraints.Drag)) return;
        if (!m_TargetTransform)
        {
            NullTransformActionEvent?.Invoke(PointerActionType.EndDrag);
            return;
        }

        EndDragEvent?.Invoke();

        if (SnapPolicy.HasFlag(SnapPolicy.DragEnd))
        {
            if (UseTweenOnSnap)
            {
                Snap();
            }
            else
            {
                m_TargetTransform.position = m_SnapPoint;
                m_TargetTransform = null;
            }
        }

        IsDragging = false;
    }
    #endregion

    #region Events
    protected virtual void OnPointerDown()
    {

    }

    protected virtual void OnBeginDrag()
    {

    }

    protected virtual void OnDrag()
    {

    }

    protected virtual void OnEndDrag()
    {

    }

    protected virtual void OnPointerUp()
    {

    }

    protected virtual void OnPointerClick()
    {

    }

    protected virtual void OnBeginSnap()
    {

    }

    protected virtual void OnSnap()
    {

    }

    protected virtual void OnEndSnap()
    {

    }

    protected virtual void OnBeforePointerDown()
    {

    }

    protected virtual void OnBeginDragSequenceCreate(SequenceCreateEventArgs eventArgs)
    {

    }

    protected virtual void OnPointerDownSequenceCreate(SequenceCreateEventArgs eventArgs)
    {

    }

    protected virtual void OnSnapSequenceCreate(SequenceCreateEventArgs eventArgs)
    {

    }

    protected virtual void OnNullTransformAction(PointerActionType pointerActionType)
    {

    }
    #endregion

    private Vector3 GetWorldPoint()
    {
        Vector3 mousePosition = Input.mousePosition;
        mousePosition.z = m_ZCoord;
        Vector3 worldPoint = m_MainCamera.ScreenToWorldPoint(mousePosition);
        worldPoint.z = worldPoint.y * 1.5f;
        worldPoint.y = m_ZCoord;
        worldPoint.x *= 1f;
        return worldPoint;
    }
}

public enum PointerActionType
{
    Down,
    Click,
    BeginDrag,
    Drag,
    EndDrag,
    Up,
}

[System.Flags]
public enum DragHandlerConstraints
{
    None = 0,
    All = 15,
    Down = 1,
    Up = 2,
    Click = 4,
    Drag = 8,
}

[System.Flags]
public enum SnapPolicy
{
    None = 0,
    Everything = 3,
    DragEnd = 1,
    PointerUp = 2,
}

public class SequenceCreateEventArgs : System.EventArgs
{
    public Sequence Sequence;
    public System.Action OnStart;
    public System.Action OnComplete;
    public System.Action OnKill;

    public SequenceCreateEventArgs(Sequence sequence)
    {
        this.Sequence = sequence;
    }
}