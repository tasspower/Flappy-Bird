// --- BirdSoundHandler.cs (Final & Complete Version) ---
// สคริปต์นี้จะ "รอฟัง" เหตุการณ์จากนก แล้วเล่นเสียงที่เหมาะสม

using UnityEngine;

// บังคับให้ GameObject นี้ต้องมี AudioSource อยู่ด้วย เพื่อป้องกัน Error
[RequireComponent(typeof(AudioSource))]
public class BirdSoundHandler : MonoBehaviour
{
    // --- ไฟล์เสียง (ลากมาวางใน Inspector) ---
    [Header("Audio Clips")]
    [Tooltip("เสียงตอนนกกระโดด")]
    public AudioClip jumpClip;
    
    [Tooltip("เสียงตอนนกได้คะแนน")]
    public AudioClip scoreClip;
    
    [Tooltip("เสียงตอนนกชน/ตาย")]
    public AudioClip dieClip;

    // --- ตัวแปรสำหรับเก็บ Component ---
    private AudioSource audioSource;

    void Awake()
    {
        // เก็บ AudioSource component ไว้ในตัวแปร เพื่อประสิทธิภาพที่ดี
        audioSource = GetComponent<AudioSource>();
    }

    // --- ฟังก์ชัน Public ที่จะผูกกับ UnityEvent ---
    // ฟังก์ชันเหล่านี้จะถูกเรียกโดยอัตโนมัติเมื่อ Event ของนกทำงาน

    public void PlayJumpSound()
    {
        // เล่นเสียงกระโดดแบบไม่ทับเสียงอื่น
        if (jumpClip != null)
        {
            audioSource.PlayOneShot(jumpClip);
        }
    }

    public void PlayScoreSound()
    {
        // เล่นเสียงได้คะแนนแบบไม่ทับเสียงอื่น
        if (scoreClip != null)
        {
            audioSource.PlayOneShot(scoreClip);
        }
    }

    public void PlayDieSound()
    {
        // เล่นเสียงตายแบบไม่ทับเสียงอื่น
        if (dieClip != null)
        {
            audioSource.PlayOneShot(dieClip);
        }
    }
}