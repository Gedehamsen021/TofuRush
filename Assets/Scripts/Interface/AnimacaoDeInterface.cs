using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class AnimacaoDeInterface : MonoBehaviour
{
    public Sprite[] quadros;
    public float fps = 8f;

    Image imagem;

    void Awake()
    {
        imagem = GetComponent<Image>();
    }

    void Update()
    {
        if (quadros == null || quadros.Length == 0) return;
        imagem.sprite = quadros[(int)(Time.unscaledTime * fps) % quadros.Length];
    }
}
