using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Collections;

public class KickSystem : MonoBehaviour
{
    [Header("Cấu hình sút")]
    public float kickDistance = 2.0f;
    public float kickForce = 35f;
    public GameObject kickButton;

    [Header("Kết nối Camera")]
    public CameraFollow camScript; // Kéo Main Camera

    private GameObject[] allBalls;
    private GameObject currentBall;

    void Start()
    {
        // Khai báo sự kiện cho nút bấm
        if (kickButton != null)
        {
            Button btn = kickButton.GetComponent<Button>();
            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(KickBall);
        }
    }

    void Update()
    {
        // Luôn cập nhật danh sách bóng
        allBalls = GameObject.FindGameObjectsWithTag("Ball");

        // Tìm quả bóng gần Player nhất để hiện nút sút
        FindClosestBall();

        if (currentBall == null || kickButton == null)
        {
            if (kickButton != null) kickButton.SetActive(false);
            return;
        }

        // Hiện nút sút nếu Player ở gần quả bóng đó
        float distance = Vector3.Distance(transform.position, currentBall.transform.position);
        kickButton.SetActive(distance <= kickDistance);
    }

    void FindClosestBall()
    {
        float closestDistance = Mathf.Infinity;
        currentBall = null;

        foreach (GameObject ball in allBalls)
        {
            float dist = Vector3.Distance(transform.position, ball.transform.position);
            if (dist < closestDistance)
            {
                closestDistance = dist;
                currentBall = ball;
            }
        }
    }
    public void KickBall()
    {
        if (currentBall == null) return;

        ExecuteKick(currentBall);
    }
    public void AutoKickBall()
    {
        allBalls = GameObject.FindGameObjectsWithTag("Ball");
        if (allBalls.Length == 0) return;

        GameObject furthestBall = null;
        float maxDistance = -1f;

        foreach (GameObject ball in allBalls)
        {
            float dist = Vector3.Distance(transform.position, ball.transform.position);
            if (dist > maxDistance)
            {
                maxDistance = dist;
                furthestBall = ball;
            }
        }

        if (furthestBall != null)
        {
            ExecuteKick(furthestBall);
        }
    }

    // Hàm thực hiện lực sút và điều khiển Camera
    private void ExecuteKick(GameObject ball)
    {
        GameObject closestGoal = FindClosestGoal(ball.transform.position);

        if (closestGoal != null)
        {
            Rigidbody ballRb = ball.GetComponent<Rigidbody>();
            if (ballRb != null)
            {
                ballRb.isKinematic = false;

                // Tính hướng và sút
                Vector3 direction = (closestGoal.transform.position - ball.transform.position).normalized;
                direction.y += 0.2f;
                ballRb.linearVelocity = direction * kickForce;

                // ĐIỀU KHIỂN CAMERA: Đi theo bóng trong 2 giây rồi quay lại
                if (camScript != null)
                {
                    camScript.ChangeTarget(ball.transform, 2f);
                }
            }
        }
    }

    // Tìm Goal gần quả bóng nhất
    GameObject FindClosestGoal(Vector3 fromPosition)
    {
        GameObject[] goals = GameObject.FindGameObjectsWithTag("goal");
        GameObject closest = null;
        float minDistance = Mathf.Infinity;

        foreach (GameObject goal in goals)
        {
            float distance = Vector3.Distance(fromPosition, goal.transform.position);
            if (distance < minDistance)
            {
                minDistance = distance;
                closest = goal;
            }
        }
        return closest;
    }
}