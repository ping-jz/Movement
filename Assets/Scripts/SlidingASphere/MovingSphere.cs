using UnityEngine;

// 这个教程好啊，又帮我解惑了
// [link] https://catlikecoding.com/unity/tutorials/movement/sliding-a-sphere/#3.4
public class MovingSphere : MonoBehaviour
{
    //最大速度
    [SerializeField, Range(0f, 100f)]
    float maxSpeed = 10f;
    //最大加速度
    [SerializeField, Range(0f, 100f)]
    float maxAcceleration = 10f;
    [SerializeField, Range(0f, 1f)]
    float bounciness = 0.5f;
    Rect allowedArea = new Rect(-4.5f, -4.5f, 9f, 9f);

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
        Vector3 newPosition = transform.localPosition + displacement;
        if (newPosition.x < allowedArea.xMin)
        {
            newPosition.x = allowedArea.xMin;
            velocity.x = -velocity.x * bounciness;
        }
        else if (newPosition.x > allowedArea.xMax)
        {
            newPosition.x = allowedArea.xMax;
            velocity.x = -velocity.x * bounciness;
        }

        if (newPosition.z < allowedArea.yMin)
        {
            newPosition.z = allowedArea.yMin;
            velocity.z = -velocity.z * bounciness;
        }
        else if (newPosition.z > allowedArea.yMax)
        {
            newPosition.z = allowedArea.yMax;
            velocity.z = -velocity.z * bounciness;
        }
        transform.localPosition = newPosition;
    }
}
