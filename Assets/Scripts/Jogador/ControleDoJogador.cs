using System;
using UnityEngine;

public enum EstadoDoJogador { Normal, Mach, Derrapagem, CorridaNaParede, Escalada, PancadaNoChao, Deslize, Batida, Dano, Morto, Vitoria, Segurado, DeslizeNaParede }

// controlador do Tofu
[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D), typeof(LeitorDeEntrada))]
public class ControleDoJogador : MonoBehaviour
{
    [Header("Caminhada")]
    public float velocidadeAndando = 6.5f;
    public float aceleracaoAndando = 70f;
    public float freioAndando = 80f;
    public float aceleracaoNoAr = 50f;
    public float velocidadeAgachado = 3f;

    [Header("Mach (corrida)")]
    public float[] velocidadesMach = { 0f, 10.5f, 14.5f, 19f };
    public float aceleracaoMach = 45f;
    public float tempoAteMach2 = 0.9f;
    public float tempoAteMach3 = 1.4f;
    public float passoDeQuedaMach = 0.12f;
    public float freioDerrapagem = 55f;
    public float freioMachNoAr = 30f;

    [Header("Pulo e gravidade")]
    public float velocidadeDoPulo = 17.5f;
    public float gravidade = 48f;
    public float multGravidadeNaQueda = 1.45f;
    public float multGravidadeNoTopo = 0.6f;
    public float quedaMaxima = 24f;
    public float tempoCoyote = 0.1f;
    public float quiquePisada = 13f;
    public float quiquePisadaSegurando = 17f;

    [Header("Habilidades")]
    public float fatorVelocidadeParede = 0.85f;
    public float velocidadeMinParede = 11f;
    public float velocidadeEscalada = 5f;
    public float velocidadeDeslizeParede = 2.5f;
    public float empurraoPuloDeParede = 8f;
    public float travaPuloDeParede = 0.16f;
    public float velocidadePancada = 30f;

    [Header("Colisão")]
    public LayerMask mascaraChao;
    public LayerMask mascaraInimigo;
    public Vector2 tamanhoEmPe = new Vector2(0.72f, 1.05f);
    public Vector2 tamanhoAgachado = new Vector2(0.72f, 0.45f);

    public EstadoDoJogador Estado { get; private set; }
    public int NivelMach { get; private set; }
    public bool NoChao { get; private set; }
    public int Olhando { get; private set; } = 1;
    public Vector2 Velocidade => new Vector2(vx, vy);
    public bool EstaAgachado { get; private set; }
    public bool Invulneravel => tempoInvulneravel > 0f || Estado == EstadoDoJogador.Morto || Estado == EstadoDoJogador.Vitoria;
    public float TempoInvulneravel => tempoInvulneravel;
    // limite de Mach
    public int MachMaximo { get; private set; } = 3;
    float ultimaPancada = -10f;
    public bool DeuPancada => Estado == EstadoDoJogador.PancadaNoChao || Time.time - ultimaPancada < 0.2f;
    public bool NoEscorregadio => chaoEscorregadio != null;
    Escorregadio chaoEscorregadio;
    public LeitorDeEntrada Entrada => entrada;
    // 0..1: progresso até o próximo nível de Mach
    public float ProgressoMach
    {
        get
        {
            if (NivelMach <= 0) return 0f;
            if (NivelMach >= 3) return 1f;
            float precisa = NivelMach == 1 ? tempoAteMach2 : tempoAteMach3;
            return Mathf.Clamp01(tempoMach / precisa);
        }
    }

    public event Action AoPular;
    public event Action<float> AoPousar; // velocidade de impacto
    public event Action<int> AoMudarMach;
    public event Action AoDerrapar;
    public event Action AoCorrerNaParede;
    public event Action AoPousarPancada;
    public event Action AoMachucar;
    public event Action AoMorrer;
    public event Action<Vector2> AoQuebrar;
    public event Action AoBater;
    public event Action AoPisar;

    Rigidbody2D rb;
    BoxCollider2D caixa;
    LeitorDeEntrada entrada;

