using UnityEngine;

public class MovingSphere : MonoBehaviour
{
    //最大速度
    [SerializeField, Range(0f, 100f)]
    float maxSpeed = 10f;
    //最大加速度
    [SerializeField, Range(0f, 100f)]
    float maxAcceleration = 10f;

    //当前速度和方向
    Vector3 velocity;

    void Update()
    {
        Vector2 playerInput;
        playerInput.x = Input.GetAxis("Horizontal");
        playerInput.y = Input.GetAxis("Vertical");
        //假设移动速度为每秒X米
        Vector3 desireVelocity = new Vector3(playerInput.x, 0f, playerInput.y) * maxSpeed;
        //假设加速为每秒X米
        float maxSpeedChange = maxAcceleration * Time.deltaTime;
        //t:流逝的事件 a:加速度 Pn:当前位置 Pn+1:新的位置
        //计算移动速度，公式为：Pn+1=Pn+at
        velocity.x = Mathf.MoveTowards(velocity.x, desireVelocity.x, maxSpeedChange);
        velocity.z = Mathf.MoveTowards(velocity.z, desireVelocity.z, maxSpeedChange);
        Vector3 displacement = velocity * Time.deltaTime;
        transform.localPosition += displacement;
    }
}
