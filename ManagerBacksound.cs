using UnityEngine;
using UnityEngine.SceneManagement; // Wajib ditambahkan untuk mendeteksi perpindahan scene

public class ManagerBacksound : MonoBehaviour
{
    private static ManagerBacksound instance;
    private AudioSource audioLatar;

    [Header("Daftar Scene Tanpa Musik")]
    [Tooltip("Ketik nama-nama scene yang TIDAK BOLEH ada musiknya di sini")]
    public string[] sceneTanpaMusik; 

    void Awake()
    {
        // Cek objek ganda
        if (instance != null && instance != this)
        {
            Destroy(this.gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(this.gameObject);

        // Mengambil komponen pemutar musik yang menempel di objek ini
        audioLatar = GetComponent<AudioSource>();
    }

    // Fungsi ini dipanggil Unity SETIAP KALI pindah scene
    void OnEnable()
    {
        SceneManager.sceneLoaded += SaatPindahScene;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= SaatPindahScene;
    }

    // Logika si "DJ Pintar"
    void SaatPindahScene(Scene sceneBaru, LoadSceneMode mode)
    {
        bool harusMati = false;

        // Mengecek apakah nama scene yang baru dibuka ada di dalam daftar larangan
        foreach (string namaScene in sceneTanpaMusik)
        {
            if (sceneBaru.name == namaScene)
            {
                harusMati = true;
                break;
            }
        }

        // Eksekusi: Matikan atau Lanjutkan musik
        if (harusMati)
        {
            audioLatar.Pause(); // Jeda lagunya
        }
        else
        {
            // Jika tidak ada di daftar larangan, dan musik sedang mati, maka nyalakan lagi!
            if (!audioLatar.isPlaying)
            {
                audioLatar.Play(); 
            }
        }
    }
}