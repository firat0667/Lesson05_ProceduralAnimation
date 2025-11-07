using UnityEngine;

namespace Game
{
    public class Mech : MonoBehaviour
    {
        [SerializeField, Range(1.0f, 20.0f)] private float m_fMoveSpeed = 8.0f;
        [SerializeField, Range(0.5f, 5.0f)] private float m_fRotationSpeed = 1.0f;
        [SerializeField, Range(0.0f, 1.0f)] private float m_fHipSwayAmount = 1.0f;
        [SerializeField] private Transform m_hip;

        private float _hipYVelocity = 0f;
        private Leg[] m_legs;
        private float m_hipBaseHeight = 0.2f;

        private Vector3 _inputDir = Vector3.zero;
        public Pose MoveTarget { get;  set; }

        private void OnEnable()
        {
            MoveTarget = new Pose(transform.position, transform.rotation);
            m_legs = GetComponentsInChildren<Leg>();

            // Base height'i otomatik al
            foreach (var leg in m_legs)
            {
                if (leg.IsValid)
                {
                    float legLength = Vector3.Distance(leg.m_bones[0].position, leg.m_bones[2].position);
                    m_hipBaseHeight = legLength * 0.9f;
                    Debug.Log($"[IK] Hip base height = {m_hipBaseHeight}");
                    break;
                }
            }
        }

        private void Update()
        {
            HandleInput();
            MoveAndRotate();
            UpdateHipAndLegs();
        }

        private void HandleInput()
        {
            float h = Input.GetAxisRaw("Horizontal");
            float v = Input.GetAxisRaw("Vertical");

            // küçük jitterleri sıfırla
            if (Mathf.Abs(h) < 0.05f) h = 0;
            if (Mathf.Abs(v) < 0.05f) v = 0;

            _inputDir = new Vector3(h, 0, v);

            if (_inputDir.sqrMagnitude > 0.01f)
            {
                _inputDir.Normalize();
                Vector3 moveDir = transform.TransformDirection(_inputDir);

                MoveTarget = new Pose(
                    transform.position + moveDir * (m_fMoveSpeed * Time.deltaTime),
                    Quaternion.LookRotation(moveDir)
                );
            }
            // ❌ else kısmını kaldır — yoksa her frame pozisyonu sıfırlar ve kayma yapar
        }

        private void MoveAndRotate()
        {
            // Input yoksa dur
            if (_inputDir == Vector3.zero) return;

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
            float averageFootY = 0f;
            float fHipSway = 0f;
            float liftY = 0f;

            foreach (Leg leg in m_legs)
            {
                vFeetCenter += leg.TargetPose.position;
                averageFootY += leg.TargetPose.position.y;

                if (leg.IsStepping)
                {
                    liftY = Mathf.Max(liftY, leg.LiftAmount * leg.m_fStepHeight);
                    fHipSway = leg.LiftAmount * (leg.IsRight ? 1.0f : -1.0f);
                }
            }

            vFeetCenter /= m_legs.Length;
            averageFootY /= m_legs.Length;

            // 🔹 hip yüksekliğini sabitle, sarkmayı önle
            float targetHipY = averageFootY + liftY * 0.3f + m_hipBaseHeight;
            float smoothedHipY = Mathf.SmoothDamp(m_hip.position.y, targetHipY, ref _hipYVelocity, 0.1f);

            // 🔹 yan salınım
            Vector3 vHipSway = transform.right * fHipSway * m_fHipSwayAmount;

            // 🔹 nihai hip pozisyonu
            m_hip.position = new Vector3(vFeetCenter.x, smoothedHipY, vFeetCenter.z) + vHipSway;

            // 🔹 zemin eğimine göre düzleştir
            Vector3 avgNormal = Vector3.zero;
            foreach (Leg leg in m_legs)
                avgNormal += leg.GroundPose.rotation * Vector3.up;

            avgNormal.Normalize();
            m_hip.up = Vector3.Lerp(m_hip.up, avgNormal, Time.deltaTime * 5f);

            // 🔹 bacakları güncelle
            foreach (Leg leg in m_legs)
                leg.UpdateLeg();
        }
    }
}
