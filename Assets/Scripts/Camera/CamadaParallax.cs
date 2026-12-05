using UnityEngine;

public class CamadaParallax : MonoBehaviour
{
    [Range(0, 1)] public float fatorX = 0.5f;
    [Range(0, 1)] public float fatorY = 0.3f;

    Transform cam;
    Vector3 inicio, camInicio;

    void Start()
    {
        cam = Camera.main.transform;
        inicio = transform.position;
        camInicio = cam.position;
    }

    void LateUpdate()
    {
        Vector3 d = cam.position - camInicio;
        transform.position = new Vector3(inicio.x + d.x * fatorX, inicio.y + d.y * fatorY, inicio.z);
    }
}
