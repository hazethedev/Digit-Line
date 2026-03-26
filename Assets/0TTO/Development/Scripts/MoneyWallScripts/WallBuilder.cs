using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WallBuilder : MonoBehaviour
{
    [SerializeField] private Transform m_BrickPrefab;
    [SerializeField] private Vector3 m_BrickOffset;

    [Header("Formation Settings")]
    [SerializeField] private int m_Width;
    [SerializeField] private int m_Height;
    [SerializeField] private int m_Depth;

    [Space(5)]
    [SerializeField] private int m_BrickCountToBuild = 100;
    public int BrickCountToBuild { get => m_BrickCountToBuild; set => m_BrickCountToBuild = value; }
    [field: SerializeField] public WallBuilderPolicy WallBuilderPolicy { get; private set; }

    [field: SerializeField] public List<Transform> Bricks { get; private set; }

    private List<Transform> m_BricksRemoved;

    private void Start()
    {
        Bricks = new List<Transform>();
        m_BricksRemoved = new List<Transform>();

        if (WallBuilderPolicy == WallBuilderPolicy.BuildWithCount) BuildWallWithTotalCount();
        else BuildWallWithFormationSettings();

        MoveBricks();

        Transform wallTransform = transform;
        for (int i = 0; i < 50; i++)
        {
            Transform brick = Instantiate(m_BrickPrefab, wallTransform);
            brick.gameObject.SetActive(false);
            brick.localPosition = Vector3.zero;
            m_BricksRemoved.Add(brick);
        }
    }

    private float CalculateInitOffset(float unit, float offset)
        => unit % 2 == 0 ? offset * .5f : 0f;

    protected virtual void OnCreateBuildSequence(Sequence sequence, ref float timePosition, ref float duration)
    {

    }

    protected virtual void HandleBrickInitOffset(Transform brick, Vector3 initPosition)
    {
        brick.localPosition = new Vector3(0f, 50f, -25f);
    }

    private void MoveBricks()
    {
        float duration = .5f;
        float timePosition = 0f;
        Sequence sequence = DOTween.Sequence();
        OnCreateBuildSequence(sequence, ref timePosition, ref duration);

        int index = 0;
        foreach (Transform brick in Bricks)
        {
            Vector3 initPosition = brick.localPosition;
            HandleBrickInitOffset(brick, initPosition);

            Tween moveTween = brick.DOLocalMove(initPosition, duration)
                .SetEase(Ease.Linear)
                .OnStart(() => brick.gameObject.SetActive(true))
                .OnComplete(() => AudioManager.Instance.Play(AudioClipType.Hit));
            sequence.Insert(timePosition, moveTween);

            float additionalTime = (duration * ((float)index++ / Bricks.Count)) * .1f;
            timePosition += additionalTime;
        }
    }

    public void AddBricks(int amount)
    {
        int width = 10;
        int height = 8;

        int depth = Mathf.FloorToInt(m_BrickCountToBuild / (width * height));


        float initPosX = CalculateInitOffset(width, m_BrickOffset.x);
        float initPosY;
        float initPosZ = CalculateInitOffset(depth, m_BrickOffset.z);

        initPosX -= m_BrickOffset.x * (width * .5f);
        initPosY = m_BrickOffset.y;
        initPosZ += m_BrickOffset.z * (depth * .5f);

        Vector3 initPos = new Vector3(initPosX, initPosY, initPosZ);

        int range = m_BricksRemoved.Count - amount;
        List<Transform> bricksToAdd = m_BricksRemoved.GetRange(range, amount);
        m_BricksRemoved.RemoveRange(range, amount);

        Vector3 nextPos = Bricks[Bricks.Count - 1].localPosition;
        if (Bricks.Count % width == 0) nextPos.x += m_BrickOffset.x;

        float duration = .5f;
        float timePosition = 0f;
        Sequence addSequence = DOTween.Sequence();

        int index = 0;
        for (int i = 0; i < bricksToAdd.Count; i++)
        {
            Transform brickTransform = bricksToAdd[i];

            if (nextPos.x >= (initPos.x + (m_BrickOffset.x * width)))
            {
                if (nextPos.y >= (m_BrickOffset.y * (height - 1)))
                {
                    nextPos = initPos;
                    nextPos.z -= m_BrickOffset.z;
                }
                else
                {
                    nextPos.x = initPosX;
                    nextPos.y += m_BrickOffset.y;
                }
            }
            else nextPos.x += m_BrickOffset.x;

            brickTransform.localPosition = nextPos;
            Bricks.Add(brickTransform);
            brickTransform.gameObject.SetActive(false);

            Vector3 initPosition = brickTransform.localPosition;
            HandleBrickInitOffset(brickTransform, initPosition);

            Tween moveTween = brickTransform.DOLocalMove(initPosition, duration)
                .SetEase(Ease.Linear)
                .OnStart(() => brickTransform.gameObject.SetActive(true))
                .OnComplete(() => AudioManager.Instance.Play(AudioClipType.Hit));

            addSequence.Insert(timePosition, moveTween);

            float additionalTime = (duration * ((float)index++ / bricksToAdd.Count)) * .2f;
            timePosition += additionalTime;
        }
    }

    public void DestroyBricks(int moneyAmount)
    {
        int range = Bricks.Count - moneyAmount;

        List<Transform> bricksRemoved = Bricks.GetRange(range, moneyAmount);
        Bricks.RemoveRange(range, moneyAmount);

        bricksRemoved.Reverse();

        float duration = .5f;
        float timePosition = 0f;

        Sequence removeSequence = DOTween.Sequence();

        int index = 0;
        foreach (Transform brickRemoved in bricksRemoved)
        {
            Vector3 initScale = brickRemoved.localScale;

            Tween scaleTween = brickRemoved.DOScale(Vector3.zero, duration)
                .SetEase(Ease.OutBack)
                .OnStart(() =>
                {
                    GameObject particleGO = ObjectPooler.Instance.SpawnFromPool("moneyDestroyParticle", Vector3.zero, Quaternion.Euler(180f, 360f, 0f), false, true);
                    particleGO.transform.position = brickRemoved.position;
                    particleGO.SetActive(true);
                    particleGO.GetComponent<ParticleSystem>().Play();

                    StartCoroutine(MakeParticleReturnToPool(particleGO));
                })
                .OnComplete(() => 
                {
                    m_BricksRemoved.Add(brickRemoved);
                    brickRemoved.gameObject.SetActive(false);
                    brickRemoved.localScale = initScale;
                });

            removeSequence.Insert(timePosition, scaleTween);

            float additionalTime = (duration * ((float)index++ / bricksRemoved.Count)) * 1f;
            timePosition += additionalTime;
        }
    }

    private IEnumerator MakeParticleReturnToPool(GameObject go)
    {
        yield return Utils.GetWaitForSeconds(2f);
        ObjectPooler.Instance.PushToQueue("moneyDestroyParticle", go);
    }

    private void BuildWallWithFormationSettings()
    {
        Transform wallTransform = transform;

        float initPosX = CalculateInitOffset(m_Width, m_BrickOffset.x);
        float initPosY /*= CalculateInitOffset(m_Height, m_BrickOffset.y)*/;
        float initPosZ = CalculateInitOffset(m_Depth, m_BrickOffset.z);

        initPosX -= m_BrickOffset.x * (m_Width * .5f);
        initPosY = m_BrickOffset.y;
        initPosZ -= m_BrickOffset.z * (m_Depth * .5f);

        Vector3 initPos = new Vector3(initPosX, initPosY, initPosZ);

        //int brickIndex = 0;
        for (int x = 0; x < m_Depth; x++)
        {
            initPos.y = initPosY;
            for (int y = 0; y < m_Height; y++)
            {
                initPos.x = initPosX;
                for (int z = 0; z < m_Width; z++)
                {
                    Transform brickTransform = Instantiate(m_BrickPrefab, wallTransform, true);
                    brickTransform.localPosition = initPos;
                    Bricks.Add(brickTransform);
                    //brickIndex++;
                    brickTransform.gameObject.SetActive(false);

                    initPos.x += m_BrickOffset.x;
                }
                initPos.y += m_BrickOffset.y;
            }
            initPos.z += m_BrickOffset.z;
        }
    }

    private void BuildWallWithTotalCount()
    {
        Transform wallTransform = transform;

        int width = 10;
        int height = 8;

        int depth = Mathf.FloorToInt(m_BrickCountToBuild / (width * height));


        float initPosX = CalculateInitOffset(width, m_BrickOffset.x);
        float initPosY;
        float initPosZ = CalculateInitOffset(depth, m_BrickOffset.z);

        initPosX -= m_BrickOffset.x * (width * .5f);
        initPosY = m_BrickOffset.y;
        initPosZ += m_BrickOffset.z * (depth * .5f);

        Vector3 initPos = new Vector3(initPosX, initPosY, initPosZ);
        Vector3 nextPos = initPos;

        for (int i = 0; i < m_BrickCountToBuild; i++)
        {
            Transform brickTransform = Instantiate(m_BrickPrefab, wallTransform, true);
            brickTransform.localPosition = nextPos;
            Bricks.Add(brickTransform);
            brickTransform.gameObject.SetActive(false);

            nextPos.x += m_BrickOffset.x;

            if (nextPos.x >= (initPos.x + (m_BrickOffset.x * width)))
            {
                if (nextPos.y >= (m_BrickOffset.y * (height - 1)))
                {
                    nextPos = initPos;
                    nextPos.z -= m_BrickOffset.z;
                }
                else
                {
                    nextPos.x = initPosX;
                    nextPos.y += m_BrickOffset.y;
                }
            }
        }

    }
}

public enum WallBuilderPolicy
{
    BuildWithCount,
    BuildWithFormationSettings,
}
