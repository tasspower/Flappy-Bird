// --- BirdController.cs (The Ultimate Professional Version - All Obsolete Code FIXED) ---
// นี่คือเวอร์ชันสุดท้ายที่แก้ไขปัญหา Warning และ Error ทั้งหมดแล้ว

using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Rigidbody2D))]
public class BirdController : MonoBehaviour
{
    // --- สถานะของนก ---
    public enum BirdState { Ready, Playing, Dead }
    public BirdState CurrentState { get; private set; }

    // --- ค่าที่ปรับได้จาก Inspector ---
    [Header("Core Mechanics")]
    [Tooltip("ความแรงในการกระโดดของนก")]
    public float jumpForce = 8f;

    [Header("Rotation (Game Feel)")]
    [Tooltip("องศาที่นกจะเงยหน้าขึ้นสูงสุด")]
    public float maxUpwardRotation = 30f;
    [Tooltip("องศาที่นกจะทิ่มหัวลงต่ำสุด")]
    public float maxDownwardRotation = -90f;
    [Tooltip("ความเร็วในการหมุนตัว")]
    public float rotationSpeed = 5f;

    [Header("Events (ลากเสียงหรือเอฟเฟกต์มาใส่ตรงนี้)")]
    public UnityEvent OnJump;
    public UnityEvent OnScore;
    public UnityEvent OnDie;
    
    // --- ตัวแปรภายใน ---
    private Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        SetState(BirdState.Playing);
    }

    void Update()
    {
        switch (CurrentState)
        {
            case BirdState.Ready:
                if (IsJumpPressed())
                {
                    SetState(BirdState.Playing);
                    Jump();
                }
                break;
            case BirdState.Playing:
                if (IsJumpPressed())
                {
                    Jump();
                }
                HandleRotation();
           // ถ้าตกต่ำเกินไป ให้ตาย
    if (transform.position.y < -5f) // ปรับตามตำแหน่งพื้นฉาก
    {
        SetState(BirdState.Dead);
    }
    break;
        }
        
    }

    void SetState(BirdState newState)
    {
        CurrentState = newState;
        switch (CurrentState)
        {
            case BirdState.Ready:
                rb.bodyType = RigidbodyType2D.Kinematic;
                rb.linearVelocity = Vector2.zero; // <<< FIXED!
                transform.rotation = Quaternion.identity;
                break;
            case BirdState.Playing:
                rb.bodyType = RigidbodyType2D.Dynamic;
                break;
            case BirdState.Dead:
                OnDie?.Invoke();
                GameManager.Instance.GameOver();
                break;
        }
    }
    
    private void Jump()
    {
        if (CurrentState != BirdState.Playing) return;
        rb.linearVelocity = Vector2.up * jumpForce; // <<< FIXED!
        OnJump?.Invoke();
    }

    private void HandleRotation()
    {
        float targetAngle;
        if (rb.linearVelocity.y > 0.1f) // <<< FIXED!
        {
            targetAngle = maxUpwardRotation;
        }
        else
        {
            targetAngle = Mathf.Lerp(0, maxDownwardRotation, -rb.linearVelocity.y / (jumpForce * 1.5f)); // <<< FIXED!
        }
        transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.Euler(0, 0, targetAngle), Time.deltaTime * rotationSpeed);
    }

    private bool IsJumpPressed()
    {
        return Input.GetMouseButtonDown(0) || (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (CurrentState == BirdState.Playing)
        {
            SetState(BirdState.Dead);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (CurrentState != BirdState.Playing) return;
        
        if (other.CompareTag("ScorePoint"))
        {
            GameManager.Instance.AddScore();
            OnScore?.Invoke();
            other.gameObject.SetActive(false);
        }
        else if (other.CompareTag("DeathZone"))
        {
            SetState(BirdState.Dead);
        }
    }
}