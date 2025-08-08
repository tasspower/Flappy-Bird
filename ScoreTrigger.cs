// ScoreTrigger.cs
using UnityEngine;

public class ScoreTrigger : MonoBehaviour
{
    // OnTriggerEnter2D จะทำงานเมื่อมี Collider2D อื่น (ที่ติ๊ก isTrigger ไม่ได้)
    // เข้ามาในพื้นที่ Trigger ของเรา
    private void OnTriggerEnter2D(Collider2D other)
    {
        // ตรวจสอบว่าสิ่งที่เข้ามาชนคือ "ผู้เล่น" หรือไม่ (โดยใช้ Tag)
        if (other.CompareTag("Player"))
        {
            // เรียกใช้ฟังก์ชัน AddScore จาก GameManager
            GameManager.Instance.AddScore();

            // ปิดการใช้งาน Collider นี้ เพื่อป้องกันการนับคะแนนซ้ำซ้อน
            GetComponent<Collider2D>().enabled = false;
        }
    }
}