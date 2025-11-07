using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Game
{
    public class Leg : MonoBehaviour
    {
        [SerializeField]
        public Transform[]      m_bones;

        [SerializeField]
        public Vector3[]        m_boneOffsets = new Vector3[3];

        [SerializeField, Range(0.5f, 6.0f)]
        public float            m_fStepTrigger = 2.0f;

        [SerializeField, Range(0.1f, 2.0f)]
        public float            m_fStepTime = 0.5f;

        [SerializeField, Range(0.1f, 2.0f)]
        public float            m_fStepHeight = 2.0f;

        [SerializeField, Range(0.1f, 2.0f)]
        public float            m_fGroundOffset = 0.5f;
        private Vector3         m_vGroundPosition;
        private bool            m_bIsStepping = false;
        private List<Leg>       m_otherLegs = new List<Leg>();

        #region Properties

        public Pose TargetPose { get; set; }

        public Vector3 Pole { get; set; }

        public Mech Mech => GetComponentInParent<Mech>();       // TODO: Cache

        public Transform Hip => m_bones[0].parent;

        public Pose GroundPose
        {
            get
            {
                Transform t = Mech.transform;
                return new Pose(t.TransformPoint(GetGroundPosition()), t.rotation);
            }
        }

        public bool IsValid => m_bones != null && m_bones.Length == 3 && m_bones[0] != null && m_bones[1] != null && m_bones[2] != null;

        public bool IsStepping => m_bIsStepping;

        public float LiftAmount { get; private set; }

        public bool IsRight => transform.name.EndsWith("_R");

        #endregion

        private void OnEnable()
        {
            if (IsValid)
            {
                TargetPose = new Pose(m_bones[2].position, m_bones[2].rotation);
                Vector3 vToUpperLeg = (m_bones[0].position - Hip.position).normalized;

                // calculate leg's ground position
                vToUpperLeg.y = 0.0f;
                m_vGroundPosition = Mech.transform.position + vToUpperLeg.normalized * 1.2f;
                m_vGroundPosition.y = m_fGroundOffset;

                // get list of other legs
                m_otherLegs = new List<Leg>(Hip.GetComponentsInChildren<Leg>());
                m_otherLegs.Remove(this);

                StartCoroutine(StepLogic());
            }
        }

        public void UpdateLeg()
        {
            if (!IsValid)
            {
                return;
            }

            // update pole
            Vector3 vToUpperLeg = (m_bones[0].position - Hip.position).normalized;
            Pole = Hip.position + Hip.forward * 3.0f + vToUpperLeg * 1.5f + Vector3.down * 1.5f;

            // Do 2 Bone IK
            Math.InverseKinematics.TwoBoneIK(m_bones, m_boneOffsets, TargetPose.position, Pole);

            // set foot rotation
            m_bones[2].rotation = TargetPose.rotation * Quaternion.Euler(m_boneOffsets[2]);

            // got foot?
            Foot foot = GetComponentInChildren<Foot>();
            foot?.UpdateFoot();
        }


        private Vector3 GetGroundPosition()
        {
            Vector3 forwardOffset = m_bones[2].forward * 2f;   
            Vector3 heightOffset = Vector3.up * 0.1f;            
            Vector3 start = m_bones[2].position + forwardOffset + heightOffset;

            if (Physics.Raycast(start, Vector3.down, out RaycastHit hit, 5f, LayerMask.GetMask("Ground")))
            {
                Vector3 targetPos = hit.point + Vector3.up * m_fGroundOffset;

                m_vGroundPosition = targetPos;

                Debug.DrawLine(start, hit.point, Color.green);
                return m_vGroundPosition;
            }

            Debug.DrawRay(start, Vector3.down * 5f, Color.red);
            return m_vGroundPosition; 
        }



        private bool ShouldStep()
        {            
            // larger than step trigger, or big enough angle difference?
            float fDistance = Vector3.Distance(TargetPose.position, GroundPose.position);
            float fAngleDifference = Quaternion.Angle(TargetPose.rotation, GroundPose.rotation);
            if (fDistance < m_fStepTrigger &&
                fAngleDifference < 20.0f)
            {
                return false;
            }

            // is another leg currently stepping?
            int iOtherSteppingLegCount = 0;
            foreach (Leg leg in m_otherLegs)
            {
                if (leg.IsStepping)
                {
                    iOtherSteppingLegCount++;
                }
            }

            if (iOtherSteppingLegCount > 0)         // biped
            //if (iOtherSteppingLegCount > 1)       // Quadraped
            //if (iOtherSteppingLegCount > 2)       // Spider
            {
                return false;
            }

            // yup!
            return true;
        }

        IEnumerator StepLogic()
        {
            while (true)
            {
                // should we perform a step?
                if (ShouldStep())
                {
                    // Do step!
                    yield return DoStep(TargetPose, GroundPose);
                }                    

                yield return null;
            }
        }

        IEnumerator DoStep(Pose source, Pose target)
        {
            AnimationCurve liftCurve = new AnimationCurve(new Keyframe[]
            {
                    new Keyframe(0.0f, 0.0f),
                    new Keyframe(0.5f, 1.0f),
                    new Keyframe(1.0f, 0.0f),
            });

            m_bIsStepping = true;

            // move TargetPose from source to target
            float fStepSpeed = 1.0f / m_fStepTime;
            for (float f = 0.0f; f < 1.0f; f += Time.deltaTime * fStepSpeed)
            {
                LiftAmount = liftCurve.Evaluate(f);
                Vector3 vLift = Vector3.up * LiftAmount;

                TargetPose = new Pose(Vector3.Lerp(source.position, target.position, f) + vLift,
                                      Quaternion.Slerp(source.rotation, target.rotation, f));
                yield return null;
            }

            m_bIsStepping = false;
            LiftAmount = 0.0f;
        }
    }
}