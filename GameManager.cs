// --- GameManager.cs (Final Version) ---
// ตรวจสอบให้แน่ใจว่าชื่อไฟล์ตรงกับชื่อคลาส "GameManager"

using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI; // <-- สำคัญมากสำหรับ UI

public class GameManager : MonoBehaviour 
{
    // Singleton Pattern: ทำให้สคริปต์อื่นเข้าถึง GameManager ได้ง่ายๆ ผ่าน GameManager.Instance
    public static GameManager Instance;

    [Header("UI Elements (ลากมาวางใน Inspector)")]
    [Tooltip("Text UI สำหรับแสดงคะแนน")]
    public Text scoreText;
    [Tooltip("GameObject ที่เป็นหน้าจอ Game Over ทั้งหมด")]
    public GameObject gameOverScreen;

    private int score = 0;
    
    // สร้าง Property สำหรับอ่านค่าคะแนน (เผื่อสคริปต์อื่นในอนาคตอยากรู้คะแนน)
    public int CurrentScore { get { return score; } }

    void Awake()
    {
        // ตั้งค่า Singleton Pattern
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            // ถ้ามี GameManager ตัวอื่นอยู่แล้วในฉาก ให้ทำลายตัวเองทิ้ง
            Destroy(gameObject);
            return;
        }

        // ตั้งค่าเริ่มต้นของเกม
        InitializeGame();
    }

    // แยกฟังก์ชันตั้งค่าเริ่มต้นออกมา เพื่อความเป็นระเบียบ
    void InitializeGame()
    {
        // *** สำคัญมาก ***: ต้องตั้งค่า Time.timeScale กลับเป็น 1 ทุกครั้งที่เริ่มเกมใหม่
        // เพราะตอน GameOver เราตั้งเป็น 0
        Time.timeScale = 1f;

        // ซ่อนหน้าจอ Game Over ไว้ก่อน
        if (gameOverScreen != null)
        {
            gameOverScreen.SetActive(false);
        }
        
        // รีเซ็ตคะแนนและอัปเดต UI
        score = 0;
        if (scoreText != null)
        {
            scoreText.text = score.ToString();
        }
    }

    // ฟังก์ชันเพิ่มคะแนน (สามารถเรียกจาก BirdController)
    public void AddScore(int amount = 1)
    {
        score += amount;
        if (scoreText != null)
        {
            scoreText.text = score.ToString();
        }
    }

    // ฟังก์ชันจบเกม (สามารถเรียกจาก BirdController)
    public void GameOver()
    {
        // หยุดเวลาในเกม
        Time.timeScale = 0f;

        // แสดงหน้าจอ Game Over
        if (gameOverScreen != null)
        {
            gameOverScreen.SetActive(true);
        }
    }

    // ฟังก์ชันสำหรับผูกกับปุ่ม Restart ใน UI
    public void RestartGame()
    {
        // โหลดฉากปัจจุบันซ้ำ เป็นวิธีรีเซ็ตเกมที่ง่ายและชัวร์ที่สุด
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}