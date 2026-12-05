using System.Collections;
using UnityEngine;

// plataforma
[RequireComponent(typeof(Rigidbody2D))]
public class PlataformaMovel : MonoBehaviour
{
    public Vector2 desloc = new Vector2(4, 0);
    public float velocidade = 3f;
    public Vector2 Velocidade { get; private set; }

    Rigidbody2D rb;
    Vector2 a, b;
    float t;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        a = rb.position;
        b = a + desloc;
    }

    void FixedUpdate()
    {
        float tam = Mathf.Max(0.01f, desloc.magnitude);
        t += Time.fixedDeltaTime * velocidade / tam;
        float k = (1 - Mathf.Cos(t * Mathf.PI)) * 0.5f; // vai e volta suave
        Vector2 proximo = Vector2.Lerp(a, b, k);
        Velocidade = (proximo - rb.position) / Time.fixedDeltaTime;
        rb.MovePosition(proximo);
    }
}
