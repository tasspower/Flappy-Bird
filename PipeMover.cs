// PipeMover.cs
using UnityEngine;

public class PipeMover : MonoBehaviour
{
    // เราจะให้ PipeSpawner เป็นคนกำหนดค่านี้
    public float moveSpeed = 5f;

    void Update()
    {
        // เคลื่อนที่ไปทางซ้าย
        transform.position += Vector3.left * moveSpeed * Time.deltaTime;

        // ทำลายตัวเองทิ้งเมื่อออกนอกจอ (สำคัญมาก!)
        if (transform.position.x < -15f)
        {
            Destroy(gameObject);
        }
    }
}