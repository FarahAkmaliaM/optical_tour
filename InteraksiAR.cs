using UnityEngine;

public class InteraksiAR : MonoBehaviour
{
    [Header("Pengaturan Berputar Otomatis")]
    public bool putarOtomatis = true;
    public float kecepatanPutarOtomatis = 30f;

    [Header("Pengaturan Putar Manual (1 atau 2 Jari)")]
    public float kecepatanPutarManual = 0.5f;

    [Header("Pengaturan Zoom (2 Jari)")]
    public float kecepatanZoom = 0.01f;
    public float zoomTerkecil = 0.5f; // Batas ukuran paling kecil
    public float zoomTerbesar = 3f;   // Batas ukuran paling besar

    void Update()
    {
        // 1. BERPUTAR OTOMATIS (Jika diaktifkan dan layar tidak sedang disentuh)
        if (putarOtomatis && Input.touchCount == 0)
        {
            // Memutar objek berdasarkan sumbu Y (ke samping)
            transform.Rotate(Vector3.up, kecepatanPutarOtomatis * Time.deltaTime, Space.World);
        }

        // 2. PUTAR MANUAL DENGAN 1 JARI
        else if (Input.touchCount == 1)
        {
            Touch sentuhan = Input.GetTouch(0);

            if (sentuhan.phase == TouchPhase.Moved)
            {
                // Panggil fungsi rotasi menggunakan pergerakan 1 jari
                LakukanRotasi(sentuhan.deltaPosition);
            }
        }

        // 3. ZOOM IN/OUT DAN PUTAR DENGAN 2 JARI (Simultan / Bersamaan)
        else if (Input.touchCount == 2)
        {
            Touch jari1 = Input.GetTouch(0);
            Touch jari2 = Input.GetTouch(1);

            // --- A. LOGIKA ZOOM ---
            // Mencari posisi jari di frame sebelumnya
            Vector2 posisiLamaJari1 = jari1.position - jari1.deltaPosition;
            Vector2 posisiLamaJari2 = jari2.position - jari2.deltaPosition;

            // Menghitung jarak antar jari yang lama vs yang baru
            float jarakLama = (posisiLamaJari1 - posisiLamaJari2).magnitude;
            float jarakBaru = (jari1.position - jari2.position).magnitude;

            // Selisih jarak (jika positif = zoom in, jika negatif = zoom out)
            float selisihJarak = jarakBaru - jarakLama;
            LakukanZoom(selisihJarak * kecepatanZoom);

            // --- B. LOGIKA ROTASI 2 JARI ---
            // Jika salah satu atau kedua jari bergerak (diusap ke arah tertentu)
            if (jari1.phase == TouchPhase.Moved || jari2.phase == TouchPhase.Moved)
            {
                // Mencari rata-rata pergerakan dari kedua jari agar putarannya halus
                Vector2 rataRataGeser = (jari1.deltaPosition + jari2.deltaPosition) / 2f;
                
                // Panggil fungsi rotasi menggunakan rata-rata pergerakan 2 jari
                LakukanRotasi(rataRataGeser);
            }
        }
    }

    // --- FUNGSI KHUSUS UNTUK MEMUTAR OBJEK ---
    void LakukanRotasi(Vector2 arahGeser)
    {
        // MENGUBAH ROTASI KE SEGALA ARAH (360 DERAJAT)
        
        // Geser Kiri-Kanan memutar objek secara Horizontal
        float putarHorizontal = arahGeser.x * kecepatanPutarManual;
                
        // Geser Atas-Bawah memutar objek secara Vertikal
        float putarVertikal = arahGeser.y * kecepatanPutarManual;

        // Terapkan putaran pada objek (Vector3.down untuk horizontal, Vector3.right untuk vertikal)
        transform.Rotate(Vector3.down, putarHorizontal, Space.World);
        transform.Rotate(Vector3.right, putarVertikal, Space.World);
    }

    // --- FUNGSI KHUSUS UNTUK ZOOM OBJEK ---
    void LakukanZoom(float nilaiZoom)
    {
        // Menambahkan ukuran skala saat ini dengan nilai zoom
        Vector3 ukuranBaru = transform.localScale + new Vector3(nilaiZoom, nilaiZoom, nilaiZoom);

        // Membatasi agar objek tidak terlalu kecil atau terlalu besar
        ukuranBaru.x = Mathf.Clamp(ukuranBaru.x, zoomTerkecil, zoomTerbesar);
        ukuranBaru.y = Mathf.Clamp(ukuranBaru.y, zoomTerkecil, zoomTerbesar);
        ukuranBaru.z = Mathf.Clamp(ukuranBaru.z, zoomTerkecil, zoomTerbesar);

        // Terapkan ukuran baru ke objek
        transform.localScale = ukuranBaru;
    }
}