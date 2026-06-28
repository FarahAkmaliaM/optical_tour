using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.Networking; 
using TMPro; 

public class MenuLogin : MonoBehaviour
{
    [Header("Komponen Input")]
    public TMP_InputField inputNamaSiswa; 
    public TMP_InputField inputKelas;     
    public TMP_InputField inputNoAbsen;   

    [Header("UI Anti-Lag (Tambahan Baru)")]
    public GameObject tulisanLoading; // Untuk memunculkan teks "Mohon Tunggu..."
    public Button tombolMulai;        // Untuk mematikan tombol agar tidak di-spam klik

    [Header("Pengaturan Game")]
    public string namaSceneGame = "GameScene"; 
    public string URL_DATABASE = "https://script.google.com/macros/s/AKfycbyhD13aNdKFEgoUuTwRVT-C1KQ9oq6WmtHU8324HgS-crDAJwEKjVaTP-Vl2cBTkoy9/exec"; 

    void Start()
    {
        // Pastikan tulisan loading disembunyikan saat game baru dibuka
        if (tulisanLoading != null) tulisanLoading.SetActive(false);
    }

    public void TombolMulaiDitekan()
    {
        if (inputNamaSiswa.text == "" || inputKelas.text == "" || inputNoAbsen.text == "")
        {
            Debug.Log("Harap isi semua data!");
            return; 
        }

        // 1. MATIKAN TOMBOL biar siswa tidak nge-klik berkali-kali
        if (tombolMulai != null) tombolMulai.interactable = false;

        // 2. MUNCULKAN TULISAN LOADING biar siswa tahu game sedang mikir
        if (tulisanLoading != null) tulisanLoading.SetActive(true);

        PlayerPrefs.SetString("NamaPemain", inputNamaSiswa.text);

        // 3. Mulai kirim data
        StartCoroutine(KirimDataDanMulai());
    }

    private IEnumerator KirimDataDanMulai()
    {
        WWWForm form = new WWWForm();
        form.AddField("nama", inputNamaSiswa.text);
        form.AddField("kelas", inputKelas.text);
        form.AddField("no_absen", inputNoAbsen.text);

        UnityWebRequest www = UnityWebRequest.Post(URL_DATABASE, form);
        
        // --- PROSES JEDA / LAG TERJADI DI BARIS BAWAH INI ---
        yield return www.SendWebRequest(); 

        // Setelah Google membalas, langsung pindah scene
        if (www.result == UnityWebRequest.Result.Success)
        {
            SceneManager.LoadScene(namaSceneGame);
        }
        else
        {
            Debug.Log("Gagal ngirim, tapi tetap masuk game");
            SceneManager.LoadScene(namaSceneGame);
        }
    }
}