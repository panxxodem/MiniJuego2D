using UnityEngine;

// Bandera de checkpoint: guarda el punto de reaparicion
public class Checkpoint : MonoBehaviour
{
    public Sprite spriteActivado;
    public AudioClip sonido;
    bool activado = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (activado || !other.CompareTag("Player")) return;

        activado = true;
        other.GetComponent<PlayerHealth>().CambiarCheckpoint(transform.position);

        if (spriteActivado != null) GetComponent<SpriteRenderer>().sprite = spriteActivado;
        if (sonido != null) AudioSource.PlayClipAtPoint(sonido, Camera.main.transform.position);
    }
}
