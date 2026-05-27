using UnityEngine;

public class AnimalMovimento : MonoBehaviour
{
    public float velocidade = 2f;
    public float limiteY = 2.5f;
    private int direcao = 1;

    void Start()
    {
        // Cada animal começa em direção aleatória
        direcao = Random.Range(0, 2) == 0 ? 1 : -1;
        // Velocidade levemente diferente para cada um
        velocidade = Random.Range(1f, 3f);
    }

    void Update()
    {
        transform.Translate(Vector2.up * direcao * velocidade * Time.deltaTime);

        if (transform.position.y > limiteY)
            direcao = -1;
        else if (transform.position.y < -limiteY)
            direcao = 1;
    }
}