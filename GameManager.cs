using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    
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

    // --- TAMBAHAN BARU: SAKLAR TIMER ---
    private bool isTimerMulai = false; // Menandai apakah timer sudah boleh jalan

    // --- VARIABEL GEMBOK ANTREAN ---
    private bool sedangTampilPopUp = false; 

    void Awake()
    {
        if (Instance == null) { Instance = this; }
        else { Destroy(gameObject); }
    }

    void Start()
    {
        currentLives = maxLives;
        UpdateHearts();
        
        // Atur teks awal timer agar tidak kosong sebelum jalan
        TimerText.text = "Time: " + Mathf.CeilToInt(timeLeft).ToString();

        if (GameOverPanel != null) GameOverPanel.SetActive(false);
        if (GameSuccessPanel != null) GameSuccessPanel.SetActive(false); 
        if (PopUpBenar != null) PopUpBenar.SetActive(false);
        if (PopUpSalah != null) PopUpSalah.SetActive(false);
    }

    void Update()
    {
        // PERUBAHAN: Jika game over ATAU timer belum mulai, jangan kurangi waktu
        if (isGameOver || !isTimerMulai) return;

        timeLeft -= Time.deltaTime;
        TimerText.text = "Time: " + Mathf.CeilToInt(timeLeft).ToString();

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

    void GameOver()
    {
        if (isGameOver) return; 
        isGameOver = true;
        TimerText.text = "Time: 0";
        
        StartCoroutine(AntreanPanelAkhir(GameOverPanel));
    }

    public void GameSuccess()
    {
        if (isGameOver) return;
        isGameOver = true;
        
        StartCoroutine(AntreanPanelAkhir(GameSuccessPanel));
    }

    private IEnumerator AntreanPanelAkhir(GameObject panelAkhir)
    {
        while (sedangTampilPopUp)
        {
            yield return null; 
        }

        if (panelAkhir != null)
        {
            panelAkhir.SetActive(true);
        }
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

    private IEnumerator AnimasiZoom(GameObject popUpObj)
    {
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

        sedangTampilPopUp = false; 
    }
}