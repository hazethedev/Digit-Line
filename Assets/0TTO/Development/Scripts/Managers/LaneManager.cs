using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LaneManager : Singleton<LaneManager>
{
    [SerializeField] private LaneController[] m_Lanes;

    public int Count => m_Lanes.Length;

    public LaneController GetLane(int index)
    {
        return m_Lanes[index];
    }

    public LaneController GetRandomLane()
    {
        return m_Lanes[Random.Range(0, m_Lanes.Length)];
    }

    public void ToggleDroppables()
    {
        foreach (LaneController lane in m_Lanes)
            lane.ToggleDroppable();
    }
}
