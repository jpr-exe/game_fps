using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Pengaturan Gerak")]
    public float kecepatanJalan = 5f;
    public float kecepatanLari = 10f;
    public float gravitasi = -9.81f;

    private CharacterController cc;
    private Vector3 velocity;

    void Start()
    {
        cc = GetComponent<CharacterController>();
    }

    void Update()
    {
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        float kecepatan = Input.GetKey(KeyCode.LeftShift) 
            ? kecepatanLari : kecepatanJalan;

        Vector3 arahGerak = transform.right * x + transform.forward * z;
        cc.Move(arahGerak * kecepatan * Time.deltaTime);

        velocity.y += gravitasi * Time.deltaTime;
        cc.Move(velocity * Time.deltaTime);
    }
}