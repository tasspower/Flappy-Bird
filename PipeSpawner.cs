// PipeSpawner.cs
using UnityEngine;

public class PipeSpawner : MonoBehaviour
{
    public GameObject pipePrefab;
    public float initialSpawnRate = 2f;
    public float heightOffset = 4f;
    
    // เราจะปรับความเร็วท่อให้ซับซ้อนน้อยลง เพื่อให้เข้าใจง่าย
    // จะใช้แค่ค่าคงที่ก่อนในตอนนี้
    public float pipeMoveSpeed = 5f;

    void Start()
    {
        // เริ่มการสร้างท่อครั้งแรก
        Invoke(nameof(SpawnPipe), initialSpawnRate);
    }

    private void SpawnPipe()
    {
        // สร้างท่อจาก Prefab
        GameObject newPipe = Instantiate(pipePrefab, transform.position, Quaternion.identity);

        // สุ่มความสูง
        float randomHeight = Random.Range(-heightOffset, heightOffset);
        newPipe.transform.position += new Vector3(0, randomHeight, 0);

        // --- ส่วนที่แก้ไข ---
        // เราจะส่งค่าความเร็วที่กำหนดไว้ไปให้ท่อโดยตรง
        // ไม่ต้องดึงค่า score มาคำนวณที่นี่แล้ว เพื่อลดความซับซ้อนและป้องกัน Error
        if (newPipe.GetComponent<PipeMover>() != null)
        {
            newPipe.GetComponent<PipeMover>().moveSpeed = pipeMoveSpeed;
        }

        // สั่งให้สร้างท่ออันถัดไปหลังจากเวลาผ่านไปตาม initialSpawnRate
        Invoke(nameof(SpawnPipe), initialSpawnRate);
    }
}