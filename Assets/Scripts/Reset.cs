using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    // Chức năng Reset màn chơi
    public void ResetGame()
    {
        // Lấy tên của Scene đang mở và tải lại nó
        string currentSceneName = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene(currentSceneName);

        Debug.Log("Màn chơi đã được khởi tạo lại!");
    }

    // Chức năng Thoát game
    public void QuitGame()
    {
        // Lệnh thoát chính thức
        Application.Quit();
    }

    // Nhấn nút ESC để thoát nhanh trên PC
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            QuitGame();
        }
    }
}