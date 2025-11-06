using UnityEngine;

namespace Game
{
    public class Mech : MonoBehaviour
    {
        [SerializeField, Range(1.0f, 20.0f)]
        public float m_fMoveSpeed = 8.0f;

        [SerializeField, Range(0.5f, 5.0f)]
        public float m_fRotationSpeed = 1.0f;

        [SerializeField, Range(0.0f, 1.0f)]
        public float m_fHipSwayAmount = 1.0f;

        [SerializeField] private Transform m_hip;

        private Leg[] m_legs;

        // target position and rotation for the mech
        public Pose MoveTarget { get;  set; }

        private void OnEnable()
        {
            MoveTarget = new Pose(transform.position, transform.rotation);
            m_legs = GetComponentsInChildren<Leg>();
        }

        private void Update()
        {
            HandleInput(); 
            MoveAndRotate();
            UpdateHipAndLegs();
        }

        private void HandleInput()
        {
            float h = Input.GetAxis("Horizontal");
            float v = Input.GetAxis("Vertical");
            Vector3 input = new Vector3(h, 0, v).normalized;

            if (input.sqrMagnitude > 0.01f)
            {
                // calculate movement direction in world space
                Vector3 moveDir = transform.TransformDirection(input);
                MoveTarget = new Pose(
                    transform.position + moveDir * Time.deltaTime * m_fMoveSpeed,
                    Quaternion.LookRotation(moveDir)
                );
            }
        }

        private void MoveAndRotate()
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                MoveTarget.position,
                Time.deltaTime * m_fMoveSpeed
            );

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                MoveTarget.rotation,
                Time.deltaTime * m_fRotationSpeed
            );
        }

        private void UpdateHipAndLegs()
        {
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
            Vector3 vHipSway = transform.right * fHipSway * m_fHipSwayAmount;

            m_hip.position = new Vector3(vFeetCenter.x, m_hip.position.y, vFeetCenter.z) + vHipSway;

            // update legs
            foreach (Leg leg in m_legs)
                leg.UpdateLeg();
        }
    }
}
