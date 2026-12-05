using UnityEngine;

public class AnimadorDoJogador : MonoBehaviour
{
    public Transform visual;
    public SpriteRenderer renderizador;
    public Animator animador;

    public enum TipoDeAnim { Parado, Andando, Correndo, Mach3, Pulo, Queda, Derrapagem, CorridaNaParede, Escalada, Pancada, Deslize, Agachado, Dano, Vitoria }

                    
    ControleDoJogador jog;
    Vector2 amasso = Vector2.one;
    float tempoDoRastro, tempoDoPasso, tempoDaPoeira;
    TipoDeAnim atual = (TipoDeAnim)(-1);

    void Awake()
    {
        jog = GetComponent<ControleDoJogador>();
        if (visual == null) visual = transform.Find("Visual");
        if (renderizador == null) renderizador = visual.GetComponent<SpriteRenderer>();
        if (animador == null) animador = visual.GetComponent<Animator>();
    }

    void OnEnable()
    {
        jog.AoPular += QuandoPular;
        jog.AoPousar += QuandoPousar;
        jog.AoMudarMach += QuandoMudarMach;
        jog.AoDerrapar += QuandoDerrapar;
        jog.AoCorrerNaParede += QuandoCorrerNaParede;
        jog.AoPousarPancada += QuandoPousarPancada;
        jog.AoMachucar += QuandoMachucar;
        jog.AoMorrer += QuandoMorrer;
        jog.AoQuebrar += QuandoQuebrar;
        jog.AoBater += QuandoBater;
        jog.AoPisar += QuandoPisar;
    }

    void OnDisable()
    {
        jog.AoPular -= QuandoPular;
        jog.AoPousar -= QuandoPousar;
        jog.AoMudarMach -= QuandoMudarMach;
        jog.AoDerrapar -= QuandoDerrapar;
        jog.AoCorrerNaParede -= QuandoCorrerNaParede;
        jog.AoPousarPancada -= QuandoPousarPancada;
        jog.AoMachucar -= QuandoMachucar;
        jog.AoMorrer -= QuandoMorrer;
        jog.AoQuebrar -= QuandoQuebrar;
        jog.AoBater -= QuandoBater;
        jog.AoPisar -= QuandoPisar;
        GerenciadorDeAudio.DefinirLoop(null);
    }

    void Update()
    {
        var v = jog.Velocidade;
        TipoDeAnim a = EscolherAnim(v);
        if (animador != null && animador.runtimeAnimatorController != null)
        {
            animador.SetInteger("Animacao", (int)a);
            animador.SetInteger("Mach", jog.NivelMach);
            animador.SetBool("NoChao", jog.NoChao);
            animador.SetFloat("VelX", Mathf.Abs(v.x));
            animador.SetFloat("VelY", v.y);
            animador.speed = (a == TipoDeAnim.Correndo || a == TipoDeAnim.Andando) ? Mathf.Clamp(Mathf.Abs(v.x) / 8f, 0.6f, 2f) : 1f;
        }
        atual = a;

        // squash & stretch volta ao normal
        amasso = Vector2.Lerp(amasso, Vector2.one, 14f * Time.deltaTime);
        Vector2 extra = Vector2.one;
        if (jog.Estado == EstadoDoJogador.PancadaNoChao && v.y < 0) extra = new Vector2(0.8f, 1.2f);
        else if (jog.NivelMach >= 3 && jog.NoChao) extra = new Vector2(1.08f, 0.94f);
        visual.localScale = new Vector3(amasso.x * extra.x * jog.Olhando, amasso.y * extra.y, 1);
        if (jog.Estado == EstadoDoJogador.CorridaNaParede)
        {
            // gira 90° para os pés ficarem na parede
            visual.localRotation = Quaternion.Euler(0, 0, 90f * jog.Olhando);
            visual.localPosition = new Vector3(jog.Olhando * 0.36f, 0.5f, 0);
        }
        else
        {
            visual.localRotation = Quaternion.identity;
            visual.localPosition = Vector3.zero;
        }

        // piscar quando invulnerável
        if (renderizador != null)
        {
            bool piscar = jog.TempoInvulneravel > 0 && jog.Estado != EstadoDoJogador.Morto && Mathf.Repeat(Time.time * 16f, 1f) < 0.5f;
            renderizador.enabled = !piscar;
            renderizador.color = jog.NivelMach >= 3 && Mathf.Repeat(Time.time * 10f, 1f) < 0.5f ? new Color(1f, 0.85f, 0.75f) : Color.white;
        }

        // rastro (afterimage) em Mach 3
        if (jog.NivelMach >= 3 || jog.Estado == EstadoDoJogador.CorridaNaParede)
        {
            tempoDoRastro -= Time.deltaTime;
            if (tempoDoRastro <= 0)
            {
                tempoDoRastro = 0.045f;
                Efeitos.Rastro(renderizador, visual, jog.NivelMach >= 3 ? new Color(1f, 0.35f, 0.3f, 0.6f) : new Color(1f, 0.9f, 0.4f, 0.5f));
            }
        }

        // poeira e passos
        if (jog.NoChao && Mathf.Abs(v.x) > 1f && (jog.Estado == EstadoDoJogador.Normal || jog.Estado == EstadoDoJogador.Mach))
        {
            tempoDoPasso -= Time.deltaTime * Mathf.Abs(v.x);
            if (tempoDoPasso <= 0)
            {
                tempoDoPasso = 2.2f;
                GerenciadorDeAudio.Tocar("passo", Random.Range(0.9f, 1.15f), 0.35f);
            }
            if (jog.NivelMach >= 2)
            {
                tempoDaPoeira -= Time.deltaTime;
                if (tempoDaPoeira <= 0) { tempoDaPoeira = 0.07f; Efeitos.Poeira(transform.position - new Vector3(jog.Olhando * 0.3f, 0), -jog.Olhando); }
            }
        }
        if (jog.Estado == EstadoDoJogador.DeslizeNaParede)
        {
            // poeirinha raspando na parede
            tempoDaPoeira -= Time.deltaTime;
            if (tempoDaPoeira <= 0) { tempoDaPoeira = 0.09f; Efeitos.Poeira(transform.position + new Vector3(-jog.Olhando * 0.4f, 0.9f), jog.Olhando); }
        }
        if (jog.Estado == EstadoDoJogador.Derrapagem && jog.NoChao)
        {
            tempoDaPoeira -= Time.deltaTime;
            if (tempoDaPoeira <= 0) { tempoDaPoeira = 0.05f; Efeitos.Poeira(transform.position + new Vector3(jog.Olhando * 0.3f, 0), jog.Olhando); }
        }

        GerenciadorDeAudio.DefinirLoop(jog.NivelMach >= 3 && jog.Estado != EstadoDoJogador.Morto ? "mach_continuo" : null, 0.35f);
    }