    float vx, vy;
    float contadorCoyote, tempoNoEstado, tempoMach, tempoDeQueda, tempoInvulneravel;
    bool podeCortarPulo;
    int dirDaParede;
    float tempoTravaPuloDeParede, coyoteDaParede;
    Collider2D escada;
    Vector2 velocidadeDaPlataforma;
    Collider2D plataformaIgnorada;
    float tempoIgnorarPlataforma;
    Vector2 ventoPendente;
    float ventoX;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        caixa = GetComponent<BoxCollider2D>();
        entrada = GetComponent<LeitorDeEntrada>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        if (mascaraChao == 0) mascaraChao = LayerMask.GetMask("Chao", "PlataformaFina");
        if (mascaraInimigo == 0) mascaraInimigo = LayerMask.GetMask("Inimigo");
        DefinirTamanhoDoColisor(tamanhoEmPe);
    }

    void FixedUpdate()
    {
        float dt = Time.fixedDeltaTime;
        tempoInvulneravel -= dt;
        tempoNoEstado += dt;
        AtualizarIgnorarPlataforma(dt);

        bool estavaNoChao = NoChao;
        float impacto = -vy;
        ChecarChao();
        if (NoChao && !estavaNoChao && Estado != EstadoDoJogador.Morto)
        {
            if (AoPousar != null) AoPousar(impacto);
            if (Estado == EstadoDoJogador.PancadaNoChao) PousarPancada();
        }
        if (NoChao) contadorCoyote = tempoCoyote; else contadorCoyote -= dt;

        switch (Estado)
        {
            case EstadoDoJogador.Normal: AtualizarNormal(dt); break;
            case EstadoDoJogador.Mach: AtualizarMach(dt); break;
            case EstadoDoJogador.Derrapagem: AtualizarDerrapagem(dt); break;
            case EstadoDoJogador.CorridaNaParede: AtualizarCorridaNaParede(dt); break;
            case EstadoDoJogador.Escalada: AtualizarEscalada(dt); break;
            case EstadoDoJogador.PancadaNoChao: AtualizarPancada(dt); break;
            case EstadoDoJogador.Deslize: AtualizarDeslize(dt); break;
            case EstadoDoJogador.Batida:
            case EstadoDoJogador.Dano: AtualizarAtordoado(dt); break;
            case EstadoDoJogador.Morto: AplicarGravidade(dt); break;
            case EstadoDoJogador.Vitoria: vx = Mathf.MoveTowards(vx, 0, freioAndando * dt); AplicarGravidade(dt); break;
            case EstadoDoJogador.Segurado: vx = vy = 0; NoChao = false; break;
            case EstadoDoJogador.DeslizeNaParede: AtualizarDeslizeNaParede(dt); break;
        }

        // vento / sucção
        if (Estado != EstadoDoJogador.Morto && Estado != EstadoDoJogador.Segurado)
        {
            ventoX = Mathf.MoveTowards(ventoX, ventoPendente.x, 40f * dt);
            if (ventoPendente.y != 0) vy = Mathf.Clamp(vy + ventoPendente.y * dt, -quedaMaxima, 18f);
        }
        else ventoX = 0;
        ventoPendente = Vector2.zero;

        if (Estado != EstadoDoJogador.Morto && Estado != EstadoDoJogador.Segurado)
        {
            QuebrarNaFrente(dt);
            ChecarInimigos();
            if (vy > 0 && Estado != EstadoDoJogador.CorridaNaParede && Estado != EstadoDoJogador.Escalada && TetoEmCima(0.03f)) vy = 0;
            if (Estado == EstadoDoJogador.Normal && Mathf.Abs(vx) > 0.01f && ParedeNaFrente(vx > 0 ? 1 : -1, 0.02f) != null) vx = 0;
        }

        Vector2 v = new Vector2(vx, vy);
        if (NoChao && Estado != EstadoDoJogador.Morto) v += velocidadeDaPlataforma;
        if (Estado == EstadoDoJogador.Normal || Estado == EstadoDoJogador.Mach || Estado == EstadoDoJogador.Dano) v.x += ventoX;
        rb.linearVelocity = v;
    }

    void AtualizarNormal(float dt)
    {
        float mx = entrada.MoverX;
        EstaAgachado = NoChao && entrada.BaixoSegurado;
        DefinirTamanhoDoColisor(EstaAgachado ? tamanhoAgachado : tamanhoEmPe);
        if (!EstaAgachado && !PodeLevantar()) { EstaAgachado = true; DefinirTamanhoDoColisor(tamanhoAgachado); }

        float max = EstaAgachado ? velocidadeAgachado : velocidadeAndando;
        float acel = NoChao ? (mx != 0 ? aceleracaoAndando : freioAndando) : aceleracaoNoAr;
        tempoTravaPuloDeParede -= dt;
        coyoteDaParede -= dt;
        // largou a parede agorinha e apertou pular
        if (!NoChao && coyoteDaParede > 0 && entrada.PuloGuardado) { PuloDeParede(); return; }
        if (NoChao && NoEscorregadio) acel = mx != 0 ? chaoEscorregadio.aceleracao : chaoEscorregadio.frenagem; // sabão / gelo liso
        if (Mathf.Abs(vx) > max && Mathf.Sign(vx) == Mathf.Sign(mx)) acel = NoChao ? 25f : 6f;
        if (tempoTravaPuloDeParede > 0 && !NoChao) acel = 0;
        vx = Mathf.MoveTowards(vx, mx * max, acel * dt);
        if (mx != 0) Olhando = mx > 0 ? 1 : -1;

        if (TentarEscada()) return;
        if (NoChao && entrada.BaixoSegurado && entrada.PuloGuardado && TentarDescer()) return;
        if (TentarPular()) { }
        CortarPulo();
        if (!NoChao && entrada.BaixoApertado) { EntrarPancada(); return; }
        if (NoChao) entrada.GastarBaixo();

        if (entrada.CorrerSegurado && MachMaximo > 0 && !EstaAgachado && mx != 0 && ParedeNaFrente(mx != 0 ? (mx > 0 ? 1 : -1) : Olhando, 0.06f) == null)
        {
            if (mx != 0) Olhando = mx > 0 ? 1 : -1;
            EntrarMach(Mathf.Max(1, NivelMach));
            return;
        }

        if (!NoChao && vy <= 0.5f && mx != 0 && tempoTravaPuloDeParede <= 0)
        {
            int dir = mx > 0 ? 1 : -1;
            var parede = ParedeNaFrente(dir, 0.08f);
            if (parede != null && parede.GetComponent<Quebravel>() == null) { EntrarDeslizeNaParede(dir); return; }
        }
        AplicarGravidade(dt);
    }

    void EntrarDeslizeNaParede(int dir)
    {
        MudarEstado(EstadoDoJogador.DeslizeNaParede);
        dirDaParede = dir;
        Olhando = -dir;
        vx = 0;
        vy = Mathf.Max(vy, -velocidadeDeslizeParede);
        DefinirMach(0);
    }

    void AtualizarDeslizeNaParede(float dt)
    {
        float mx = entrada.MoverX;
        vx = dirDaParede * 0.5f; // continua encostado
        vy = Mathf.Max(vy - gravidade * 0.5f * dt, -velocidadeDeslizeParede);

        if (entrada.PuloGuardado) { PuloDeParede(); return; }

        bool sair = NoChao
            || ParedeNaFrente(dirDaParede, 0.1f) == null      // acabou a parede
            || (mx != 0 && (mx > 0 ? 1 : -1) != dirDaParede)
            || entrada.BaixoApertado; // soltou de propósito
        if (sair)
        {
            entrada.GastarBaixo();
            MudarEstado(EstadoDoJogador.Normal);
            if (!NoChao) coyoteDaParede = 0.12f;
            vx = -dirDaParede * 1.5f;
            return;
        }
    }

    void PuloDeParede()
    {
        entrada.GastarPulo();
        int longe = -dirDaParede;
        MudarEstado(EstadoDoJogador.Normal);
        Olhando = longe;
        vx = longe * empurraoPuloDeParede;
        tempoTravaPuloDeParede = travaPuloDeParede;
        coyoteDaParede = 0;
        FazerPulo(velocidadeDoPulo);
    }

    void AtualizarMach(float dt)
    {
        EstaAgachado = false;
        DefinirTamanhoDoColisor(tamanhoEmPe);
        if (NivelMach <= 0) { MudarEstado(EstadoDoJogador.Normal); return; }
        float alvo = velocidadesMach[NivelMach];

        // virar no chão = derrapar
        if (NoChao && entrada.MoverX != 0 && Mathf.Sign(entrada.MoverX) != Olhando)
        {
            MudarEstado(EstadoDoJogador.Derrapagem);
            if (AoDerrapar != null) AoDerrapar();
            return;
        }

        // soltou a direção no chão
        if (entrada.MoverX == 0 && NoChao)
        {
            DefinirMach(0);
            MudarEstado(EstadoDoJogador.Normal);
            return;
        }

        float velocidade = Mathf.Abs(vx);
        if (Mathf.Sign(vx) != Olhando && velocidade > 0.1f) velocidade = 0;
        // no ar segurando pro outro lado
        if (!NoChao && entrada.MoverX != 0 && Mathf.Sign(entrada.MoverX) != Olhando)
        {
            velocidade = Mathf.MoveTowards(velocidade, 0, freioMachNoAr * dt);
            vx = velocidade * Olhando;
            if (velocidade <= velocidadeAndando) { DefinirMach(0); MudarEstado(EstadoDoJogador.Normal); return; }
            AplicarGravidade(dt);
            CortarPulo();
            if (entrada.BaixoApertado) EntrarPancada();
            return;
        }
        float desacelera = entrada.CorrerSegurado ? aceleracaoMach * 0.5f : aceleracaoMach * 2f;
        velocidade = Mathf.MoveTowards(velocidade, alvo, (velocidade < alvo ? aceleracaoMach : desacelera) * dt);
        vx = velocidade * Olhando;

        if (NoChao && velocidade >= alvo - 0.2f && NivelMach < 3)
        {
            tempoMach += dt;
            float precisa = NivelMach == 1 ? tempoAteMach2 : tempoAteMach3;
            if (tempoMach >= precisa) DefinirMach(NivelMach + 1);
        }

        // soltar o botão de correr
        if (!entrada.CorrerSegurado)
        {
            tempoDeQueda += dt;
            if (tempoDeQueda >= passoDeQuedaMach)
            {
                tempoDeQueda = 0;
                if (NivelMach <= 1) { DefinirMach(0); MudarEstado(EstadoDoJogador.Normal); return; }
                DefinirMach(NivelMach - 1);
            }
        }
        else tempoDeQueda = 0;

        if (TentarEscada()) return;
        TentarPular();
        CortarPulo();
        if (NoChao && entrada.BaixoSegurado) { MudarEstado(EstadoDoJogador.Deslize); return; }
        if (!NoChao && entrada.BaixoApertado) { EntrarPancada(); return; }

        // parede à frente
        var parede = ParedeNaFrente(Olhando, 0.06f);
        if (parede != null)
        {
            if (NivelMach >= 2 && PodeCorrerNaParede()) { EntrarCorridaNaParede(); return; }
            if (NivelMach >= 2) { Bater(); return; }
            // Mach 1 contra a parede
            DefinirMach(0);
            MudarEstado(EstadoDoJogador.Normal);
            vx = 0;
            return;
        }
        AplicarGravidade(dt);
    }

    void AtualizarDerrapagem(float dt)
    {
        vx = Mathf.MoveTowards(vx, 0, freioDerrapagem * (NoEscorregadio ? chaoEscorregadio.derrapagem : 1f) * dt);
        AplicarGravidade(dt);
        if (Mathf.Abs(vx) < 0.5f || !NoChao)
        {
            if (entrada.MoverX != 0) Olhando = entrada.MoverX > 0 ? 1 : -1;
            if (entrada.CorrerSegurado && NoChao)
            {
                int nv = Mathf.Max(1, NivelMach - 1);
                EntrarMach(nv);
                vx = Olhando * velocidadesMach[1] * 0.7f;
            }
            else { DefinirMach(0); MudarEstado(EstadoDoJogador.Normal); }
            return;
        }
        if (entrada.PuloGuardado && NoChao)
        {
            entrada.GastarPulo();
            Olhando = -Olhando;
            vx = Olhando * velocidadesMach[Mathf.Max(1, NivelMach - 1)];
            FazerPulo(velocidadeDoPulo * 1.05f);
            EntrarMach(Mathf.Max(1, NivelMach - 1));
        }
    }

    void EntrarCorridaNaParede()
    {
        float velocidade = Mathf.Max(Mathf.Abs(vx) * fatorVelocidadeParede, velocidadeMinParede);
        MudarEstado(EstadoDoJogador.CorridaNaParede);
        vx = 0;
        vy = Mathf.Max(vy, velocidade);
        if (AoCorrerNaParede != null) AoCorrerNaParede();
    }

    void AtualizarCorridaNaParede(float dt)
    {
        // mantém encostado na parede
        vx = Olhando * 1f;
        vy = Mathf.Max(vy - gravidade * 0.15f * dt, velocidadeMinParede * 0.7f);

        if (entrada.PuloGuardado)
        {
            // pulo de parede: vira e sai em Mach
            entrada.GastarPulo();
            Olhando = -Olhando;
            EntrarMach(Mathf.Max(2, NivelMach));
            vx = Olhando * velocidadesMach[NivelMach];
            FazerPulo(velocidadeDoPulo);
            return;
        }
        if (!entrada.CorrerSegurado)
        {
            MudarEstado(EstadoDoJogador.Normal);
            DefinirMach(0);
            vx = -Olhando * 2f;
            vy = Mathf.Min(vy, 4f);
            return;
        }
        if (TetoEmCima(0.08f))
        {
            MudarEstado(EstadoDoJogador.Normal);
            DefinirMach(0);
            vx = -Olhando * 3f;
            vy = -2f;
            if (AoBater != null) AoBater();
            return;
        }
        if (ParedeNaFrente(Olhando, 0.12f) == null)
        {
            // chegou ao topo da parede
            EntrarMach(NivelMach);
            vx = Olhando * velocidadesMach[NivelMach];
            vy = 7f;
        }
    }

    void AtualizarEscalada(float dt)
    {
        if (escada == null)
        {
            MudarEstado(EstadoDoJogador.Normal);
            if (entrada.CimaSegurado) vy = 7f;
            return;
        }
        float cx = escada.bounds.center.x;
        var p = rb.position;
        p.x = Mathf.MoveTowards(p.x, cx, 10f * dt);
        rb.position = p;
        vx = 0;
        vy = entrada.MoverY * velocidadeEscalada;
        if (entrada.PuloGuardado)
        {
            entrada.GastarPulo();
            MudarEstado(EstadoDoJogador.Normal);
            vx = entrada.MoverX * velocidadeAndando;
            FazerPulo(velocidadeDoPulo * 0.85f);
            return;
        }
        if (NoChao && entrada.MoverY < 0) MudarEstado(EstadoDoJogador.Normal);
    }

    void EntrarPancada()
    {
        entrada.GastarBaixo();
        MudarEstado(EstadoDoJogador.PancadaNoChao);
        DefinirMach(0);
        vx = 0;
        vy = 4f;
    }

    void AtualizarPancada(float dt)
    {
        vx = entrada.MoverX * 2f;
        if (tempoNoEstado < 0.08f) { vy = 2f; return; }
        vy = -velocidadePancada;
    }

    void PousarPancada()
    {
        ultimaPancada = Time.time;
        if (AoPousarPancada != null) AoPousarPancada();
        MudarEstado(EstadoDoJogador.Normal);
        vy = 5f;
        NoChao = false;
    }

    void AtualizarDeslize(float dt)
    {
        EstaAgachado = true;
        DefinirTamanhoDoColisor(tamanhoAgachado);
        float alvo = NivelMach > 0 ? velocidadesMach[NivelMach] : velocidadeAgachado;
        float velocidade = Mathf.MoveTowards(Mathf.Abs(vx), alvo, 20f * dt);
        vx = velocidade * Olhando;
        AplicarGravidade(dt);

        var parede = ParedeNaFrente(Olhando, 0.06f);
        if (parede != null) { if (NivelMach >= 1) Bater(); else vx = 0; return; }

        bool querSubir = !entrada.BaixoSegurado || !NoChao;
        if (querSubir && PodeLevantar())
        {
            DefinirTamanhoDoColisor(tamanhoEmPe);
            EstaAgachado = false;
            if (entrada.CorrerSegurado && NivelMach > 0) MudarEstado(EstadoDoJogador.Mach);
            else { DefinirMach(0); MudarEstado(EstadoDoJogador.Normal); }
            return;
        }
        if (NoChao && entrada.PuloGuardado && PodeLevantar())
        {
            DefinirTamanhoDoColisor(tamanhoEmPe);
            EstaAgachado = false;
            MudarEstado(NivelMach > 0 ? EstadoDoJogador.Mach : EstadoDoJogador.Normal);
            TentarPular();
        }
    }

    void AtualizarAtordoado(float dt)
    {
        AplicarGravidade(dt);
        float dur = Estado == EstadoDoJogador.Dano ? 0.45f : 0.3f;
        if (NoChao) vx = Mathf.MoveTowards(vx, 0, 30f * dt);
        if (tempoNoEstado >= dur && (NoChao || tempoNoEstado > 0.8f)) MudarEstado(EstadoDoJogador.Normal);
    }

    bool TentarPular()
    {
        if (!entrada.PuloGuardado || contadorCoyote <= 0f) return false;
        entrada.GastarPulo();
        float v = velocidadeDoPulo * (NivelMach >= 3 ? 1.08f : 1f);
        FazerPulo(v);
        return true;
    }

    void FazerPulo(float velocidadeInicial)
    {
        vy = velocidadeInicial;
        NoChao = false;
        contadorCoyote = 0f;
        podeCortarPulo = true;
        if (AoPular != null) AoPular();
    }

    void CortarPulo()
    {
        if (podeCortarPulo && !entrada.PuloSegurado && vy > 0)
        {
            vy *= 0.5f;
            podeCortarPulo = false;
        }
        if (vy <= 0) podeCortarPulo = false;
    }

    void AplicarGravidade(float dt)
    {
        if (NoChao && vy <= 0) { vy = 0; return; }
        float g = gravidade;
        if (vy < 0) g *= multGravidadeNaQueda;
        else if (Mathf.Abs(vy) < 2.5f && entrada.PuloSegurado) g *= multGravidadeNoTopo;
        vy = Mathf.Max(vy - g * dt, -quedaMaxima);
    }

    void EntrarMach(int nivel)
    {
        if (MachMaximo <= 0) { MudarEstado(EstadoDoJogador.Normal); return; }
        if (Estado != EstadoDoJogador.Mach) tempoMach = 0;
        MudarEstado(EstadoDoJogador.Mach);
        DefinirMach(Mathf.Clamp(nivel, 1, 3));
        tempoDeQueda = 0;
    }

    void DefinirMach(int nivel)
    {
        nivel = Mathf.Min(nivel, MachMaximo);
        if (nivel == NivelMach) return;
        NivelMach = nivel;
        tempoMach = 0;
        if (AoMudarMach != null) AoMudarMach(nivel);
    }

    void Bater()
    {
        MudarEstado(EstadoDoJogador.Batida);
        DefinirMach(0);
        vx = -Olhando * 4f;
        vy = 6f;
        NoChao = false;
        if (AoBater != null) AoBater();
    }

    bool TentarEscada()
    {
        if (escada != null && (entrada.CimaSegurado || (entrada.BaixoSegurado && !NoChao)))
        {
            MudarEstado(EstadoDoJogador.Escalada);
            DefinirMach(0);
            return true;
        }
        return false;
    }

    bool TentarDescer()
    {
        var acerto = Physics2D.BoxCast(CentroDosPes(), new Vector2(caixa.size.x * 0.9f, 0.05f), 0, Vector2.down, 0.1f, LayerMask.GetMask("PlataformaFina"));
        if (acerto.collider == null) return false;
        entrada.GastarPulo();
        plataformaIgnorada = acerto.collider;
        Physics2D.IgnoreCollision(caixa, plataformaIgnorada, true);
        tempoIgnorarPlataforma = 0.3f;
        NoChao = false;
        vy = -2f;
        return true;
    }

    void AtualizarIgnorarPlataforma(float dt)
    {
        if (plataformaIgnorada == null) return;
        tempoIgnorarPlataforma -= dt;
        if (tempoIgnorarPlataforma <= 0)
        {
            Physics2D.IgnoreCollision(caixa, plataformaIgnorada, false);
            plataformaIgnorada = null;
        }
    }

    void MudarEstado(EstadoDoJogador s)
    {
        Estado = s;
        tempoNoEstado = 0;
    }

    public void Quicar(float velocidadeInicial, bool manterMach = true)
    {
        if (Estado == EstadoDoJogador.Morto) return;
        if (Estado == EstadoDoJogador.PancadaNoChao || Estado == EstadoDoJogador.Escalada || Estado == EstadoDoJogador.Deslize)
            MudarEstado(manterMach && NivelMach > 0 ? EstadoDoJogador.Mach : EstadoDoJogador.Normal);
        if (Estado == EstadoDoJogador.CorridaNaParede || Estado == EstadoDoJogador.Segurado || Estado == EstadoDoJogador.DeslizeNaParede) MudarEstado(NivelMach > 0 ? EstadoDoJogador.Mach : EstadoDoJogador.Normal);
        vy = velocidadeInicial;
        NoChao = false;
        contadorCoyote = 0;
        podeCortarPulo = false;
    }

    public void LevarDano(Vector2 de)
    {
        if (Invulneravel) return;
        tempoInvulneravel = 1.5f;
        DefinirMach(0);
        MudarEstado(EstadoDoJogador.Dano);
        float dir = Mathf.Sign(transform.position.x - de.x);
        if (dir == 0) dir = -Olhando;
        vx = dir * 6f;
        vy = 9f;
        NoChao = false;
        if (AoMachucar != null) AoMachucar();
        if (GerenciadorDaFase.Instancia != null) GerenciadorDaFase.Instancia.JogadorApanhou();
    }

    public void Matar()
    {
        if (Estado == EstadoDoJogador.Morto || Estado == EstadoDoJogador.Vitoria) return;
        DefinirMach(0);
        MudarEstado(EstadoDoJogador.Morto);
        vx = 0;
        vy = 14f;
        caixa.enabled = false;
        if (AoMorrer != null) AoMorrer();
        if (GerenciadorDaFase.Instancia != null) GerenciadorDaFase.Instancia.JogadorMorreu();
    }

    public void Renascer(Vector3 posicao)
    {
        transform.position = posicao;
        rb.position = posicao;
        caixa.enabled = true;
        vx = vy = 0;
        DefinirMach(0);
        MudarEstado(EstadoDoJogador.Normal);
        tempoInvulneravel = 1.2f;
        escada = null;
    }

    public void Vencer()
    {
        DefinirMach(0);
        MudarEstado(EstadoDoJogador.Vitoria);
        entrada.Ativado = false;
    }

    public void DefinirEntradaAtiva(bool ligado)
    {
        entrada.Ativado = ligado;
    }

    public void DefinirMachMaximo(int max)
    {
        MachMaximo = Mathf.Clamp(max, 0, 3);
        if (NivelMach > MachMaximo) DefinirMach(MachMaximo);
        if (MachMaximo == 0 && Estado == EstadoDoJogador.Mach) MudarEstado(EstadoDoJogador.Normal);
    }

    public void SomarVento(Vector2 empurrao)
    {
        ventoPendente += empurrao;
    }

    // prende o jogador num ponto
    public void Segurar()
    {
        if (Estado == EstadoDoJogador.Morto) return;
        MudarEstado(EstadoDoJogador.Segurado);
        vx = vy = 0;
        EstaAgachado = true;
        entrada.GastarPulo();
    }

    public void MovimentoSegurado(Vector2 pos) { rb.position = pos; transform.position = pos; }

    // lança o jogador
    public void Lancar(Vector2 velocidadeInicial, int mach)
    {
        if (Estado == EstadoDoJogador.Morto) return;
        EstaAgachado = false;
        DefinirTamanhoDoColisor(tamanhoEmPe);
        NoChao = false;
        contadorCoyote = 0;
        podeCortarPulo = false;
        if (Mathf.Abs(velocidadeInicial.x) > 1f && mach > 0 && MachMaximo > 0)
        {
            Olhando = velocidadeInicial.x > 0 ? 1 : -1;
            EntrarMach(Mathf.Min(mach, MachMaximo));
        }
        else MudarEstado(EstadoDoJogador.Normal);
        vx = velocidadeInicial.x;
        vy = velocidadeInicial.y;
    }

    Vector2 CentroDosPes()
    {
        return (Vector2)transform.position + new Vector2(caixa.offset.x, 0.02f);
    }

    void ChecarChao()
    {
        NoChao = false;
        chaoEscorregadio = null;
        velocidadeDaPlataforma = Vector2.zero;
        if (!caixa.enabled || vy > 0.01f) return;
        Vector2 tamanho = new Vector2(caixa.size.x * 0.92f, 0.1f);
        Vector2 origem = (Vector2)transform.position + new Vector2(caixa.offset.x, 0.1f);
        var acertos = Physics2D.BoxCastAll(origem, tamanho, 0, Vector2.down, 0.14f, mascaraChao);
        foreach (var acerto in acertos)
        {
            if (acerto.collider == plataformaIgnorada || acerto.collider.isTrigger) continue;
            if (acerto.normal.y < 0.6f) continue;
            NoChao = true;
            var pm = acerto.collider.GetComponentInParent<PlataformaMovel>();
            if (pm != null) velocidadeDaPlataforma = pm.Velocidade;
            var rolha = acerto.collider.GetComponentInParent<Rolha>();
            if (rolha != null) velocidadeDaPlataforma = rolha.Velocidade;
            var esteira = acerto.collider.GetComponentInParent<Esteira>();
            if (esteira != null) velocidadeDaPlataforma = new Vector2(esteira.velocidade, 0);
            chaoEscorregadio = acerto.collider.GetComponentInParent<Escorregadio>();
            break;
        }

        // racha todo gelo fino que estiver embaixo do pe
        if (NoChao)
        {
            foreach (var acerto in acertos)
            {
                var gelo = acerto.collider.GetComponent<PlataformaQueRacha>();
                if (gelo != null) gelo.Pisar();
            }
        }
    }

    Collider2D ParedeNaFrente(int dir, float dist)
    {
        var b = caixa.bounds;
        // ignora os 0.15 de baixo
        Vector2 tamanho = new Vector2(0.05f, b.size.y - 0.17f);
        Vector2 origem = new Vector2(dir > 0 ? b.max.x - 0.03f : b.min.x + 0.03f, b.min.y + 0.15f + tamanho.y * 0.5f);
        var acerto = Physics2D.BoxCast(origem, tamanho, 0, Vector2.right * dir, dist, LayerMask.GetMask("Chao"));
        if (acerto.collider == null || acerto.collider.isTrigger) return null;
        if (Mathf.Abs(acerto.normal.x) < 0.7f) return null;
        return acerto.collider;
    }

    bool PodeCorrerNaParede()
    {
        var parede = ParedeNaFrente(Olhando, 0.06f);
        return parede != null && parede.GetComponent<Quebravel>() == null && !TetoEmCima(0.3f);
    }

    bool TetoEmCima(float dist)
    {
        var b = caixa.bounds;
        var acerto = Physics2D.BoxCast(new Vector2(b.center.x, b.max.y - 0.03f), new Vector2(b.size.x * 0.8f, 0.05f), 0, Vector2.up, dist, LayerMask.GetMask("Chao"));
        return acerto.collider != null && !acerto.collider.isTrigger;
    }

    bool PodeLevantar()
    {
        Vector2 centro = (Vector2)transform.position + new Vector2(0, tamanhoEmPe.y * 0.5f + 0.02f);
        var acerto = Physics2D.OverlapBox(centro, new Vector2(tamanhoEmPe.x * 0.9f, tamanhoEmPe.y - 0.06f), 0, LayerMask.GetMask("Chao"));
        return acerto == null || acerto == caixa;
    }

    void DefinirTamanhoDoColisor(Vector2 tamanho)
    {
        if (caixa.size == tamanho) return;
        caixa.size = tamanho;
        caixa.offset = new Vector2(0, tamanho.y * 0.5f);
    }

    void QuebrarNaFrente(float dt)
    {
        var b = caixa.bounds;
        // horizontal (Mach, slide, wall-run não)
        if (Estado == EstadoDoJogador.Mach || Estado == EstadoDoJogador.Deslize)
        {
            float dist = Mathf.Abs(vx) * dt + 0.12f;
            // cobre a altura inteira do corpo
            var acertos = Physics2D.BoxCastAll(b.center + new Vector3(0, 0.06f), new Vector2(0.05f, b.size.y), 0, Vector2.right * Olhando, b.extents.x + dist, LayerMask.GetMask("Chao"));
            foreach (var h in acertos) TentarQuebrar(h.collider, false);
        }
        // para cima no wall-run
        if (Estado == EstadoDoJogador.CorridaNaParede)
        {
            var acertos = Physics2D.BoxCastAll(b.center, new Vector2(b.size.x * 0.8f, 0.05f), 0, Vector2.up, b.extents.y + vy * dt + 0.12f, LayerMask.GetMask("Chao"));
            foreach (var h in acertos) TentarQuebrar(h.collider, false);
            var lado = Physics2D.BoxCastAll(b.center, new Vector2(0.05f, b.size.y * 0.8f), 0, Vector2.right * Olhando, b.extents.x + 0.2f, LayerMask.GetMask("Chao"));
            foreach (var h in lado) TentarQuebrar(h.collider, false);
        }
        // para baixo no ground pound
        if (Estado == EstadoDoJogador.PancadaNoChao && vy < 0)
        {
            var acertos = Physics2D.BoxCastAll(b.center, new Vector2(b.size.x * 0.9f, 0.05f), 0, Vector2.down, b.extents.y + Mathf.Abs(vy) * dt + 0.15f, LayerMask.GetMask("Chao"));
            foreach (var h in acertos) TentarQuebrar(h.collider, true);
        }
    }

    void TentarQuebrar(Collider2D col, bool pancada)
    {
        if (col == null) return;
        var br = col.GetComponent<Quebravel>();
        if (br == null || !br.PodeQuebrar(NivelMach, pancada)) return;
        Vector2 p = col.bounds.center;
        br.Quebrar();
        if (AoQuebrar != null) AoQuebrar(p);
    }

    void ChecarInimigos()
    {
        if (!caixa.enabled) return;
        var b = caixa.bounds;
        var acertos = Physics2D.OverlapBoxAll(b.center, b.size + new Vector3(0.1f, 0.1f), 0, mascaraInimigo);
        foreach (var h in acertos)
        {
            var inimigo = h.GetComponentInParent<InimigoBase>();
            if (inimigo == null || inimigo.EstaMorto) continue;

            bool atacando = Estado == EstadoDoJogador.Mach || Estado == EstadoDoJogador.Deslize || Estado == EstadoDoJogador.CorridaNaParede;
            if (Estado == EstadoDoJogador.PancadaNoChao)
            {
                inimigo.Derrotar(transform.position);
                Quicar(quiquePisada * 0.8f, false);
                if (AoPisar != null) AoPisar();
            }
            else if (atacando && NivelMach >= inimigo.machPraDerrotar)
            {
                inimigo.Derrotar(transform.position);
            }
            else if (vy < 0.5f && b.min.y > h.bounds.center.y - 0.05f)
            {
                if (inimigo.pisavel) inimigo.Derrotar(transform.position);
                Quicar(entrada.PuloSegurado ? quiquePisadaSegurando : quiquePisada);
                if (AoPisar != null) AoPisar();
            }
            else if (inimigo.perigoso)
            {
                LevarDano(h.bounds.center);
            }
        }
    }

    void OnTriggerEnter2D(Collider2D outro)
    {
        if (outro.CompareTag("Escada")) escada = outro;
    }

    void OnTriggerStay2D(Collider2D outro)
    {
        if (escada == null && outro.CompareTag("Escada")) escada = outro;
    }

    void OnTriggerExit2D(Collider2D outro)
    {
        if (outro == escada) escada = null;
    }
}
