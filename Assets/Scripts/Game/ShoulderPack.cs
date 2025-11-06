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
            // change from world spaace  to local space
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

/*
| Function | What it converts                                  | Affected by position & scale?       |
| ----------------------------- | ------------------------------------------------- | ----------------------------------- |
| `TransformPoint()`            | Converts a **local point** to **world space**     | ✔️ Yes (position & scale affect it) |
| `TransformDirection()`        | Converts a **local direction** to **world space** | ❌ No (only rotation affects it)     |
| `InverseTransformPoint()`     | Converts a **world point** to **local space**     | ✔️ Yes (position & scale affect it) |
| `InverseTransformDirection()` | Converts a **world direction** to **local space** | ❌ No (only rotation affects it)     |
*/