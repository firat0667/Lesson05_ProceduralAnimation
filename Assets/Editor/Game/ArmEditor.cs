using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Game
{
    [CustomEditor(typeof(Arm))]
    public class ArmEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();

            // edit local target
            Arm arm = target as Arm;
            arm.LocalTarget = EditorGUILayout.Vector3Field("Local Target", arm.LocalTarget);
        }

        private void OnSceneGUI()
        {
            Arm arm = target as Arm;
            Handles.color = Color.red;
            Handles.DrawLine(arm.transform.position, arm.WorldTarget, 3.0f);
            Handles.SphereHandleCap(0, arm.WorldTarget, Quaternion.identity, 0.3f, EventType.Repaint);
            //arm.LocalTarget = Handles.DoPositionHandle(arm.LocalTarget, Quaternion.identity);

            Handles.color = Color.yellow;
            Handles.SphereHandleCap(0, arm.Pole, Quaternion.identity, 0.3f, EventType.Repaint);
        }
    }
}