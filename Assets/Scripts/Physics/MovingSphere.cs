using UnityEngine;

namespace Physics
{
    [RequireComponent(typeof(Rigidbody))]
    public class MovingSphere : MonoBehaviour
    {
        //最大速度
        [SerializeField, Range(0f, 100f)]
        float maxSpeed = 10f;
        //最大加速度
        [SerializeField, Range(0f, 100f)]
        float maxAcceleration = 10f;

        //当前速度和方向
        Vector3 velocity, desiredVelocity;

        Rigidbody body;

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
        }

        void FixedUpdate()
        {

            //假设加速为每秒X米
            float maxSpeedChange = maxAcceleration * Time.deltaTime;
            //t:流逝的事件 a:加速度 Pn:当前位置 Pn+1:新的位置
            //计算移动速度，公式为：Pn+1=Pn+at
            velocity = body.linearVelocity;
            velocity.x = Mathf.MoveTowards(velocity.x, desiredVelocity.x, maxSpeedChange);
            velocity.z = Mathf.MoveTowards(velocity.z, desiredVelocity.z, maxSpeedChange);
            body.linearVelocity = velocity;
        }
    }

}
