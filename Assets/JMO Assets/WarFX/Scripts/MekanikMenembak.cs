using UnityEngine;
using System.Collections;

public class MekanikMenembak : MonoBehaviour
{
    [Header("Referensi Objek")]
    public Camera kameraUtama; 
    public Transform titikMoncong;
    public AudioSource suaraTembakan;
    public LineRenderer garisLaser;
    public GameObject prefabEfekTembakan;

    [Header("Pengaturan Senjata")]
    public float jarakTembak = 1000f;
    public float durasiLaser = 0.05f;
    public LayerMask layerTembak; 

    void Update() {
        if (Input.GetButtonDown("Fire1")) {
            Tembak();
        }
    }

    void Tembak() {
        suaraTembakan.Play();
        GameObject efek = Instantiate(prefabEfekTembakan, titikMoncong.position, titikMoncong.rotation);
        Destroy(efek, 0.5f); 
        StopAllCoroutines();
        StartCoroutine(EfekVisualLaser());
        RaycastHit kena;
        garisLaser.SetPosition(0, titikMoncong.position);
        
        if (Physics.Raycast(kameraUtama.transform.position, kameraUtama.transform.forward, out kena, jarakTembak, layerTembak)) {
            garisLaser.SetPosition(1, kena.point);
            
            // ← TAMBAH DI SINI
            Debug.Log("Kena: " + kena.collider.name + " | Tag: " + kena.collider.tag);
            
            if (kena.collider.CompareTag("Target")) {
                TargetBola skripBola = kena.collider.GetComponent<TargetBola>();
                if (skripBola != null) {
                    skripBola.KenaTembak();
                } else {
                    Debug.Log("TargetBola script tidak ada di objek ini!");
                }
            }        
        } else {
            garisLaser.SetPosition(1, kameraUtama.transform.position + (kameraUtama.transform.forward * jarakTembak));
        }
    }
    IEnumerator EfekVisualLaser() {
        garisLaser.enabled = true;
        yield return new WaitForSeconds(durasiLaser);
        garisLaser.enabled = false;
    }
}