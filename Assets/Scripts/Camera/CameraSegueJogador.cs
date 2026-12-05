using UnityEngine;

[RequireComponent(typeof(Camera))]
public class CameraSegueJogador : MonoBehaviour
{
    public static CameraSegueJogador Instancia { get; private set; }

    public Transform alvo;
    public float fatorOlharAFrente = 0.35f;
    public float olharMaximo = 6f;
    public float suaveX = 6f;
    public float suaveY = 5f;
    public float deslocVertical = 1.5f;
    public Rect limites = new Rect(0, 0, 100, 30);
    public bool usarLimites = true;

    Camera cam;
    ControleDoJogador jog;
    float olharAFrente;
    float forcaDoTremor, duracaoDoTremor;
    Vector3 posBase;

    void Awake()
    {
        Instancia = this;
        cam = GetComponent<Camera>();
    }

    void Start()
    {
        if (alvo == null)
        {
            var p = FindAnyObjectByType<ControleDoJogador>();
            if (p) alvo = p.transform;
        }
        if (alvo) jog = alvo.GetComponent<ControleDoJogador>();
        if (GerenciadorDaFase.Instancia) limites = GerenciadorDaFase.Instancia.limites;
        if (alvo) EncaixarEm(alvo.position);
    }

    public void EncaixarEm(Vector3 pos)
    {
        olharAFrente = 0;
        posBase = Limitar(new Vector3(pos.x, pos.y + deslocVertical, transform.position.z));
        transform.position = posBase;
    }

    public static void Tremer(float quantia, float tempo)
    {
        if (Instancia == null) return;
        Instancia.forcaDoTremor = Mathf.Max(Instancia.forcaDoTremor, quantia);
        Instancia.duracaoDoTremor = Mathf.Max(Instancia.duracaoDoTremor, tempo);
    }

    void LateUpdate()
    {
        if (alvo == null) return;
        float dt = Time.unscaledDeltaTime;
        if (jog != null && jog.Estado != EstadoDoJogador.Morto)
        {
            float desejado = Mathf.Clamp(jog.Velocidade.x * fatorOlharAFrente, -olharMaximo, olharMaximo);
            if (jog.Estado == EstadoDoJogador.CorridaNaParede) desejado = 0;
            olharAFrente = Mathf.Lerp(olharAFrente, desejado, 2.5f * dt);
        }

        Vector3 objetivo = new Vector3(alvo.position.x + olharAFrente, alvo.position.y + deslocVertical, transform.position.z);
        if (jog != null && jog.Estado == EstadoDoJogador.Morto) objetivo = posBase; // fica parada ao morrer

        float sy = suaveY;
        if (jog != null && jog.Velocidade.y < -15f) sy *= 2.5f;
        posBase.x = Mathf.Lerp(posBase.x, objetivo.x, 1 - Mathf.Exp(-suaveX * dt));
        posBase.y = Mathf.Lerp(posBase.y, objetivo.y, 1 - Mathf.Exp(-sy * dt));
        posBase.z = objetivo.z;
        posBase = Limitar(posBase);

        Vector3 desloc = Vector3.zero;
        if (duracaoDoTremor > 0)
        {
            duracaoDoTremor -= dt;
            desloc = (Vector3)Random.insideUnitCircle * forcaDoTremor;
            if (duracaoDoTremor <= 0) forcaDoTremor = 0;
        }
        transform.position = posBase + desloc;
    }

    Vector3 Limitar(Vector3 p)
    {
        if (!usarLimites || cam == null) return p;
        float h = cam.orthographicSize;
        float w = h * cam.aspect;
        float minX = limites.xMin + w, maxX = limites.xMax - w;
        float minY = limites.yMin + h, maxY = limites.yMax - h;
        p.x = minX > maxX ? limites.center.x : Mathf.Clamp(p.x, minX, maxX);
        p.y = minY > maxY ? limites.center.y : Mathf.Clamp(p.y, minY, maxY);
        return p;
    }
}
