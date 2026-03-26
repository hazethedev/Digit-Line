#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(RunnerLevelGeneratorSingleRoad))]
public class RunnerLevelGeneratorButton : Editor
{

    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        RunnerLevelGeneratorSingleRoad levelGenerator = (RunnerLevelGeneratorSingleRoad)target;

        if (GUILayout.Button("Create Level"))
        {
            levelGenerator.CreateRoad();
        }
    }
}

#endif
