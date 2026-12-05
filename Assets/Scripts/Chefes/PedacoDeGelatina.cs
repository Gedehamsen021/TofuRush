using System.Collections;
using UnityEngine;

// um pedaço da Madame Gelatina
[RequireComponent(typeof(Rigidbody2D))]
public class PedacoDeGelatina : MonoBehaviour, IParteDoChefeOuvinte
{
    public Sprite[] quadrosGrande;
    public Sprite[] quadrosMedia;
    public Sprite[] quadrosPequena;
    public Sprite grandeCongelada;
    public Sprite grandeAmassada;

    public int tamanho { get; private set; } = 3;
    static int proximoSerial;
    int serial;

    ChefeGelatina chefe;
    Rigidbody2D rb;
    BoxCollider2D solido;
    BoxCollider2D areaDeDano;
    SpriteRenderer sr;
    int vida;
    bool congelada, deslizando, ocupada, noChao, estavaNoChao;
    float tempoDoPulo, tempoDeJuntar, dirDeslize, esperaDoToque;

    public bool Congelada => congelada;
    public bool Pousou { get; private set; }
    int batidasNaParede;
    float velocidadeDeslize;

    public void Iniciar(ChefeGelatina dono, int s, Vector2 velocidadeInicial)
    {
        chefe = dono;
        serial = proximoSerial++;
        tamanho = s;
        rb = GetComponent<Rigidbody2D>();
        solido = GetComponent<BoxCollider2D>();
        sr = GetComponentInChildren<SpriteRenderer>();
        areaDeDano = GetComponentInChildren<ParteDoChefe>().GetComponent<BoxCollider2D>();
        GetComponentInChildren<ParteDoChefe>().dono = this;
        vida = s == 3 ? 3 : 1;
        esperaDoToque = 0.5f;
        float w = s == 3 ? 2.6f : s == 2 ? 1.6f : 0.8f;
        float h = s == 3 ? 2.0f : s == 2 ? 1.2f : 0.65f;
        solido.size = new Vector2(w, h);
        solido.offset = new Vector2(0, h / 2);
        areaDeDano.size = new Vector2(w + 0.1f, h + 0.1f);
        areaDeDano.offset = solido.offset;
        sr.sprite = Quadros[0];
        rb.linearVelocity = velocidadeInicial;
        tempoDoPulo = Random.Range(0.6f, 1.2f);
    }

    Sprite[] Quadros => tamanho == 3 ? quadrosGrande : tamanho == 2 ? quadrosMedia : quadrosPequena;

    void FixedUpdate()
    {
        if (chefe == null || chefe.Derrotado) return;
        esperaDoToque -= Time.fixedDeltaTime;
        estavaNoChao = noChao;
        noChao = Physics2D.Raycast(transform.position + Vector3.up * 0.1f, Vector2.down, 0.2f, LayerMask.GetMask("Chao")).collider != null;
        if (noChao && !estavaNoChao && rb.linearVelocity.y <= 0.1f) Pousar();

        if (deslizando)
        {
            rb.linearVelocity = new Vector2(dirDeslize * velocidadeDeslize, rb.linearVelocity.y);
            float x = transform.position.x;
            if ((dirDeslize < 0 && x < chefe.arenaMinX + 1.5f) || (dirDeslize > 0 && x > chefe.arenaMaxX - 1.5f))
            {
                // bate na parede e volta mais rápido
                dirDeslize = -dirDeslize;
                batidasNaParede++;
                velocidadeDeslize = Mathf.Min(velocidadeDeslize + 2.5f, 20f);
                GerenciadorDeAudio.Tocar("batida", 0.6f);
                CameraSegueJogador.Tremer(0.25f, 0.18f);
                var parede = new Vector3(dirDeslize > 0 ? chefe.arenaMinX : chefe.arenaMaxX, transform.position.y + 1f);
                Efeitos.Pedacos(parede, new Color(0.8f, 0.95f, 1f), 8);
                Efeitos.OndaDeChoque(new Vector3(parede.x, transform.position.y));
            }
            return;
        }
        if (ocupada || congelada) { if (noChao) rb.linearVelocity = new Vector2(0, rb.linearVelocity.y); return; }

        if (noChao) rb.linearVelocity = new Vector2(Mathf.MoveTowards(rb.linearVelocity.x, 0, 30f * Time.fixedDeltaTime), rb.linearVelocity.y);
        tempoDoPulo -= Time.fixedDeltaTime;
        if (noChao && tempoDoPulo <= 0) Pular();

        if (tamanho == 1) TentarJuntar();
    }

    void Update()
    {
        if (sr == null || congelada) return;
        // gelatina balança
        float t = Time.time * (tamanho == 1 ? 14f : 9f) + transform.position.x;
        float balanco = noChao ? Mathf.Sin(t) * 0.05f : 0f;
        float estica = noChao ? 0f : Mathf.Clamp(rb.linearVelocity.y * 0.02f, -0.15f, 0.2f);
        sr.transform.localScale = new Vector3(1f + balanco - estica, 1f - balanco + estica, 1);
        var quadros = Quadros;
        sr.sprite = ocupada && tamanho == 3 && grandeAmassada ? grandeAmassada : quadros[(int)(Time.time * 4f) % quadros.Length];
    }

