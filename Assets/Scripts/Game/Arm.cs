using Math;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Game
{
    public class Arm : MonoBehaviour
    {
        [SerializeField]
        public Transform[]  m_bones;

        [SerializeField]
        public Vector3[]    m_boneOffsets = new Vector3[3];

        private float       m_fAimingBlend = 0.0f;

        static Vector3[]    sm_armTargets = new Vector3[]
        {
            new Vector3(1.75f, -1.13f, 2.0f),
            new Vector3(1.75f, 0.79f, 3.89f),
        };

        static float[] sm_poleDistances = new float[] { 3.0f, 4.0f };

        #region Properties

        public bool IsValid => m_bones != null && m_bones.Length == 3 && m_bones[0] != null && m_bones[1] != null && m_bones[2] != null;

        public Vector3 LocalTarget { get; set; }

        public Vector3 WorldTarget => MainBody.TransformPoint(LocalTarget);

        public Transform MainBody => transform.parent;

        public Vector3 Pole { get; private set; }

        private Vector3 ToArm
        {
            get
            {
                Vector3 vToArm = (m_bones[0].position - MainBody.position).normalized;
                vToArm.y = 0.0f;
                return vToArm.normalized;
            }
        }

        public bool IsAiming { get; set; }

        #endregion

        private void OnEnable()
        {
            if (IsValid)
            {
                LocalTarget = Vector3.forward * 3.0f + MainBody.InverseTransformDirection(ToArm) * 3.0f;
            }
        }

        private void Update()
        {
            if (!IsValid)
            {
                return;
            }

            // Aiming on / off
            if (Input.GetKeyDown(KeyCode.Space))
            {
                IsAiming = !IsAiming;
            }

            // update aiming
            m_fAimingBlend = Mathf.MoveTowards(m_fAimingBlend, IsAiming ? 1.0f : 0.0f, Time.deltaTime * 0.3f);
            float fAim = MathUtil.EaseOutElastic(m_fAimingBlend);

            // update pole
            Pole = MainBody.position + ToArm * Mathf.Lerp(sm_poleDistances[0], sm_poleDistances[1], fAim);

            // Do 2 Bone IK
            LocalTarget = Vector3.Lerp(sm_armTargets[0], sm_armTargets[1], fAim);
            Math.InverseKinematics.TwoBoneIK(m_bones, m_boneOffsets, WorldTarget, Pole);
        }
    }
}