using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(WorldUpgrade))]
[CanEditMultipleObjects]
public class WorldUpgradeEditor : Editor
{

    public override void OnInspectorGUI()
    {
        WorldUpgrade myTarget = (WorldUpgrade)target;
        DrawDefaultInspector();

        if (GUILayout.Button("Delete upgrade prefs"))
        {
            PlayerPrefs.DeleteKey("CurrentWorldUpgrade");
        }

    }
}
