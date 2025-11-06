using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEngine.UIElements;

namespace Game
{
    [CustomEditor(typeof(IK_Example))]
    public class IK_ExampleEditor : Editor
    {
        Vector2 m_vTarget = Vector2.right * 3.0f;

        private void OnSceneGUI()
        {
            Tools.current = Tool.None;
            IK_Example ie = target as IK_Example;

            // draw/move target
            m_vTarget = Handles.DoPositionHandle(m_vTarget, Quaternion.identity);
            Handles.color = Color.red;
            Handles.SphereHandleCap(0, m_vTarget, Quaternion.identity, 0.2f, EventType.Repaint);

            // solve for the bone angles 
            TwoBoneIKSolver();

            for (int i = 0; i < 36; ++i)
            {
                float fAngle = (i / 36.0f) * 360.0f;
                Handles.matrix = Matrix4x4.Rotate(Quaternion.AngleAxis(fAngle, m_vTarget.normalized));

                // draw the bone hierarchy
                Vector2 vParentPosition = Vector2.zero;
                float fParentAngle = 0.0f;
                foreach (IK_Example.Bone bone in ie.m_bones)
                {
                    DrawBone(bone, vParentPosition, fParentAngle);

                    Vector2 vBoneForward = bone.GetForward(fParentAngle);
                    vParentPosition += vBoneForward * bone.m_fLength;
                    fParentAngle += bone.m_fAngle;
                }
            }
            Handles.matrix = Matrix4x4.identity;

            // Forward Kinematics
            //m_vTarget = vParentPosition;
        }

        private void DrawBone(IK_Example.Bone bone, Vector2 vParentPosition, float fParentAngle)
        {
            // draw bone
            Vector2 vBoneForward = bone.GetForward(fParentAngle);
            Vector2 vBoneRight = new Vector2(-vBoneForward.y, vBoneForward.x);
            Vector2 vEndPoint = vParentPosition + vBoneForward * bone.m_fLength;
            Handles.color = new Color(1.0f, 0.5f, 0.0f);
            Handles.SphereHandleCap(0, vParentPosition, Quaternion.identity, 0.2f, EventType.Repaint);
            Handles.DrawLine(vParentPosition, vEndPoint, 5.0f);

            // draw thickness
            Vector3[] corners = new Vector3[]{
                    vParentPosition - vBoneRight * bone.m_fThickness,
                    vParentPosition - vBoneRight * bone.m_fThickness * 0.7f + vBoneForward * bone.m_fLength,
                    vParentPosition + vBoneRight * bone.m_fThickness * 0.7f + vBoneForward * bone.m_fLength,
                    vParentPosition + vBoneRight * bone.m_fThickness
                };
            Handles.color = Color.black;
            for (int i = 0; i < 4; ++i)
            {
                Handles.DrawLine(corners[i], corners[(i + 1) % 4], 2);
            }
        }

        private void TwoBoneIKSolver()
        {
            // get bones
            IK_Example ie = target as IK_Example;
            IK_Example.Bone upperArm = ie.m_bones[0];
            IK_Example.Bone lowerArm = ie.m_bones[1];

            // calculate angle to target
            float fTargetAngle = Mathf.Atan2(m_vTarget.y, m_vTarget.x);

            // calculate chain length
            float fChainLength = upperArm.m_fLength + lowerArm.m_fLength;

            // out of reach?
            if (m_vTarget.magnitude > fChainLength)
            {
                upperArm.m_fAngle = fTargetAngle;
                lowerArm.m_fAngle = 0.0f;
                return;
            }

            // Law of cosines!
            float a = upperArm.m_fLength;
            float b = lowerArm.m_fLength;
            float c = m_vTarget.magnitude;

            // calculate upper arm angle
            upperArm.m_fAngle = fTargetAngle + Mathf.Acos((a * a + c * c - b * b) / (2 * a * c));

            // calculate lower arm angle
            Vector2 vUpperArmEnd = upperArm.GetForward(0.0f) * upperArm.m_fLength;
            Vector2 vToTarget = m_vTarget - vUpperArmEnd;
            lowerArm.m_fAngle = Mathf.Atan2(vToTarget.y, vToTarget.x) - upperArm.m_fAngle;

        }
    }
}