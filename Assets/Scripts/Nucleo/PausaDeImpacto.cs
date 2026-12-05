using UnityEngine;

public class PausaDeImpacto : MonoBehaviour
{
    static PausaDeImpacto instancia;

    [SerializeField] float escalaDeTempoCongelada = 0.05f;

    float ate;

    void Awake()
    {
        instancia = this;
    }

    void OnDestroy()
    {
        if (instancia != this) return;
        instancia = null;
        if (ate > 0 && !MenuDePausa.EstaPausado) Time.timeScale = 1f;
    }

    public static void Fazer(float segundos)
    {
        if (instancia == null || MenuDePausa.EstaPausado) return;
        instancia.ate = Mathf.Max(instancia.ate, Time.unscaledTime + segundos);
        Time.timeScale = instancia.escalaDeTempoCongelada;
    }

    void Update()
    {
        if (ate > 0 && Time.unscaledTime >= ate)
        {
            ate = 0;
            if (!MenuDePausa.EstaPausado) Time.timeScale = 1f;
        }
    }
}
