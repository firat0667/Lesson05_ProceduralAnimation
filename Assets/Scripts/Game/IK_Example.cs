using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Game
{
    public class IK_Example : MonoBehaviour
    {
        [System.Serializable]
        public class Bone
        {
            public float    m_fLength;
            public float    m_fAngle;
            public float    m_fThickness;

            #region Properties

            #endregion

            public Vector2 GetForward(float fParentAngle)
            {
                float fTotalAngle = fParentAngle + m_fAngle;
                return new Vector2(Mathf.Cos(fTotalAngle), Mathf.Sin(fTotalAngle));
            }
        }

        [SerializeField]
        public Bone[] m_bones = new Bone[]
        {
            new Bone{ m_fLength = 1.2f, m_fAngle = -0.2f, m_fThickness = 0.3f },
            new Bone{ m_fLength = 1.5f, m_fAngle = 0.3f, m_fThickness = 0.25f },
        };
    }
}