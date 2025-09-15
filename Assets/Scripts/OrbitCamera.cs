using System;
using Unity.VisualScripting;
using UnityEngine;

[RequireComponent(typeof(Camera))]
public class OrbitCamera : MonoBehaviour
{
    [SerializeField]
    Transform focus;

    [SerializeField, Range(1f, 20f)]
    float distance = 5f;

    [SerializeField, Min(0f)]
    float focusRadius = 1f;
    [SerializeField, Range(0f, 1f)]
    float focusCentering = 0.5f;
    [SerializeField, Range(1f, 360f)]
    float rotationSpeed = 90f;
    [SerializeField, Range(-89f, 89f)]
    float minVerticalAngle = -30f, maxVerticalAngle = 60f;
    [SerializeField, Min(0f)]
    float alignDelay = 5f;
    [SerializeField, Range(0f, 90f)]
    float alignSmoothRange = 45f;

    Vector2 orbitAngles = new Vector2(45f, 0f);
    Vector3 focusPoint, previousFoucesPoint;
    float lastManualRotationTime;


    void Awake()
    {
        UpdateFoucesPoint();
        transform.localRotation = Quaternion.Euler(orbitAngles);
    }

    void OnValidate()
    {
        if (maxVerticalAngle < minVerticalAngle)
        {
            maxVerticalAngle = minVerticalAngle;
        }
        transform.localRotation = Quaternion.Euler(orbitAngles);
    }

    void LateUpdate()
    {
        UpdateFoucesPoint();
        Quaternion lookRotation;
        if (ManualRotation() || AutomaticRotation())
        {
            ConstrainAngls();
            lookRotation = Quaternion.Euler(orbitAngles);
        }
        else
        {
            lookRotation = transform.localRotation;
        }
        Vector3 lookDirection =  lookRotation * Vector3.forward;
        Vector3 lookPosition = focusPoint - lookDirection * distance + Vector3.up * 4;
        transform.SetPositionAndRotation(lookPosition, lookRotation);
    }

    void ConstrainAngls()
    {
        orbitAngles.x = Mathf.Clamp(orbitAngles.x, minVerticalAngle, maxVerticalAngle);

        if (orbitAngles.y < 0f)
        {
            orbitAngles.y += 360f;
        }
        else if (orbitAngles.y >= 360f)
        {
            orbitAngles.y -= 360f;
        }
    }

    bool ManualRotation()
    {
        // Vector2 input = new Vector2(
        //     Input.GetAxis("Vertical Camera"),
        //     Input.GetAxis("Horizontal Camera")
        // );
        // const float e = 0.001f;
        // if (input.x < -e || input.x > e || input.y < -e || input.y > e)
        // {
        //     orbitAngles += rotationSpeed * Time.unscaledDeltaTime * input;
        //     lastManualRotationTime = Time.unscaledTime;
        //     return true;
        // }
        return false;
    }

    bool AutomaticRotation()
    {
        if (Time.unscaledTime - lastManualRotationTime < alignDelay)
        {
            return false;
        }

        Vector2 movement = new Vector2(
            focusPoint.x - previousFoucesPoint.x,
            focusPoint.z - previousFoucesPoint.z
        );
        float movementDeltaSqr = movement.sqrMagnitude;
        if (movementDeltaSqr < 0.0001f)
        {
            return false;
        }

        float headingAngle = GetAngle(movement / Mathf.Sqrt(movementDeltaSqr));
        float deltaAbs = Mathf.Abs(Mathf.DeltaAngle(orbitAngles.y, headingAngle));
        float rotationChange = rotationSpeed * Mathf.Min(Time.unscaledDeltaTime, movementDeltaSqr);
        if (deltaAbs < alignSmoothRange)
        {
            rotationChange *= deltaAbs / alignSmoothRange;
        }
        else if (180f - deltaAbs < alignSmoothRange)
        {
            rotationChange *= (180f - deltaAbs) / alignSmoothRange;
        }
        orbitAngles.y = Mathf.MoveTowardsAngle(orbitAngles.y, headingAngle, rotationChange);
        return true;
    }

    void UpdateFoucesPoint()
    {
        previousFoucesPoint = focusPoint;
        Vector3 targetPoint = focus.position;
        if (focusRadius > 0)
        {
            float distance = Vector3.Distance(focusPoint, targetPoint);
            float t = 1f;
            if (distance > 0.01 && focusCentering > 0f)
            {
                t = Mathf.Pow(1f - focusCentering, Time.unscaledDeltaTime);
            }
            if (distance > focusRadius)
            {
                t = Mathf.Min(t, focusRadius / distance);
            }
            //为什么targetPoint移动到focusPoint,开始有点反直觉了。
            //哦，想到了。如果是 ，focusPoint相比旧值移动过大。
            //因UpdateFoucesPoint是每帧执行的，只要每帧间隔时间接趋近0并且targtPoint没发生大位移(位移差值大于focusRadius)。，那么focusRadius / distance趋近与1
            //数学表示就是。
            //f1=focusPoint
            //如果是f2=Vector3.Lerp(focusPoint，targetPoint, focusRadius / distance), f2-f1趋近于1
            //如果是f2=Vector3.Lerp(targetPoint, focusPoint，focusRadius / distance), f2-f1趋近于0
            focusPoint = Vector3.Lerp(targetPoint, focusPoint, t);
        }
        else
        {
            focusPoint = targetPoint;
        }

    }
    static float GetAngle(Vector2 direction)
    {
        float angle = Mathf.Acos(direction.y) * Mathf.Rad2Deg;
        return direction.x < 0f ? 360f - angle : angle;
    }


}