using UnityEngine;
using UnityEngine.Splines;

public class CourseManager : MonoBehaviour
{
    public CarSplineController carController;
    public SplineContainer[] courses; // 코스 배열 (Inspector에서 등록)

    private int currentCourseIndex = -1; // 현재 선택된 코스 인덱스
    private bool isCourseSelected = false; // 코스가 선택되었는지 여부

    void Update()
    {
        // 코스 선택
        if (Input.GetKeyDown(KeyCode.Alpha1))
            SelectCourse(0);
        if (Input.GetKeyDown(KeyCode.Alpha2))
            SelectCourse(1);
        if (Input.GetKeyDown(KeyCode.Alpha3))
            SelectCourse(2);
        if (Input.GetKeyDown(KeyCode.Alpha4))
            SelectCourse(3);

        // 스페이스바를 눌러 시작
        if (isCourseSelected && Input.GetKeyDown(KeyCode.Space))
        {
            carController.StartFollowingSpline(); // 코스 시작
            Debug.Log($"Started course {currentCourseIndex + 1}");
        }
    }

    void SelectCourse(int index)
    {
        if (index < 0 || index >= courses.Length) return;

        currentCourseIndex = index;
        carController.SetSpline(courses[index]);
        isCourseSelected = true;

        Debug.Log($"Course {index + 1} selected. Press Space to start.");
    }
}

