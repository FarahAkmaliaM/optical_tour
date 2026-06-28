using UnityEngine;
using UnityEngine.EventSystems; // BARIS INI WAJIB DITAMBAHKAN

public class Obj_Click : MonoBehaviour
{
    [Header("Pengaturan Jawaban")]
    [Tooltip("Centang kotak ini JIKA objek ini adalah jawaban yang BENAR")]
    public bool isJawabanBenar = false;

    // Ubah dari private void OnMouseDown() menjadi public void agar bisa dipanggil oleh Button
    public void TekanTombolAlat()
    {
        // Langsung lapor ke GameManager3 apakah yang diklik ini benar atau salah.
        // Kita tidak perlu lagi repot mengecek EventSystem di sini.
        GameManager3.Instance.CekJawaban(isJawabanBenar);
    }
}