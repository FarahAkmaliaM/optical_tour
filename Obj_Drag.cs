using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems; // BARIS INI WAJIB DITAMBAHKAN

public class Obj_Drag : MonoBehaviour
{
    public Vector2 SavePosisi;
    public bool IsDiAtasObj;

    Transform SaveObj;
    public int ID;

    // --- TAMBAHAN BARU: Variabel untuk mengunci drag ---
    private bool isBolehDrag = true; 

    void Start()
    {
        SavePosisi = transform.position;
    }

    // --- FUNGSI BARU: Mengecek saat pertama kali objek diklik/disentuh ---
    private void OnMouseDown()
    {
        isBolehDrag = true; // Reset status setiap kali disentuh baru

        if (EventSystem.current != null)
        {
            // 1. Cek Sentuhan Jari (Untuk HP Android)
            if (Input.touchCount > 0 && Input.touches[0].phase == TouchPhase.Began)
            {
                if (EventSystem.current.IsPointerOverGameObject(Input.touches[0].fingerId))
                {
                    isBolehDrag = false; // Terhalang UI! Kunci objeknya.
                }
            }
            // 2. Cek Klik Mouse (Untuk di Unity Editor / PC)
            else if (EventSystem.current.IsPointerOverGameObject())
            {
                isBolehDrag = false; // Terhalang UI! Kunci objeknya.
            }
        }
    }

    private void OnMouseUp()
    {
        // Jika terhalang UI saat pertama diklik, jangan jalankan kode drop di bawah ini
        if (!isBolehDrag) return;

        if (IsDiAtasObj)
        {
            int ID_TempatDrop = SaveObj.GetComponent<Tempat_Drop>().ID;

            if (ID == ID_TempatDrop)
            {
                // Objek di-drop di tempat yang BENAR
                transform.SetParent(SaveObj);
                transform.localPosition = Vector3.zero;
                SaveObj.GetComponent<SpriteRenderer>().enabled = false;
                GetComponent<Collider2D>().enabled = false;

                // --- PANGGIL POP UP BENAR ---
                GameManager.Instance.TampilkanPopUp(true);

                CekGameSelesai();
            }
            else
            {
                // Objek di-drop di tempat yang SALAH
                transform.position = SavePosisi;

                // --- PANGGIL POP UP SALAH ---
                GameManager.Instance.TampilkanPopUp(false);
                GameManager.Instance.LoseLife(); 
            }
        }
        else
        {
            // Objek dilepas bukan di atas tempat drop
            transform.position = SavePosisi;

            // --- PANGGIL POP UP SALAH ---
            GameManager.Instance.TampilkanPopUp(false);
            GameManager.Instance.LoseLife();
        }
    }

    private void OnMouseDrag()
    {
        // Jika terhalang UI saat pertama diklik, jangan jalankan kode drag di bawah ini
        if (!isBolehDrag) return; 

        Vector2 Pos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        transform.position = Pos;
    }

    private void OnTriggerStay2D(Collider2D trig)
    {
        if (trig.gameObject.CompareTag("Drop"))
        {
            IsDiAtasObj = true;
            SaveObj = trig.gameObject.transform;
        }
    }

    private void OnTriggerExit2D(Collider2D trig)
    {
        if (trig.gameObject.CompareTag("Drop"))
        {
            IsDiAtasObj = false;
        }
    }

    private void CekGameSelesai()
    {
        Obj_Drag[] semuaObjek = FindObjectsOfType<Obj_Drag>();
        bool semuaSelesai = true;

        foreach (Obj_Drag obj in semuaObjek)
        {
            if (obj.GetComponent<Collider2D>().enabled == true)
            {
                semuaSelesai = false;
                break; 
            }
        }

        if (semuaSelesai)
        {
            GameManager.Instance.GameSuccess(); 
        }
    }
}