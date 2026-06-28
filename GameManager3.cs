using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager3 : MonoBehaviour
{
    public static GameManager3 Instance;

    [Header("Panel Akhir")]
    public GameObject GameSuccessPanel; // Panel yang muncul saat game tamat/selesai

    [Header("Pop Up Feedback")]
    public GameObject PopUpBenar; // Gambar "Kamu Hebat"
    public GameObject PopUpSalah; // Gambar "Coba Lagi/Salah"
    public float durasiTampil = 1.5f; // Berapa lama pop up diam di layar

    private bool isSelesai = false; // Mencegah pemain klik berkali-kali setelah menang

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        // Menyembunyikan semua panel dan pop-up di awal permainan
        if (GameSuccessPanel != null) GameSuccessPanel.SetActive(false);
        if (PopUpBenar != null) PopUpBenar.SetActive(false);
        if (PopUpSalah != null) PopUpSalah.SetActive(false);
    }

    // Fungsi ini akan dipanggil oleh objek yang diklik
    public void CekJawaban(bool isBenar)
    {
        if (isSelesai) return; // Jika game sudah selesai, klik abaikan saja

        if (isBenar)
        {
            isSelesai = true;
            StartCoroutine(ProsesMenang()); // Jalankan urutan kemenangan
        }
        else
        {
            // Jika salah, hanya munculkan pop-up salah tanpa mematikan game
            if (PopUpSalah != null)
            {
                StartCoroutine(AnimasiZoom(PopUpSalah));
            }
        }
    }

    private IEnumerator ProsesMenang()
    {
        // 1. Munculkan pop up benar (Animasi Zoom)
        if (PopUpBenar != null)
        {
            // 'yield return' artinya sistem akan menunggu animasi pop-up ini selesai dulu
            yield return StartCoroutine(AnimasiZoom(PopUpBenar));
        }
        
        // 2. Setelah pop up selesai dan menghilang, munculkan panel sukses
        if (GameSuccessPanel != null)
        {
            GameSuccessPanel.SetActive(true);
        }
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private IEnumerator AnimasiZoom(GameObject popUpObj)
    {
        popUpObj.SetActive(true);
        popUpObj.transform.localScale = Vector3.zero;

        float durasiZoom = 0.2f;
        float waktu = 0;

        // Zoom In (Membesar)
        while (waktu < durasiZoom)
        {
            waktu += Time.deltaTime;
            float skala = waktu / durasiZoom;
            popUpObj.transform.localScale = new Vector3(skala, skala, skala);
            yield return null;
        }
        popUpObj.transform.localScale = Vector3.one;

        // Diam sejenak
        yield return new WaitForSeconds(durasiTampil);

        // Zoom Out (Mengecil)
        waktu = 0;
        while (waktu < durasiZoom)
        {
            waktu += Time.deltaTime;
            float skala = 1f - (waktu / durasiZoom);
            popUpObj.transform.localScale = new Vector3(skala, skala, skala);
            yield return null;
        }

        popUpObj.transform.localScale = Vector3.zero;
        popUpObj.SetActive(false);
    }
}