    void Pular()
    {
        float dir = Mathf.Sign(chefe.transform.position.x - transform.position.x);
        var p = FindAnyObjectByType<ControleDoJogador>();
        if (p != null) dir = Mathf.Sign(p.transform.position.x - transform.position.x);
        // pulos altos e longos
        bool grande = Random.value < 0.3f;
        float cima = (tamanho == 3 ? 17f : tamanho == 2 ? 14.5f : 12f) * (grande ? 1.25f : 1f);
        float lado = tamanho == 3 ? 7.5f : tamanho == 2 ? 8.5f : 9f;
        if (p != null) lado = Mathf.Max(lado, Mathf.Min(Mathf.Abs(p.transform.position.x - transform.position.x) * 0.9f, lado * 1.5f));
        rb.linearVelocity = new Vector2(dir * lado * Random.Range(0.85f, 1.15f), cima);
        tempoDoPulo = tamanho == 3 ? 1.25f : tamanho == 2 ? 0.9f : 0.65f;
        GerenciadorDeAudio.Tocar("gelatina_treme", tamanho == 3 ? 0.8f : tamanho == 2 ? 1.1f : 1.5f, 0.6f);
    }

    void Pousar()
    {
        Pousou = true;
        if (tamanho == 3)
        {
            CameraSegueJogador.Tremer(0.2f, 0.2f);
            Efeitos.OndaDeChoque(transform.position);
            GerenciadorDeAudio.Tocar("pancada", 0.8f, 0.6f);
            if (!congelada) chefe.OndasDeGelatina(transform.position);
        }
    }

    public void AoTocarParte(ParteDoChefe parte, ControleDoJogador p)
    {
        if (chefe == null || chefe.Derrotado || esperaDoToque > 0 || p.Estado == EstadoDoJogador.Morto) return;
        var b = areaDeDano.bounds;
        bool pancada = p.Estado == EstadoDoJogador.PancadaNoChao;
        float pes = p.transform.position.y;
        bool emCima = p.Velocidade.y <= 1f && pes > b.center.y + (pancada ? -b.extents.y * 0.2f : b.extents.y * 0.1f);
        bool atropelo = p.Estado == EstadoDoJogador.Mach || p.Estado == EstadoDoJogador.Deslize;

        if (congelada)
        {
            if (atropelo && p.NivelMach >= 2) { Despedacar(); p.Quicar(8f); return; }
            if (emCima)
            {
                // gelo duro: o ground pound só faz "tim"
                esperaDoToque = 0.2f;
                p.Quicar(14f, false);
                GerenciadorDeAudio.Tocar("batida", 1.6f);
                Efeitos.Pedacos(p.transform.position, new Color(0.8f, 0.95f, 1f), 3);
                if (pancada) { if (HUD.Instancia != null) HUD.Instancia.MostrarMensagem("ESTÁ CONGELADA! MACH 2!", new Color(0.6f, 0.9f, 1f), 1.2f); }
                return;
            }
            if (deslizando) p.LevarDano(transform.position);
            return;
        }

        if (tamanho == 3)
        {
            if (emCima && pancada) { esperaDoToque = 0.3f; p.Quicar(16f, false); LevarGolpe(); return; }
            if (emCima)
            {
                // a gelatina grande é um trampolim
                esperaDoToque = 0.2f;
                p.Quicar(p.Entrada.PuloSegurado ? 22f : 17f);
                GerenciadorDeAudio.Tocar("mola", 0.7f);
                sr.transform.localScale = new Vector3(1.25f, 0.75f, 1);
                return;
            }
            if (!ocupada) p.LevarDano(transform.position);
            return;
        }

        // média e pequena
        bool atropelaMata = atropelo && p.NivelMach >= (tamanho == 2 ? 2 : 1);
        if (emCima || pancada || atropelaMata)
        {
            esperaDoToque = 0.15f;
            if (emCima || pancada) p.Quicar(pancada ? 12f : 13f);
            LevarGolpe();
            return;
        }
        p.LevarDano(transform.position);
    }

