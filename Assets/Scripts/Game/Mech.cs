using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Game
{
    public class Mech : MonoBehaviour
    {
        [SerializeField, Range(1.0f, 20.0f)]
        public float        m_fMoveSpeed = 8.0f;

        [SerializeField, Range(0.5f, 5.0f)]
        public float        m_fRotationSpeed = 1.0f;

        [SerializeField, Range(0.0f, 1.0f)]
        public float        m_fHipSwayAmount = 1.0f;


        [SerializeField]
        private Transform   m_hip;

        private Leg[]       m_legs;

        #region Properties

        public Pose MoveTarget { get; set; }

        #endregion

        void OnEnable()
        {
            MoveTarget = new Pose(transform.position, transform.rotation);
            m_legs = GetComponentsInChildren<Leg>();
        }

        private void Update()
        {
            // update position
            transform.position = Vector3.MoveTowards(transform.position, MoveTarget.position, Time.deltaTime * m_fMoveSpeed);

            // update rotation
            transform.rotation = Quaternion.Slerp(transform.rotation, MoveTarget.rotation, Time.deltaTime * m_fRotationSpeed);

            // set hip position
            Vector3 vFeetCenter = Vector3.zero;
            float fHipSway = 0.0f;
            foreach (Leg leg in m_legs)
            {
                vFeetCenter += leg.TargetPose.position;

                if (leg.IsStepping)
                {
                    fHipSway = leg.LiftAmount * (leg.IsRight ? 1.0f : -1.0f);
                }
            }

            vFeetCenter /= m_legs.Length;

            // add hip sway
            Vector3 vHipSway = transform.right * fHipSway * m_fHipSwayAmount;
            m_hip.position = new Vector3(vFeetCenter.x, m_hip.position.y, vFeetCenter.z) + vHipSway;

            // update legs
            foreach (Leg leg in m_legs)
            {
                leg.UpdateLeg();
            }
        }
    }
}