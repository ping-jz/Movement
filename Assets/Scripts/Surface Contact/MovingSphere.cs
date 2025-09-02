using UnityEngine;

// https://catlikecoding.com/unity/tutorials/movement/surface-contact/
//这一章节目的之一：如何贴合地面
namespace SurfaceContact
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
        float maxGroundAngle = 25f, maxStairsAngle = 50f;
        [SerializeField, Range(0f, 100f)]
        float maxSnapSpeed = 100f;
        [SerializeField, Min(0f)]
        float probeDistance = 1f;
        [SerializeField]
        LayerMask probeMask = -1, stairsMask = -1;

        float minGroundDotProduct, minStairDotProduct;

        //当前速度和方向
        Vector3 velocity, desiredVelocity;
        Vector3 contactNormal;
        bool desiredJump;
        Rigidbody body;
        int jumpPhase;
        int groundContactCount;
        int stepsSinceLastGrounded;
        int stepsSinceeLastJump;

        bool OnGround => groundContactCount > 0;

        void OnValidate()
        {
            minGroundDotProduct = Mathf.Cos(maxGroundAngle * Mathf.Deg2Rad);
            minStairDotProduct = Mathf.Cos(maxStairsAngle * Mathf.Deg2Rad);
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

            GetComponent<Renderer>().material.SetColor(
                "_BaseColor", OnGround ? Color.black : Color.white
            );
        }

        //物理更新是有延迟的，可能球体已经悬空，而我们还使用球体在地面的数据
        //执行顺序(OnGround更新， Update执行，FixedUpdate执行)
        void FixedUpdate()
        {
            UpdateState();
            AdjustVelocity();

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
            stepsSinceLastGrounded += 1;
            stepsSinceeLastJump += 1;
            velocity = body.linearVelocity;
            if (OnGround || SnapToGround())
            {
                stepsSinceLastGrounded = 0;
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

        bool SnapToGround()
        {
            // we should only try to snap once directly after we lost contact. 
            // Thus when the amount of steps is greater than one we should abort.
            if (stepsSinceLastGrounded > 1 || stepsSinceeLastJump < 3)
            {
                return false;
            }

            float speed = velocity.magnitude;
            if (speed > maxSnapSpeed)
            {
                return false;
            }

            if (!Physics.Raycast(body.position, Vector3.down, out RaycastHit hit, probeDistance, probeMask))
            {
                return false;
            }

            if (hit.normal.y < GetMinDot(hit.collider.gameObject.layer))
            {
                return false;
            }

            groundContactCount = 1;
            contactNormal = hit.normal;
            //这是哪部分物理或者数学知识，没理解其中深意
            //先用着来对其地面吧

            float dot = Vector3.Dot(velocity, hit.normal);
            if (dot > 0f)
            {
                velocity = (velocity - hit.normal * dot).normalized * speed;
            }
            return true;
        }

        /// <summary>
        ///  https://catlikecoding.com/unity/tutorials/movement/physics/#2.2
        /// </summary>
        void Jump()
        {
            if (OnGround || jumpPhase < maxAirJumps)
            {
                stepsSinceeLastJump = 0;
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

        float GetMinDot(int layer)
        {
            return (stairsMask & (1 << layer)) == 0 ? minGroundDotProduct : minStairDotProduct;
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
            float minDot = GetMinDot(collision.gameObject.layer);
            foreach (ContactPoint point in collision.contacts)
            {
                Vector3 normal = point.normal;
                if (normal.y >= minDot)
                {
                    groundContactCount += 1;
                    contactNormal += normal;
                }
            }
        }
    }



}
