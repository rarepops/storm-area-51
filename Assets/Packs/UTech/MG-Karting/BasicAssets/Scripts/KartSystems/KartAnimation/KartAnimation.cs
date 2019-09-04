using KartGame.KartSystemsV2;
using System;
using UnityEngine;
using Object = UnityEngine.Object;

namespace KartGame.KartSystems
{
    /// <summary>
    /// This class handles all the canned and procedural animation for the kart, giving it a more pleasing appearance.
    /// </summary>
    [DefaultExecutionOrder(100)]
    public class KartAnimation : MonoBehaviour
    {
        [Tooltip("A reference to the animator of the humanoid character driving the kart.")]
        public Animator playerAnimator;
        [Tooltip("A reference to a script that provides information about the kart's movement, usually the KartMovmeent script.  This must implement IKartInfo.")]
        [RequireInterface(typeof(IKartInfo))]
        public Object kartMovement;

        [Space]
        [Tooltip("The damping for the appearance of steering compared to the input.  The higher the number the less damping.")]
        public float steeringAnimationDamping = 10f;

        [Space]
        [Tooltip("A reference to the transform that represents the steering wheel.")]
        public Transform steeringWheel;
        [Tooltip("The maximum angle in degrees that the steering wheel can be turned away from its default position, when the Steering input is either 1 or -1.")]
        public float maxSteeringWheelAngle = 90f;
        [Tooltip("The axis, local to the steering wheel, around which the steering wheel should turn when steering.")]
        public Vector3 steeringWheelRotationAxis;

        [Space]
        [Tooltip("The radius of the front wheels of the kart.  Used to calculate how far the front wheels need to turn given the speed of the kart.")]
        public float frontWheelRadius;
        [Tooltip("The radius of the rear wheels of the kart.  Used to calculate how far the rear wheels need to turn given the speed of the kart.")]
        public float rearWheelRadius;
        [Tooltip("The maximum angle in degrees that the front wheels can be turned away from their default positions, when the Steering input is either 1 or -1.")]
        public float maxSteeringAngle;

        KartMovementV2 m_Input;
        IKartInfoV2 m_KartMovement;
        Quaternion m_DefaultSteeringWheelLocalRotation;
        Vector3 m_NormalizedSteeringWheelRotationAxis;
        float m_InverseFrontWheelRadius;
        float m_InverseRearWheelRadius;
        float m_SmoothedSteeringInput;

        static readonly int k_HashSteering = Animator.StringToHash("Steering");
        static readonly int k_HashGrounded = Animator.StringToHash("Grounded");

        void Start()
        {
            m_KartMovement = kartMovement as IKartInfoV2;

            m_Input = GetComponent<KartMovementV2>();
            m_DefaultSteeringWheelLocalRotation = steeringWheel.localRotation;
            m_NormalizedSteeringWheelRotationAxis = steeringWheelRotationAxis.normalized;
            m_InverseFrontWheelRadius = 1f / frontWheelRadius;
            m_InverseRearWheelRadius = 1f / rearWheelRadius;
        }

        void FixedUpdate()
        {
            try
            {
                m_SmoothedSteeringInput = Mathf.MoveTowards(m_SmoothedSteeringInput, m_Input.Steering * 90, steeringAnimationDamping * Time.deltaTime);
                playerAnimator.SetFloat(k_HashSteering, m_SmoothedSteeringInput);
                playerAnimator.SetBool(k_HashGrounded, m_KartMovement.IsGrounded);
            }
            catch (Exception e)
            {

            }
        }

        void LateUpdate()
        {
            SteeringWheelRotation();
        }

        void SteeringWheelRotation()
        {
            Vector3 axisRotation = maxSteeringWheelAngle * m_SmoothedSteeringInput * m_NormalizedSteeringWheelRotationAxis;
            steeringWheel.localRotation = m_DefaultSteeringWheelLocalRotation * Quaternion.Euler(axisRotation);
        }

        void RotateWheels()
        {
            float speed = m_KartMovement.LocalSpeed;
            float rotationAngle = speed * Time.deltaTime * m_InverseFrontWheelRadius * Mathf.Rad2Deg;

            rotationAngle = speed * Time.deltaTime * m_InverseRearWheelRadius * Mathf.Rad2Deg;
            
            rotationAngle = m_SmoothedSteeringInput * maxSteeringAngle;
        }
    }
}