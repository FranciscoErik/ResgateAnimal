using UnityEngine;

public class Animal : MonoBehaviour
{
    public string nomeAnimal;
    public string dicaEducativa;
    public int pontosAoResgatar = 10;
    public AudioClip somAnimal;

    private bool resgatado = false;

    private void OnTriggerEnter2D(Collider2D outro)
    {
        if (outro.CompareTag("Jogador") && !resgatado)
        {
            resgatado = true;
            Resgatar();
        }
    }

    void Resgatar()
    {
        AudioManager.Instance.TocarEfeito(somAnimal);
        AudioManager.Instance.TocarAcerto();
        UIManager.Instance.MostrarDica(dicaEducativa);
        GameManager.Instance.AnimalResgatado(pontosAoResgatar);
        gameObject.SetActive(false);
    }
}