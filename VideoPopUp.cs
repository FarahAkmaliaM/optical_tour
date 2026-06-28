using System.Collections;
using UnityEngine;
using UnityEngine.Video; 
using UnityEngine.Networking; 
using UnityEngine.SceneManagement;
using UnityEngine.UI; 
using TMPro;

public class VideoPopUp : MonoBehaviour
{
    [Header("Pengaturan Video & UI")]
    public VideoPlayer mesinVideo;      
    public GameObject panelPopUp;       
    public TMP_InputField inputTanya;   
    
    [Header("Pengaturan Skip Video")]
    public GameObject teksHintSkip; 
    // Kamu bisa ubah angka 2f ini di Inspector kalau mau lebih lama/cepat
    public float waktuDelaySkip = 2f; 

    [Header("Pengaturan Database & Tujuan")]
    public string URL_DATABASE = "PASTE_URL_KAMU_DI_SINI"; 
    public string namaSceneSelanjutnya = "eksplor mata"; 

    [Header("Tombol UI")]
    public Button tombolSimpan; 

    private bool isDone = false; 

    void Start()
    {
        // Menyembunyikan pop-up saat awal video
        if (panelPopUp != null)
        {
            panelPopUp.SetActive(false);
        }

        // --- PERUBAHAN: Teks skip disembunyikan dulu di awal ---
        if (teksHintSkip != null)
        {
            teksHintSkip.SetActive(false);
            // Mulai jalankan hitung mundur
            StartCoroutine(MunculkanTeksSkip());
        }

        if (mesinVideo != null)
        {
            mesinVideo.loopPointReached += VideoSelesai;
        }

        if (tombolSimpan != null)
        {
            tombolSimpan.interactable = true;
        }
    }

    // --- FITUR BARU: Menunggu sebelum memunculkan teks skip ---
    private IEnumerator MunculkanTeksSkip()
    {
        // Tunggu selama angka yang ada di waktuDelaySkip (2 detik)
        yield return new WaitForSeconds(waktuDelaySkip);

        // Setelah 2 detik, pastikan videonya belum di-skip. Kalau belum, munculkan teksnya!
        if (!isDone && teksHintSkip != null)
        {
            teksHintSkip.SetActive(true);
        }
    }

    void Update()
    {
        if (mesinVideo != null && mesinVideo.isPlaying && !isDone)
        {
            if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began || Input.GetMouseButtonDown(0))
            {
                SkipVideo();
            }
        }
    }

    public void SkipVideo()
    {
        Debug.Log("Video di-skip oleh pengguna.");
        if (mesinVideo != null)
        {
            mesinVideo.Stop(); 
        }
        VideoSelesai(null); 
    }

    void VideoSelesai(VideoPlayer vp)
    {
        if (isDone) return; 

        Debug.Log("Video telah selesai/di-skip!");
        isDone = true;

        if (panelPopUp != null)
        {
            panelPopUp.SetActive(true);
        }

        if (teksHintSkip != null)
        {
            teksHintSkip.SetActive(false);
        }
    }

    public void SimpanPertanyaan()
    {
        if (inputTanya.text == "")
        {
            Debug.Log("Siswa belum menulis pertanyaan!");
            return;
        }
        StartCoroutine(KirimPertanyaan());
    }

    private IEnumerator KirimPertanyaan()
    {
        Debug.Log("Menyimpan pertanyaan...");

        if (tombolSimpan != null)
        {
            tombolSimpan.interactable = false; 
        }

        string namaSiswa = PlayerPrefs.GetString("NamaPemain", "Siswa Tanpa Nama");

        WWWForm form = new WWWForm();
        form.AddField("nama", namaSiswa); 
        form.AddField("pertanyaan", inputTanya.text); 

        UnityWebRequest www = UnityWebRequest.Post(URL_DATABASE, form);
        
        yield return www.SendWebRequest(); 

        if (www.result == UnityWebRequest.Result.Success)
        {
            Debug.Log("Pertanyaan sukses tersimpan!");
            SceneManager.LoadScene(namaSceneSelanjutnya); 
        }
        else
        {
            Debug.Log("Gagal menyimpan: " + www.error);
            if (tombolSimpan != null)
            {
                tombolSimpan.interactable = true; 
            }
        }
    }
}