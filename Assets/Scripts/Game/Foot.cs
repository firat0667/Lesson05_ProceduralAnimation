using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Game
{
    public class Foot : MonoBehaviour
    {
        [SerializeField]
        public AnimationCurve m_toeBend = new AnimationCurve();

        public void UpdateFoot()
        {
            // lift rotation
            float fHeightAboveGround = transform.position.y;
            float fLiftRotation = m_toeBend.Evaluate(fHeightAboveGround);

            // ground rotation
            Vector3 vFootForward = transform.forward;

            foreach (Transform toe in GetComponentsInChildren<Transform>())
            {
                if (toe.name.Contains("Toe"))
                {
                    bool bBackToe = toe.name.Contains("Back");
                    float fGroundDot = Mathf.Clamp01(Vector3.Dot(vFootForward, bBackToe ? Vector3.up : Vector3.down) * 1.6f);
                    float fGroundRotation = fGroundDot * Mathf.Clamp01(1.0f - fHeightAboveGround) * -30.0f;

                    Vector3 vRotation = toe.localEulerAngles;
                    vRotation.x = Mathf.Lerp(fLiftRotation, fGroundRotation, fGroundDot);
                    toe.localEulerAngles = vRotation;
                }
            }
        }
    }
}