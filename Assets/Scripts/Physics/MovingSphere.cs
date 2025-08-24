using UnityEngine;
using UnityEngine.ProBuilder.Shapes;

namespace MovementPhysics
{
    [RequireComponent(typeof(Rigidbody))]
    public class MovingSphere : MonoBehaviour
    {
        //最大速度
        [SerializeField, Range(0f, 100f)]
        float maxSpeed = 10f;
        //最大加速度
        [SerializeField, Range(0f, 100f)]
        float maxAcceleration = 10f, maxAirAcceleration = 1f;
        [SerializeField, Range(0f, 10f)]
        float jumpHeight = 2f;
        [SerializeField, Range(0, 5)]
        int maxAirJumps = 2;
        [SerializeField, Range(0f, 90f)]
        float maxGroundAngle = 25f;

        float minGroundDotProduct;

        //当前速度和方向
        Vector3 velocity, desiredVelocity;
        Vector3 contactNormal;
        bool desiredJump;
        Rigidbody body;
        int jumpPhase;
        int groundContactCount;

        bool OnGround => groundContactCount > 0;

        void OnValidate()
        {
            minGroundDotProduct = Mathf.Cos(maxGroundAngle * Mathf.Deg2Rad);
        }

        void Awake()
        {
            body = GetComponent<Rigidbody>();
            OnValidate();
        }

        void Update()
        {
            Vector2 playerInput;
            playerInput.x = Input.GetAxis("Horizontal");
            playerInput.y = Input.GetAxis("Vertical");
            playerInput = Vector2.ClampMagnitude(playerInput, 1f);
            //假设移动速度为每秒X米
            desiredVelocity = new Vector3(playerInput.x, 0f, playerInput.y) * maxSpeed;

            desiredJump |= Input.GetButtonDown("Jump");
        }

        void FixedUpdate()
        {
            UpdateState();
            AdjustVelocity();

            // GetComponent<Renderer>().material.SetColor(
            //     "_BaseColor", Color.white * (groundContactCount * 0.25f)
            // );

            if (desiredJump)
            {
                desiredJump = false;
                Jump();
            }
            body.linearVelocity = velocity;
            ClearState();
        }

        void UpdateState()
        {
            velocity = body.linearVelocity;
            if (OnGround)
            {
                jumpPhase = 0;
                if (groundContactCount > 1)
                {
                    contactNormal.Normalize();
                }
            }
            else
            {
                contactNormal = Vector3.up;
            }
        }

        /// <summary>
        ///  https://catlikecoding.com/unity/tutorials/movement/physics/#2.2
        /// </summary>
        void Jump()
        {
            if (OnGround || jumpPhase < maxAirJumps)
            {
                float jumpSpeed = Mathf.Sqrt(-2f * Physics.gravity.y * jumpHeight);
                float alignendSpped = Vector3.Dot(velocity, contactNormal);
                if (alignendSpped > 0f)
                {
                    jumpSpeed = Mathf.Max(jumpSpeed - alignendSpped, 0f);
                }
                velocity += contactNormal * jumpSpeed;
                jumpPhase += 1;
            }
        }

        Vector3 ProjectOnContactPlane(Vector3 vector)
        {
            return vector - contactNormal * Vector3.Dot(vector, contactNormal);
        }

        void AdjustVelocity()
        {
            Vector3 xAxis = ProjectOnContactPlane(Vector3.right).normalized;
            Vector3 zAxis = ProjectOnContactPlane(Vector3.forward).normalized;

            float currentX = Vector3.Dot(velocity, xAxis);
            float currentZ = Vector3.Dot(velocity, zAxis);

            //假设加速为每秒X米
            float acceleration = OnGround ? maxAcceleration : maxAirAcceleration;
            float maxSpeedChange = acceleration * Time.deltaTime;

            float newX = Mathf.MoveTowards(currentX, desiredVelocity.x, maxSpeedChange);
            float newZ = Mathf.MoveTowards(currentZ, desiredVelocity.z, maxSpeedChange);

            velocity += xAxis * (newX - currentX) + zAxis * (newZ - currentZ);
        }

        void ClearState()
        {
            groundContactCount = 0;
            contactNormal = Vector3.zero;
        }

        void OnCollisionEnter(Collision collision)
        {
            EvaluateCollision(collision);
        }

        void OnCollisionStay(Collision collision)
        {
            EvaluateCollision(collision);
        }

        void EvaluateCollision(Collision collision)
        {
            foreach (ContactPoint point in collision.contacts)
            {
                Vector3 normal = point.normal;
                if (normal.y >= minGroundDotProduct)
                {
                    groundContactCount += 1;
                    contactNormal += normal;
                }
            }
        }
    }



}
