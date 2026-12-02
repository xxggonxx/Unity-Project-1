using UnityEngine;
using TMPro;


public class Coleccionables : MonoBehaviour
{
    public SistemaColeccionables sistemaColeccionables;
    public ParticleSystem efectoColeccionable;
    public AudioManager audioManager;

    void Start()
    {
        audioManager = FindFirstObjectByType<AudioManager>();
    }
    private void OnTriggerEnter (Collider other)
    {
        if(other.CompareTag("Player"))
        {
            sistemaColeccionables.AgregarColeccionables();
            ParticleSystem activarEfecto = Instantiate(efectoColeccionable, transform.position, Quaternion.identity);
            activarEfecto.Play();
            audioManager.ReproducirColeccionables();
            gameObject.SetActive(false);
            
        }
    }
}
