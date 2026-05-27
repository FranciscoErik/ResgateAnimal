using UnityEngine;

public class Carro : MonoBehaviour
{
    public float velocidade = 5f;
    public float limiteX = 12f;

    void Update()
    {
        transform.Translate(Vector2.right * velocidade * Time.deltaTime);

        if (transform.position.x > limiteX)
            transform.position = new Vector2(-limiteX, transform.position.y);
    }

    void OnTriggerEnter2D(Collider2D col)
    {
        if (col.CompareTag("Jogador"))
        {
            col.gameObject.GetComponent<Jogador>().Morrer();
        }
    }
}