    void LevarGolpe()
    {
        if (!chefe.Acertar(1, null, transform.position)) return;
        // o SPLASH sai em cima da gelatina que apanhou
        if (tamanho < 3) Efeitos.TextoFlutuante(transform.position + Vector3.up * 1.5f, "SPLASH!", new Color(1f, 0.6f, 0.7f));
        Efeitos.Anel(transform.position + Vector3.up * 0.5f, new Color(1f, 0.5f, 0.6f));
        vida--;
        Efeitos.Pedacos(transform.position + Vector3.up * 0.5f, new Color(1f, 0.35f, 0.45f), 10);
        GerenciadorDeAudio.Tocar("gelatina_treme", 0.6f);
        if (tamanho == 3 && vida > 0) { StartCoroutine(RotinaDeCongelar()); return; }
        if (tamanho > 1)
        {
            // se divide em duas
            GerenciadorDeAudio.Tocar("respingo");
            chefe.Criar(tamanho - 1, transform.position + Vector3.up * 0.3f, new Vector2(-6f, 10f));
            chefe.Criar(tamanho - 1, transform.position + Vector3.up * 0.3f, new Vector2(6f, 10f));
            if (tamanho == 3) { if (HUD.Instancia != null) HUD.Instancia.MostrarMensagem("ELA SE DIVIDIU!", new Color(1f, 0.5f, 0.6f), 1.5f); }
        }
        Destroy(gameObject);
    }

    IEnumerator RotinaDeCongelar()
    {
        ocupada = true;
        rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        yield return new WaitForSeconds(0.5f);
        if (HUD.Instancia != null) HUD.Instancia.MostrarMensagem("ELA ESTÁ COMENDO GELO!", new Color(0.6f, 0.9f, 1f), 1.5f);
        // a forminha despeja cubos em cima dela
        for (int i = 0; i < 4; i++)
        {
            chefe.SoltarGelo(i % 2 == 0 ? transform.position.x + Random.Range(-0.5f, 0.5f) : chefe.transform.position.x + Random.Range(-10f, 10f));
            yield return new WaitForSeconds(0.35f);
        }
        yield return new WaitForSeconds(0.6f);
        congelada = true;
        ocupada = false;
        sr.sprite = grandeCongelada;
        sr.transform.localScale = Vector3.one;
        GerenciadorDeAudio.Tocar("rachadura", 0.7f);
        Efeitos.Anel(transform.position + Vector3.up, new Color(0.6f, 0.9f, 1f));
        // vira um disco de hóquei
        while (congelada)
        {
            // treme antes de sair disparada (aviso)
            for (float t = 0; t < 0.6f; t += Time.deltaTime)
            {
                sr.transform.localPosition = new Vector3(Mathf.Sin(t * 80f) * 0.06f, 0);
                yield return null;
            }
            sr.transform.localPosition = Vector3.zero;
            var p = FindAnyObjectByType<ControleDoJogador>();
            dirDeslize = p != null ? Mathf.Sign(p.transform.position.x - transform.position.x) : 1f;
            velocidadeDeslize = 12f;
            batidasNaParede = 0;
            deslizando = true;
            GerenciadorDeAudio.Tocar("derrapagem", 0.7f);
            while (congelada && batidasNaParede < 3) yield return null;
            deslizando = false;
            if (!congelada) yield break;
            // tonta depois de 3 batidas
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            if (HUD.Instancia != null) HUD.Instancia.MostrarMensagem("ELA ESTÁ TONTA! MACH 2 NELA!", new Color(0.6f, 0.9f, 1f), 1.2f);
            yield return new WaitForSeconds(1.8f);
        }
    }

    void Despedacar()
    {
        congelada = false;
        deslizando = false;
        StopAllCoroutines();
        GerenciadorDeAudio.Tocar("quebra", 0.8f);
        Efeitos.Pedacos(transform.position + Vector3.up, new Color(0.8f, 0.95f, 1f), 14);
        CameraSegueJogador.Tremer(0.2f, 0.2f);
        if (HUD.Instancia != null) HUD.Instancia.MostrarMensagem("GELO QUEBRADO! AGORA O GROUND POUND!", new Color(0.6f, 0.9f, 1f), 1.5f);
        StartCoroutine(Tonta());
    }

    IEnumerator Tonta()
    {
        ocupada = true;
        yield return new WaitForSeconds(2.2f);
        ocupada = false;
        tempoDoPulo = 0.4f;
    }

    void TentarJuntar()
    {
        bool tocando = false;
        foreach (var outro in chefe.pedacos)
        {
            if (outro == null || outro == this || outro.tamanho != 1) continue;
            if (Vector2.Distance(outro.transform.position, transform.position) < 0.9f)
            {
                tocando = true;
                tempoDeJuntar += Time.fixedDeltaTime;
                if (tempoDeJuntar > 1.2f && serial < outro.serial)
                {
                    chefe.pedacos.Remove(outro);
                    Destroy(outro.gameObject);
                    chefe.Criar(2, transform.position, new Vector2(0, 6f));
                    chefe.Curar(1);
                    if (HUD.Instancia != null) HUD.Instancia.MostrarMensagem("ELAS SE JUNTARAM!", new Color(1f, 0.5f, 0.6f), 1.2f);
                    GerenciadorDeAudio.Tocar("gelatina_treme", 0.9f);
                    chefe.pedacos.Remove(this);
                    Destroy(gameObject);
                    return;
                }
            }
        }
        if (!tocando) tempoDeJuntar = 0;
    }
}
