using UnityEngine;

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

        //当前速度和方向
        Vector3 velocity, desiredVelocity;
        bool desiredJump, onGround;
        Rigidbody body;
        int jumpPhase;


        void Awake()
        {
            body = GetComponent<Rigidbody>();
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
            //假设加速为每秒X米
            float acceleration = onGround ? maxAcceleration : maxAirAcceleration;
            float maxSpeedChange = acceleration * Time.deltaTime;
            //t:流逝的事件 a:加速度 Pn:当前位置 Pn+1:新的位置
            //计算移动速度，公式为：Pn+1=Pn+at
            velocity.x = Mathf.MoveTowards(velocity.x, desiredVelocity.x, maxSpeedChange);
            velocity.z = Mathf.MoveTowards(velocity.z, desiredVelocity.z, maxSpeedChange);
            if (desiredJump)
            {
                desiredJump = false;
                Jump();
            }

            body.linearVelocity = velocity;
            onGround = false;
        }

        void UpdateState()
        {
            velocity = body.linearVelocity;
            if (onGround)
            {
                jumpPhase = 0;
            }
        }

        /// <summary>
        ///  https://catlikecoding.com/unity/tutorials/movement/physics/#2.2
        /// </summary>
        void Jump()
        {
            if (onGround || jumpPhase < maxAirJumps)
            {
                float jumpSpeed = Mathf.Sqrt(-2f * Physics.gravity.y * jumpHeight);
                if (velocity.y > 0f)
                {
                    jumpSpeed = Mathf.Max(jumpSpeed - velocity.y, 0f);
                }
                velocity.y += jumpSpeed;
                jumpPhase += 1;
            }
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
                onGround |= normal.y >= 0.9f;
            }
        }
    }



}
