using UnityEngine;

public class InimigoSaltador : InimigoBase
{
    public float aguardar = 1.1f;
    public float puloX = 3.5f;
    public float puloY = 11f;
    float contador;

    protected override void Contar(float dt)
    {
        bool g = EstaNoChao();
        if (g && rb.linearVelocity.y <= 0.1f)
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            contador += dt;
            if (jogador != null) dir = jogador.position.x > transform.position.x ? 1 : -1;
            if (anim) anim.SetBool("NoAr", false);
            if (contador >= aguardar)
            {
                contador = 0;
                if (ParedeNaFrente()) dir = -dir;
                rb.linearVelocity = new Vector2(dir * puloX, puloY);
                if (anim) anim.SetBool("NoAr", true);
            }
        }
    }
}
