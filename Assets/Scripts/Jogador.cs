using UnityEngine;

public class Jogador : MonoBehaviour
{
    public float velocidade = 5f;
    private Rigidbody2D rb;
    private Vector2 posicaoInicial;
    private bool morreu = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        posicaoInicial = transform.position;
    }

    void Update()
    {
        if (morreu) return;

        float x = Input.GetAxis("Horizontal");
        float y = Input.GetAxis("Vertical");
        rb.linearVelocity = new Vector2(x, y) * velocidade;
    }

    public void Morrer()
    {
        if (morreu) return;
        morreu = true;
        rb.linearVelocity = Vector2.zero;
        GameManager.Instance.pontuacao -= 5;
        UIManager.Instance.AtualizarHUD();
        UIManager.Instance.MostrarDica("Você foi atropelado! -5 pontos!");
        Invoke("Renascer", 2f);
    }

    void Renascer()
    {
        morreu = false;
        transform.position = posicaoInicial;
    }
}