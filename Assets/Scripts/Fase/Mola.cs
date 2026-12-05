using System.Collections;
using UnityEngine;

public class Mola : MonoBehaviour
{
    [Range(10f, 45f)] public float forca = 30f;
    public Sprite spriteParado;
    public Sprite spriteLancado;
    SpriteRenderer sr;

#if UNITY_EDITOR
    void OnDrawGizmosSelected()
    {
        float h = forca * forca / (2f * 48f);
        var topo = transform.position + Vector3.up * h;
        Gizmos.color = new Color(0.4f, 1f, 0.5f);
        Gizmos.DrawLine(transform.position, topo);
        Gizmos.DrawLine(topo + Vector3.left * 0.6f, topo + Vector3.right * 0.6f);
        UnityEditor.Handles.Label(topo + Vector3.up * 0.4f, $"altura ~{h:0.0} tiles");
    }
#endif

    void Awake()
    {
        sr = GetComponentInChildren<SpriteRenderer>();
    }

    void OnTriggerEnter2D(Collider2D outro)
    {
        var p = outro.GetComponent<ControleDoJogador>();
        if (p == null || p.Velocidade.y > 1f) return;
        p.Quicar(forca);
        GerenciadorDeAudio.Tocar("mola");
        StartCoroutine(Lancar());
    }

    IEnumerator Lancar()
    {
        if (sr && spriteLancado) sr.sprite = spriteLancado;
        yield return new WaitForSeconds(0.25f);
        if (sr && spriteParado) sr.sprite = spriteParado;
    }
}
