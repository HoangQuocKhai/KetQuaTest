using UnityEngine;
using System.Collections;

public class GoalDetector : MonoBehaviour
{
    public CameraFollow camFollow;
    public GameObject confettiPrefab;

    [Header("Cài đặt khóa người chơi")]
    public MonoBehaviour playerMovementScript; 
    public GameObject uiCanvas;               

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Ball"))
        {
            SpawnConfetti();

            // Khóa ngay lập tức khi bóng vào lưới
            DisablePlayerActions();

            // Camera quay về player sau 2 giây
            if (camFollow != null)
            {
                camFollow.ChangeTarget(null, 2f);
            }

            // Đợi 2 giây (khớp với thời gian camera quay lại) rồi mở khóa
            StartCoroutine(EnablePlayerActionsAfterDelay(2f));

            // Xóa bóng
            Destroy(other.gameObject);

            Debug.Log("GOAL! Đã khóa tạm thời. Sẽ mở lại sau 2 giây.");
        }
    }

    void DisablePlayerActions()
    {
        if (playerMovementScript != null)
            playerMovementScript.enabled = false;

        if (uiCanvas != null)
            uiCanvas.SetActive(false);
    }

    // Hàm đếm ngược để mở lại mọi thứ
    IEnumerator EnablePlayerActionsAfterDelay(float delay)
    {
        // Chờ đúng số giây quy định
        yield return new WaitForSeconds(delay);

        // Mở lại script di chuyển
        if (playerMovementScript != null)
            playerMovementScript.enabled = true;

        // Hiện lại các nút bấm
        if (uiCanvas != null)
            uiCanvas.SetActive(true);
    }

    void SpawnConfetti()
    {
        if (confettiPrefab != null)
        {
            Vector3 spawnPos = transform.position + Vector3.up * 1.5f;
            GameObject effect = Instantiate(confettiPrefab, spawnPos, Quaternion.identity);
            Destroy(effect, 3f);
        }
    }
}