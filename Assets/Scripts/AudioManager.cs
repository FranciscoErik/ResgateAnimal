using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    public AudioSource musicaFundo;
    public AudioSource efeitoSonoro;

    public AudioClip somAcerto;
    public AudioClip somErro;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else Destroy(gameObject);
    }

    void Start()
    {
        if (musicaFundo != null)
            musicaFundo.Play();
    }

    public void TocarEfeito(AudioClip clip)
    {
        if (efeitoSonoro != null && clip != null)
            efeitoSonoro.PlayOneShot(clip);
    }

    public void TocarAcerto()
    {
        if (somAcerto != null)
            TocarEfeito(somAcerto);
    }

    public void TocarErro()
    {
        if (somErro != null)
            TocarEfeito(somErro);
    }

    public void PausarMusica()
    {
        if (musicaFundo != null)
            musicaFundo.Pause();
    }

    public void RetomarMusica()
    {
        if (musicaFundo != null)
            musicaFundo.UnPause();
    }
}