    TipoDeAnim EscolherAnim(Vector2 v)
    {
        switch (jog.Estado)
        {
            case EstadoDoJogador.Derrapagem: return TipoDeAnim.Derrapagem;
            case EstadoDoJogador.CorridaNaParede: return TipoDeAnim.CorridaNaParede;
            case EstadoDoJogador.Escalada: return TipoDeAnim.Escalada;
            case EstadoDoJogador.PancadaNoChao: return TipoDeAnim.Pancada;
            case EstadoDoJogador.Deslize: return jog.NivelMach > 0 ? TipoDeAnim.Deslize : TipoDeAnim.Agachado;
            case EstadoDoJogador.Dano:
            case EstadoDoJogador.Batida:
            case EstadoDoJogador.Morto: return TipoDeAnim.Dano;
            case EstadoDoJogador.Segurado: return TipoDeAnim.Agachado;
            case EstadoDoJogador.Vitoria: return jog.NoChao ? TipoDeAnim.Vitoria : TipoDeAnim.Pulo;
        }
        if (!jog.NoChao) return v.y > 0 ? TipoDeAnim.Pulo : TipoDeAnim.Queda;
        if (jog.EstaAgachado) return TipoDeAnim.Agachado;
        if (jog.Estado == EstadoDoJogador.Mach) return jog.NivelMach >= 3 ? TipoDeAnim.Mach3 : TipoDeAnim.Correndo;
        return Mathf.Abs(v.x) > 0.3f ? TipoDeAnim.Andando : TipoDeAnim.Parado;
    }

    void QuandoPular()
    {
        amasso = new Vector2(0.75f, 1.3f);
        GerenciadorDeAudio.Tocar("pulo", Random.Range(0.95f, 1.05f));
        Efeitos.Poeira(transform.position, 0);
    }

    void QuandoPousar(float impacto)
    {
        if (impacto < 4f) return;
        float k = Mathf.Clamp01(impacto / 25f);
        amasso = new Vector2(1f + 0.4f * k, 1f - 0.35f * k);
        GerenciadorDeAudio.Tocar("pouso", 1f, 0.4f + 0.6f * k);
        Efeitos.Poeira(transform.position + Vector3.left * 0.3f, -1);
        Efeitos.Poeira(transform.position + Vector3.right * 0.3f, 1);
    }

    void QuandoMudarMach(int nivel)
    {
        if (nivel <= 0) return;
        GerenciadorDeAudio.Tocar("mach" + Mathf.Clamp(nivel, 1, 3));
        if (nivel >= 3) CameraSegueJogador.Tremer(0.12f, 0.15f);
        if (nivel >= 2) Efeitos.Anel(transform.position + Vector3.up * 0.5f, nivel >= 3 ? new Color(1f, 0.4f, 0.3f) : new Color(1f, 0.85f, 0.3f));
    }

    void QuandoDerrapar()
    {
        GerenciadorDeAudio.Tocar("derrapagem");
    }
    void QuandoCorrerNaParede() { GerenciadorDeAudio.Tocar("corrida_na_parede"); amasso = new Vector2(0.8f, 1.2f); }
    void QuandoBater() { GerenciadorDeAudio.Tocar("batida"); CameraSegueJogador.Tremer(0.15f, 0.15f); amasso = new Vector2(1.3f, 0.7f); }
    void QuandoPisar() { GerenciadorDeAudio.Tocar("pisada"); amasso = new Vector2(1.3f, 0.75f); }

    void QuandoPousarPancada()
    {
        GerenciadorDeAudio.Tocar("pancada");
        CameraSegueJogador.Tremer(0.3f, 0.25f);
        amasso = new Vector2(1.5f, 0.6f);
        Efeitos.OndaDeChoque(transform.position);
    }

    void QuandoQuebrar(Vector2 em)
    {
        GerenciadorDeAudio.Tocar("quebra", Random.Range(0.9f, 1.1f));
        CameraSegueJogador.Tremer(0.12f, 0.1f);
        PausaDeImpacto.Fazer(0.035f);
    }

    void QuandoMachucar()
    {
        GerenciadorDeAudio.Tocar("dano");
        CameraSegueJogador.Tremer(0.25f, 0.2f);
        PausaDeImpacto.Fazer(0.08f);
    }

    void QuandoMorrer()
    {
        GerenciadorDeAudio.Tocar("morte");
        GerenciadorDeAudio.DefinirLoop(null);
        CameraSegueJogador.Tremer(0.3f, 0.3f);
    }
}
