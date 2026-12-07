using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

// HUD (vida y vidas) y paneles de Game Over / Victoria
public class UIManager : MonoBehaviour
{
    public TextMeshProUGUI textoVida;
    public TextMeshProUGUI textoVidas;
    public GameObject panelGameOver;
    public GameObject panelVictoria;

    void Awake()
    {
        Time.timeScale = 1;
        panelGameOver.SetActive(false);
        panelVictoria.SetActive(false);
    }

    public void Actualizar(int vida, int vidas)
    {
        textoVida.text = "Vida: " + vida;
        textoVidas.text = "Vidas: " + vidas;
    }

    public void MostrarGameOver()
    {
        panelGameOver.SetActive(true);
        Time.timeScale = 0;
    }

    public void MostrarVictoria()
    {
        panelVictoria.SetActive(true);
        Time.timeScale = 0;
    }

    public void Reintentar()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void IrAlMenu()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("Menu");
    }
}
