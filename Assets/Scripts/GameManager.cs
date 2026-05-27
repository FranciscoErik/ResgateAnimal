using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public int pontuacao = 0;
    public int animaisResgatados = 0;
    public int totalAnimais = 5;
    public bool jogoAtivo = false;
    public float tempoRestante = 60f;
    public float velocidadeCarro = 5f;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else Destroy(gameObject);
    }

    void Update()
    {
        if (!jogoAtivo) return;

        tempoRestante -= Time.deltaTime;
        UIManager.Instance.AtualizarTempo(tempoRestante);

        if (tempoRestante <= 0)
        {
            tempoRestante = 0;
            FinalizarJogo(false);
        }
    }

    public void IniciarJogo(int dificuldade)
    {
        pontuacao = 0;
        animaisResgatados = 0;
        jogoAtivo = true;

        switch (dificuldade)
        {
            case 0: // Facil
                totalAnimais = 3;
                tempoRestante = 90f;
                velocidadeCarro = 3f;
                break;
            case 1: // Medio
                totalAnimais = 5;
                tempoRestante = 60f;
                velocidadeCarro = 5f;
                break;
            case 2: // Dificil
                totalAnimais = 8;
                tempoRestante = 30f;
                velocidadeCarro = 8f;
                break;
        }

        SceneManager.LoadScene("Fase1");
    }

    public void AnimalResgatado(int pontos)
    {
        int bonusTemp = tempoRestante > 30f ? 5 : 0;
        pontuacao += pontos + bonusTemp;
        animaisResgatados++;
        UIManager.Instance.AtualizarHUD();

        if (animaisResgatados >= totalAnimais)
            FinalizarJogo(true);
    }

    public void FinalizarJogo(bool venceu)
    {
        jogoAtivo = false;
        if (venceu)
            SceneManager.LoadScene("TelaFinal");
        else
            SceneManager.LoadScene("TelaFalha");
    }

    public void VoltarMenu()
    {
        jogoAtivo = false;
        SceneManager.LoadScene("MenuInicial");
    }
}