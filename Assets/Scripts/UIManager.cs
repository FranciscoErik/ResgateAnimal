using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    public TextMeshProUGUI textoPontuacao;
    public TextMeshProUGUI textoAnimais;
    public TextMeshProUGUI textoTempo;
    public GameObject painelPausa;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void AtualizarHUD()
    {
        textoPontuacao.text = "Pontos: " + GameManager.Instance.pontuacao;
        textoAnimais.text = "Resgatados: " + GameManager.Instance.animaisResgatados
                          + " / " + GameManager.Instance.totalAnimais;
    }

    public void AtualizarTempo(float tempo)
    {
        int segundos = Mathf.CeilToInt(tempo);
        textoTempo.text = "Tempo: " + segundos + "s";
        if (segundos <= 10)
            textoTempo.color = Color.red;
        else
            textoTempo.color = Color.white;
    }

    public void MostrarDica(string mensagem) { }

    public void AbrirPausa()
    {
        painelPausa.SetActive(true);
        Time.timeScale = 0f;
    }

    public void FecharPausa()
    {
        painelPausa.SetActive(false);
        Time.timeScale = 1f;
    }
}