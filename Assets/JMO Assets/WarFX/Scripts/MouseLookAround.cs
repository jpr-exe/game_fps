using UnityEngine;
public class MouseLookAround : MonoBehaviour
{
    float rotationX = 0f;
    float rotationY = 0f;
    public Vector2 sensitivity = Vector2.one * 360f;

    void Update()
    {
        rotationY += Input.GetAxis("Mouse X") * sensitivity.x;
        rotationX -= Input.GetAxis("Mouse Y") * sensitivity.y;
        rotationX = Mathf.Clamp(rotationX, -80f, 80f);
        transform.localEulerAngles = new Vector3(rotationX, rotationY, 0);
    }
}