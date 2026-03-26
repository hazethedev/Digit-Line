#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

[Serializable]
public class PlatformObjects
{
    public GameObject ObjectPrefab;

    public float ZOffset;

    [Range(-10f, 10f)]
    public float XOffset;

    public PlatformObjects(GameObject objectPrefab, float zOffset, float xOffset)
    {
        objectPrefab = ObjectPrefab;
        zOffset = ZOffset;
        xOffset = XOffset;
    }
}

public class RunnerLevelGeneratorSingleRoad : MonoBehaviour
{
    public PathCreation.PathCreator pathCreator;

    [Range(1, 2)]
    public float ObjectOffset = 1;

    GameObject parentObj;

    public List<PlatformObjects> objectList;
    public void CreateRoad()
    {
        parentObj = new GameObject();
        parentObj.transform.position = Vector3.zero;
        parentObj.name = "New Level";


        for (int i = 0; i < objectList.Count; i++)
        {
            GameObject selectedObj = (GameObject)PrefabUtility.InstantiatePrefab(objectList[i].ObjectPrefab);

            if (selectedObj != null)
            {
                selectedObj.transform.position = new Vector3(0, 0, (objectList[i].ZOffset * ObjectOffset));

                float _distanceTravelled = pathCreator.path.GetClosestDistanceAlongPath(selectedObj.transform.position);
                selectedObj.transform.position = pathCreator.path.GetPointAtDistance(_distanceTravelled, PathCreation.EndOfPathInstruction.Stop);
                selectedObj.transform.rotation = pathCreator.path.GetRotationAtDistance(_distanceTravelled, PathCreation.EndOfPathInstruction.Stop);

                selectedObj.transform.position = new Vector3(selectedObj.transform.position.x + objectList[i].XOffset, selectedObj.transform.position.y, selectedObj.transform.position.z);

                selectedObj.transform.parent = parentObj.transform;

            }
        }

    }

}
#endif