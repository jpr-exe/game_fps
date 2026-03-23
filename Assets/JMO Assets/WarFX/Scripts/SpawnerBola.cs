using UnityEngine;

public class SpawnerBola : MonoBehaviour
{
    [Header("Pengaturan Target")]
    public GameObject prefabBolaTarget; 
    public int jumlahBola = 10;         

    void Start()
    {
        for (int i = 0; i < jumlahBola; i++) {
            Instantiate(prefabBolaTarget, Vector3.zero, Quaternion.identity);
        }
    }
}