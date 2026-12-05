using UnityEngine;

public class InimigoPatrulheiro : InimigoBase
{
    public float velocidade = 2f;
    public bool viraNaBeirada = true;

    protected override void Contar(float dt)
    {
        if (EstaNoChao() && (ParedeNaFrente() || (viraNaBeirada && BeiradaNaFrente()))) dir = -dir;
        rb.linearVelocity = new Vector2(dir * velocidade, rb.linearVelocity.y);
    }
}
