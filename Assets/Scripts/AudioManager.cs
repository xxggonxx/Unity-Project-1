using UnityEngine;
using UnityEngine.UIElements;

public class AudioManager : MonoBehaviour
{
    public AudioSource audioSourceEfectos;
    public AudioSource audioSourceMusica;

    public AudioClip sonidoColeccionable;
    public AudioClip perderVida;
    public AudioClip ganarPartida;
    public AudioClip perderPartida;
    public AudioClip tocarBoton;
    public AudioClip musicaFondo;
    public static AudioManager instancia;
    public float volumenMusica = 1f;
    public float volumenEfectos = 1f;



    void Start()
    {
        CargarAudio();
        ReproducirMusica();
    }
    void Awake()
    {
        if(instancia != null && instancia != this)
        {
            Destroy(gameObject);
            return;
        }

        instancia = this;
        DontDestroyOnLoad(gameObject);
    }


    public void ReproducirColeccionables()
    {
        audioSourceEfectos.PlayOneShot(sonidoColeccionable);
    }

    public void ReproducirPerderVida()
    {
        audioSourceEfectos.PlayOneShot(perderVida);

    }
    public void ReproducirGanarPartida()
    {
        audioSourceEfectos.PlayOneShot(ganarPartida);

    }
    public void ReproducirPerderPartida()
    {
        audioSourceEfectos.PlayOneShot(perderPartida);

    }
    public void ReproducirBoton()
    {
        audioSourceEfectos.PlayOneShot(tocarBoton);
        Debug.Log("sonido de boton");
    }
    public void ReproducirMusica()
    {
        audioSourceMusica.clip = musicaFondo;
        audioSourceMusica.Play();
    }

    public void CambiarVolumenEfectos(float valor)
    {
        audioSourceEfectos.volume = valor;
        volumenEfectos = valor;
        GuardarVolumenEfectos(valor);

    }
    public void CambiarVolumenMusica(float valor)
    {
        audioSourceMusica.volume = valor;
        volumenMusica = valor;
        GuardarVolumenMusica(valor);
    }
    public void CargarAudio()
    {
        volumenMusica = PlayerPrefs.GetFloat("VolumenMusica",1f);
        volumenEfectos = PlayerPrefs.GetFloat("VolumenEfectos",1f);

        audioSourceMusica.volume = volumenMusica;
        audioSourceEfectos.volume = volumenEfectos;


    }
    public void GuardarVolumenMusica(float musica)
    {
        PlayerPrefs.SetFloat("VolumenMusica", musica);
    }
    public void GuardarVolumenEfectos(float efectos)
    {
        PlayerPrefs.SetFloat("VolumenEfectos",efectos);
    }
}
