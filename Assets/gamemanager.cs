using UnityEngine;
using UnityEngine.SceneManagement; // Necesario para reiniciar la escena

public class GameManager : MonoBehaviour
{
    public GameObject panelGameOver; // Arrastra aquí un Panel de UI con el texto "Presiona R"
    private bool juegoTerminado = false;

    void Start()
    {
        // Aseguramos que el juego empiece con tiempo normal
        Time.timeScale = 1f;
        if (panelGameOver != null) panelGameOver.SetActive(false);
    }

    void Update()
    {
        // Si el juego terminó y presionamos R, reiniciamos
        if (juegoTerminado && Input.GetKeyDown(KeyCode.R))
        {
            ReiniciarJuego();
        }
    }

    public void FinalizarJuego()
    {
        juegoTerminado = true;
        Time.timeScale = 0f; // Pausa el juego por completo
        if (panelGameOver != null) panelGameOver.SetActive(true); // Muestra el mensaje de reinicio
    }

    void ReiniciarJuego()
    {
        // Carga la escena actual de nuevo
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}