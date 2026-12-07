using UnityEngine;

// Va en los pinchos (tilemap), en los enemigos y en la zona de caida
public class Obstaculo : MonoBehaviour
{
    public int danio = 1;
    public bool muerteInstantanea = false;   // marcar solo en la zona de caida

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        PlayerHealth salud = other.GetComponent<PlayerHealth>();

        if (muerteInstantanea) salud.Morir();
        else salud.RecibirDanio(danio);
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if (!muerteInstantanea && other.CompareTag("Player"))
            other.GetComponent<PlayerHealth>().RecibirDanio(danio);
    }
}
