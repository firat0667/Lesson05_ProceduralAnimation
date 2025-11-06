using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Game
{
    [CustomEditor(typeof(ShoulderPack))]
    public class ShoulderPackEditor : Editor
    {
        private void OnSceneGUI()
        {
            ShoulderPack sp = target as ShoulderPack;
            Handles.color = Color.red;
            Handles.DrawLine(sp.transform.position, sp.Target, 3.0f);
            Handles.SphereHandleCap(0, sp.Target, Quaternion.identity, 0.3f, EventType.Repaint);
            sp.Target = Handles.DoPositionHandle(sp.Target, Quaternion.identity);
        }
    }
}