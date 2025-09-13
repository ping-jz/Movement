using System;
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

    Vector3 focusPoint;


    void Awake()
    {
        UpdateFoucesPoint();
    }

    void Update()
    {
        UpdateFoucesPoint();
        Vector3 lookDirection = Vector3.forward;
        transform.localPosition = focusPoint - lookDirection * distance + Vector3.up * 4;
    }

    void UpdateFoucesPoint()
    {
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



}