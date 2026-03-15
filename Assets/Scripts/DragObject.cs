using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(Collider2D))]
public class DragObject : MonoBehaviour
{
    private Animator animator;
    private Camera mainCamera;
    private bool isDragging = false;

    private void Awake()
    {
        // Mengambil referensi komponen
        animator = GetComponent<Animator>();
        mainCamera = Camera.main;
    }

    private void Update()
    {
        // Pastikan ada perangkat pointer yang aktif (Mouse, Touch, dll)
        if (Pointer.current == null) return;

        // Ambil posisi pointer di layar dan konversi ke posisi di dunia (World Space)
        Vector2 pointerScreenPos = Pointer.current.position.ReadValue();
        Vector2 pointerWorldPos = mainCamera.ScreenToWorldPoint(pointerScreenPos);

        // EVENT 1: Saat pointer pertama kali ditekan
        if (Pointer.current.press.wasPressedThisFrame)
        {
            // Cek apakah pointer menekan collider dari objek ini
            Collider2D hitCollider = Physics2D.OverlapPoint(pointerWorldPos);
            if (hitCollider != null && hitCollider.gameObject == this.gameObject)
            {
                isDragging = true;
                animator.SetBool("isDragging", true); // Trigger animasi Run
            }
        }

        // EVENT 2: Saat objek sedang didrag
        if (isDragging)
        {
            // Ubah posisi objek mengikuti pointer (Z tetap agar tidak hilang dari kamera)
            transform.position = new Vector3(pointerWorldPos.x, pointerWorldPos.y, transform.position.z);
        }

        // EVENT 3: Saat pointer dilepas
        if (Pointer.current.press.wasReleasedThisFrame && isDragging)
        {
            isDragging = false;
            animator.SetBool("isDragging", false); // Kembali ke animasi Idle
        }
    }
}