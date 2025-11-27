using UnityEngine;
using UnityEngine.Splines;

public class CarSplineController : MonoBehaviour
{
    public float speed = 5f;
    private SplineContainer currentSpline;
    private float t = 0f;
    private bool isMoving = false;

    public void SetSpline(SplineContainer spline)
    {
        currentSpline = spline;
        t = 0f; // 새 경로의 시작점부터 이동
        transform.position = spline.EvaluatePosition(0f);
        transform.rotation = Quaternion.LookRotation(spline.EvaluateTangent(0f));
    }

    public void StartFollowingSpline()
    {
        if (currentSpline == null) return;
        isMoving = true;
    }

    void Update()
    {
        if (!isMoving || currentSpline == null) return;

        t += Time.deltaTime * speed / currentSpline.CalculateLength();
        t = Mathf.Clamp01(t);

        Vector3 position = currentSpline.EvaluatePosition(t);
        Vector3 tangent = currentSpline.EvaluateTangent(t);

        transform.position = position;
        transform.rotation = Quaternion.LookRotation(tangent);

        // 코스 끝에 도달하면 정지
        if (t >= 1f)
        {
            isMoving = false;
            Debug.Log("Course finished.");
        }
    }
}

/*
     public SplineContainer currentSpline; // 현재 따라갈 spline
    public float speed = 7f; // 이동 속도

    private float t = 0f; // spline 상의 진행 비율 (0~1)

    void Update()
    {
        if (currentSpline == null) return;

        t += (speed / currentSpline.CalculateLength()) * Time.deltaTime;
        if (t > 1f) t = 0f; // 반복 주행 (원하면 제거 가능)

        Vector3 position = currentSpline.EvaluatePosition(t);
        Vector3 tangent = currentSpline.EvaluateTangent(t);

        transform.position = position;
        transform.rotation = Quaternion.LookRotation(tangent);
    }

    public void SetSpline(SplineContainer newSpline)
    {
        currentSpline = newSpline;
        t = 0f; // 새 경로의 시작점부터 이동
        transform.position = newSpline.EvaluatePosition(0f);
        transform.rotation = Quaternion.LookRotation(newSpline.EvaluateTangent(0f));
    }
 */