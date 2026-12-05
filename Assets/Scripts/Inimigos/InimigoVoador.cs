using UnityEngine;

public class InimigoVoador : InimigoBase
{
    public float alcance = 3f;
    public float velocidade = 2f;
    public float amplitudeDaOnda = 0.6f;
    Vector2 origem;
    float t;

    protected override void Awake()
    {
        base.Awake();
        rb.bodyType = RigidbodyType2D.Kinematic;
        origem = rb.position;
    }

    protected override void Contar(float dt)
    {
        t += dt;
        float x = Mathf.Sin(t * velocidade / Mathf.Max(0.5f, alcance)) * alcance;
        float antX = rb.position.x - origem.x;
        dir = x > antX ? 1 : -1;
        rb.MovePosition(origem + new Vector2(x, Mathf.Sin(t * 4f) * amplitudeDaOnda));
    }
}
