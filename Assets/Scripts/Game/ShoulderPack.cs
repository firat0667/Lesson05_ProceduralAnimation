using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Game
{
    public class ShoulderPack : MonoBehaviour
    {
        [SerializeField, Range(0.1f, 5.0f)]
        public float        m_fRotationSpeed = 1.0f;

        [SerializeField, Range(10, 120)]
        public float        m_fAngleLimit = 45.0f;

        #region Properties

        public Vector3 Target { get; set; }

        #endregion

        private void OnEnable()
        {
            Target = transform.position + transform.forward * 5.0f;
        }

        private void Update()
        {
            // unlimited lookat
            /*
            Vector3 vToTarget = Target - transform.position;
            Quaternion qTargetRotation = Quaternion.LookRotation(vToTarget);
            transform.rotation = Quaternion.Slerp(transform.rotation, qTargetRotation, Time.deltaTime * m_fRotationSpeed);
            */

            // get directon
            Vector3 vToTarget = Target - transform.position;
            Vector3 vLocalDirection = transform.InverseTransformDirection(vToTarget);

            // limit the direction
            float fAngleInRad = m_fAngleLimit * Mathf.Deg2Rad;
            Vector3 vLookDirection = Vector3.RotateTowards(Vector3.forward, vLocalDirection, fAngleInRad, 0);

            // get limited target rotation
            Quaternion qTargetRotation = Quaternion.LookRotation(vLookDirection);
            transform.localRotation = Quaternion.Slerp(transform.localRotation, qTargetRotation, Time.deltaTime * m_fRotationSpeed);
        }
    }
}