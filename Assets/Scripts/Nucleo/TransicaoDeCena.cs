using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// transição de cena com fade para preto
[DefaultExecutionOrder(-100)]
public class TransicaoDeCena : MonoBehaviour
{
    static TransicaoDeCena instancia;

    [SerializeField] Image sobreposicao;
    [SerializeField] float sumir = 0.25f;
    [SerializeField] float surgir = 0.3f;

    bool ocupada;

    void Awake()
    {
        if (instancia != null && instancia != this) { Destroy(gameObject); return; }
        instancia = this;
        DontDestroyOnLoad(gameObject);
        DefinirAlfa(0);
        sobreposicao.raycastTarget = false;
    }

    public static void CarregarCena(string cena)
    {
        if (instancia == null) instancia = FindAnyObjectByType<TransicaoDeCena>();
        if (instancia == null) { SceneManager.LoadScene(cena); return; }
        if (instancia.ocupada) return;
        instancia.StartCoroutine(instancia.Esmaecer(cena));
    }

    IEnumerator Esmaecer(string cena)
    {
        ocupada = true;
        Time.timeScale = 1f;
        sobreposicao.raycastTarget = true;
        for (float t = 0; t < 1; t += Time.unscaledDeltaTime / sumir)
        {
            DefinirAlfa(t);
            yield return null;
        }
        DefinirAlfa(1);
        yield return SceneManager.LoadSceneAsync(cena);
        yield return null;
        for (float t = 1; t > 0; t -= Time.unscaledDeltaTime / surgir)
        {
            DefinirAlfa(t);
            yield return null;
        }
        DefinirAlfa(0);
        sobreposicao.raycastTarget = false;
        ocupada = false;
    }

    void DefinirAlfa(float a)
    {
        var c = sobreposicao.color; c.a = a; sobreposicao.color = c;
    }
}
