using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement; 

public class GameManager2 : MonoBehaviour
{
    public static GameManager2 Instance; 
    
    [Header("UI")]
    public Text TimerText; 
    public Image[] Hearts;
    public Sprite HeartFull;
    public Sprite HeartEmpty;
    public GameObject GameOverPanel;
    public GameObject GameSuccessPanel; 

    [Header("Pop Up Feedback")]
    public GameObject PopUpBenar; 
    public GameObject PopUpSalah; 
    public float durasiTampil = 1f; 

    [Header("Game Settings")]
    public float timeLeft = 60f; 
    public int maxLives = 3;

    private int currentLives;
    private bool isGameOver = false;
    
    // VARIABEL BARU: Sebagai penanda apakah pop up sedang jalan di layar
    private bool sedangTampilPopUp = false; 

    // --- TAMBAHAN BARU: SAKLAR TIMER ---
    private bool isTimerMulai = false; // Menandai apakah timer sudah boleh jalan

    void Awake()
    {
        Instance = this; 
    }

    void Start()
    {
        currentLives = maxLives;
        UpdateHearts();
        GameOverPanel.SetActive(false);
        GameSuccessPanel.SetActive(false); 

        if (PopUpBenar != null) PopUpBenar.SetActive(false);
        if (PopUpSalah != null) PopUpSalah.SetActive(false);

        // Atur teks awal timer agar tampil format (misal 01:00) sebelum timer berjalan
        int menit = Mathf.FloorToInt(timeLeft / 60);
        int detik = Mathf.FloorToInt(timeLeft % 60);
        TimerText.text = string.Format("{0:00}:{1:00}", menit, detik);
    }

    void Update()
    {
        // PERUBAHAN: Timer hanya jalan jika game belum over DAN saklar timer sudah aktif
        if (isGameOver || !isTimerMulai) return;

        timeLeft -= Time.deltaTime;
        
        int menit = Mathf.FloorToInt(timeLeft / 60);
        int detik = Mathf.FloorToInt(timeLeft % 60);
        TimerText.text = string.Format("{0:00}:{1:00}", menit, detik);

        if (timeLeft <= 0)
        {
            GameOver();
        }
    }

    // --- FUNGSI BARU UNTUK TOMBOL X ---
    public void MulaiTimer()
    {
        isTimerMulai = true; // Mengaktifkan saklar timer
    }

    public void LoseLife()
    {
        currentLives--;
        UpdateHearts();

        if (currentLives <= 0)
        {
            GameOver();
        }
    }

    void UpdateHearts()
    {
        for (int i = 0; i < Hearts.Length; i++)
        {
            if (i < currentLives) Hearts[i].sprite = HeartFull;
            else Hearts[i].sprite = HeartEmpty;
        }
    }

    // PERUBAHAN: Panel tidak langsung dimunculkan, tapi masuk antrean
    void GameOver()
    {
        if (isGameOver) return; 
        isGameOver = true;
        TimerText.text = "00:00";
        
        StartCoroutine(TungguPopUpLaluMunculkan(GameOverPanel));
    }

    // PERUBAHAN: Panel tidak langsung dimunculkan, tapi masuk antrean
    public void GameSuccess()
    {
        if (isGameOver) return;
        isGameOver = true;
        
        StartCoroutine(TungguPopUpLaluMunculkan(GameSuccessPanel));
    }

    // FUNGSI BARU: Sistem antrean menunggu pop-up selesai
    private IEnumerator TungguPopUpLaluMunculkan(GameObject panelAkhir)
    {
        // Selama pop-up masih tampil, fungsi ini akan diam dan menunggu
        while (sedangTampilPopUp)
        {
            yield return null;
        }

        // Setelah pop-up hilang, baru panel akhirnya dimunculkan
        panelAkhir.SetActive(true);
    }

    public void TampilkanPopUp(bool isBenar)
    {
        if (isBenar && PopUpBenar != null)
        {
            StartCoroutine(AnimasiZoom(PopUpBenar));
        }
        else if (!isBenar && PopUpSalah != null)
        {
            StartCoroutine(AnimasiZoom(PopUpSalah));
        }
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private IEnumerator AnimasiZoom(GameObject popUpObj)
    {
        // KUNCI: Tandai bahwa pop-up sedang berjalan
        sedangTampilPopUp = true; 

        popUpObj.SetActive(true);
        popUpObj.transform.localScale = Vector3.zero;

        float durasiZoom = 0.2f; 
        float waktu = 0;

        while (waktu < durasiZoom)
        {
            waktu += Time.deltaTime;
            float skala = waktu / durasiZoom;
            popUpObj.transform.localScale = new Vector3(skala, skala, skala);
            yield return null;
        }
        popUpObj.transform.localScale = Vector3.one;

        yield return new WaitForSeconds(durasiTampil);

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

        // BUKA KUNCI: Tandai bahwa pop-up sudah selesai dan layar bersih
        sedangTampilPopUp = false; 
    }
}