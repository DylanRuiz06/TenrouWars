using UnityEngine;

public class NaveMovimiento : MonoBehaviour
{
    public float velocidad = 5f;
    public int vidas = 3;

    [Header("UI y Escena")]
    public GameObject[] objetosVida; // Aquí arrastras los 3 corazones/objetos del escenario
    public string tagDano = "ProyectilEnemigo";

    private Rigidbody2D rb;
    private Vector2 movimiento;
    private GameManager gameManager;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        // Buscamos el GameManager automáticamente al empezar
        gameManager = Object.FindFirstObjectByType<GameManager>();
    }

    void Update()
    {
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");
        movimiento = new Vector2(moveX, moveY).normalized;
    }

    void FixedUpdate()
    {
        rb.linearVelocity = movimiento * velocidad;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag(tagDano))
        {
            RecibirDano();
            Destroy(collision.gameObject);
        }
    }

    void RecibirDano()
    {
        vidas--;

        // Si aún tenemos objetos de vida asignados, desactivamos el último de la lista
        if (vidas >= 0 && vidas < objetosVida.Length)
        {
            if (objetosVida[vidas] != null)
            {
                objetosVida[vidas].SetActive(false); // O Destroy(objetosVida[vidas]);
            }
        }

        if (vidas <= 0)
        {
            gameManager.FinalizarJuego();
            Destroy(gameObject);
        }
    }
}