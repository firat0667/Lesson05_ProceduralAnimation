using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Game
{
    [ExecuteInEditMode]
    public class PneumaticArm : MonoBehaviour
    {
        [SerializeField]
        public Transform    m_target;

        [SerializeField]
        public Transform    m_arm;

        [SerializeField]
        public Transform    m_endPiece;

        [SerializeField, Range(0.0f, 1.0f)]
        public float        m_fArmOffset = 0.5f;

        #region Properties

        public bool IsValid => m_target != null && m_arm != null && m_endPiece != null;

        #endregion

        private void LateUpdate()
        {
            if (!IsValid)
            {
                return;
            }

            // look at target
            transform.LookAt(m_target, Vector3.forward);
            transform.localRotation *= Quaternion.Euler(90.0f, 0.0f, 0.0f);     // <-- Fix orientation

            // extend the arm
            float fDistance = Vector3.Distance(transform.position, m_target.position);
            m_arm.localPosition = new Vector3(0.0f, fDistance - m_fArmOffset, 0.0f);

            // finally set the end piece position / rotation
            m_endPiece.position = m_target.position;
            m_endPiece.rotation = m_target.rotation;
        }
    }
}