using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

namespace Game
{
    [CustomEditor(typeof(Mech), true)]
    public class MechEditor : Editor
    {
        private void OnSceneGUI()
        {
            Mech mech = target as Mech;

            Tools.current = Tool.None;

            // edit move target pose
            Pose p = mech.MoveTarget;
            Handles.color = Color.red;
            p.position = Handles.DoPositionHandle(p.position, p.rotation.normalized);
            p.rotation = Handles.DoRotationHandle(p.rotation.normalized, p.position).normalized;
            mech.MoveTarget = p;
            Handles.SphereHandleCap(0, p.position, Quaternion.identity, 0.25f, EventType.Repaint);

            // draw leg targets
            Handles.color = Color.green;
            foreach (Leg leg in mech.GetComponentsInChildren<Leg>())
            {
                Handles.CubeHandleCap(0, leg.TargetPose.position, Quaternion.identity, 0.4f, EventType.Repaint);
                Handles.CubeHandleCap(0, leg.GroundPose.position, Quaternion.identity, 0.4f, EventType.Repaint);
                Handles.DrawLine(leg.TargetPose.position, leg.GroundPose.position);
            }
        }
    }
}