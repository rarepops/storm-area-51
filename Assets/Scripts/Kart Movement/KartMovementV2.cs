using KartGame.KartSystemsV2;
using UnityEngine;
using UnityEngine.SceneManagement;

public class KartMovementV2 : MonoBehaviour, IKartInfoV2
{
    public bool IsDisabled;
    public Rigidbody rb;
    public AudioSource AlienPickedUp;

    float m_Acceleration;
    float m_Steering;
    float m_CurrentSteering;

    [Header("Wheel Models")]
    public GameObject WFR;
    public GameObject WFL;
    public GameObject WBR;
    public GameObject WBL;

    [Header("Wheel Colliders")]
    public WheelCollider WCFR;
    public WheelCollider WCFL;
    public WheelCollider WCBR;
    public WheelCollider WCBL;

    public float m_SteeringSpeed = 1;
    public float m_MaxSteeringAngle = 35;
    public float m_TopSpeed = 10;
    public float TopSpeed => m_TopSpeed;

    public Vector3 Position
    {
        get
        {
            return transform.position;
        }
    }

    public Quaternion Rotation
    {
        get
        {
            return transform.rotation;
        }
    }

    public Vector3 Velocity
    {
        get
        {
            return rb.velocity;
        }
    }

    public Vector3 Movement
    {
        get
        {
            throw new System.NotImplementedException();
        }
    }

    public float LocalSpeed
    {
        get
        {
            return Vector3.Dot(transform.forward, rb.velocity);
        }
    }

    public bool IsGrounded
    {
        get
        {
            return true;
        }
    }

    public float Acceleration
    {
        get
        {
            return m_Acceleration;
        }

        set
        {
            m_Acceleration = value;
        }
    }

    public float Steering
    {
        get
        {
            return m_Steering;
        }

        set
        {
            m_Steering = value;
        }
    }

    AudioSource Engine;

    void Start()
    {
        Engine = GetComponent<AudioSource>();
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (IsDisabled)
            return;
        UpdateSteeringAndAcceleration();
        m_CurrentSteering = Mathf.MoveTowards(m_CurrentSteering, m_Steering * m_MaxSteeringAngle, m_SteeringSpeed * Time.deltaTime);

        WCFR.steerAngle = m_CurrentSteering;
        WCFL.steerAngle = m_CurrentSteering;

        WFR.transform.localEulerAngles = new Vector3(0, m_CurrentSteering, 0);
        WFL.transform.localEulerAngles = new Vector3(0, m_CurrentSteering, 0);
        WCBR.motorTorque = m_Acceleration * 350;
        WCBL.motorTorque = m_Acceleration * 350;
        WCFR.motorTorque = m_Acceleration * 450;
        WCFL.motorTorque = m_Acceleration * 450;

        var boosting = false;
        if (Input.GetKey(KeyCode.LeftShift) && Acceleration == 1)
        {
            boosting = true;
            WCBR.motorTorque = m_Acceleration * 450;
            WCBL.motorTorque = m_Acceleration * 450;
            WCFR.motorTorque = m_Acceleration * 650;
            WCFL.motorTorque = m_Acceleration * 650;
        }

        if (Input.GetKey(KeyCode.Space))
        {
            WCBL.motorTorque = 0;
            WCBR.motorTorque = 0;
            WCFL.motorTorque = 0;
            WCFR.motorTorque = 0;

            WCBL.brakeTorque = 500;
            WCBR.brakeTorque = 500;
            WCFL.brakeTorque = 200;
            WCFR.brakeTorque = 200;
        }
        else
        {
            WCBL.brakeTorque = 0;
            WCBR.brakeTorque = 0;
            WCFL.brakeTorque = 0;
            WCFR.brakeTorque = 0;
        }

        rb.AddForce(Vector3.up * 160 * rb.velocity.magnitude);


        if (transform.position.y < -50)
        {
            SceneManager.LoadScene("EndGame");
        }

        Engine.pitch = 1.25f + (Mathf.Abs(m_Acceleration) / 2f * (rb.velocity.magnitude / TopSpeed))*(boosting?1.25f:1f);
    }


    void UpdateSteeringAndAcceleration()
    {
        Steering = 0;
        if (Input.GetKey(KeyCode.A))
        {
            Steering = -1;
        }
        if (Input.GetKey(KeyCode.D))
        {
            Steering = Steering == -1 ? 0 : 1;
        }

        Acceleration = 0;
        if (Input.GetKey(KeyCode.W))
        {
            Acceleration = 1;
        }
        if (Input.GetKey(KeyCode.S))
        {
            Acceleration = Acceleration == 1 ? 0 : -1;
        }
    }
}
