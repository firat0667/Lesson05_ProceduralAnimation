using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;


namespace Game
{
    [CustomEditor(typeof(Leg), true)]
    public class LegEditor : Editor
    {
        private void OnSceneGUI()
        {
            Leg leg = target as Leg;
            Pose p = leg.TargetPose;

            if (Tools.current == Tool.Move)
            {
                // edit target pose
                Vector3 vNewPosition = Handles.DoPositionHandle(p.position, Quaternion.identity);
                if (Vector3.Distance(vNewPosition, p.position) > 0.001f)
                {
                    p.position = vNewPosition;
                    leg.TargetPose = p;
                    leg.UpdateLeg();
                }
            }

            if (Tools.current == Tool.Rotate)
            {
                // edit target pose 
                Quaternion qNewRotation = Handles.DoRotationHandle(p.rotation, p.position);
                if (Quaternion.Angle(qNewRotation, p.rotation) > 0.001f)
                {
                    p.rotation = qNewRotation.normalized;
                    leg.TargetPose = p;
                    leg.UpdateLeg();
                }
            }

            // draw target pose
            Handles.color = Color.red;
            Handles.SphereHandleCap(0, p.position, Quaternion.identity, 0.25f, EventType.Repaint);

            // draw pole
            Handles.color = Color.yellow;
            Handles.SphereHandleCap(0, leg.Pole, Quaternion.identity, 0.25f, EventType.Repaint);
        }
    }
}