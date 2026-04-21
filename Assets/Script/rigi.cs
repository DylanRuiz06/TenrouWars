using UnityEngine;

public class EnemigoPatrullaHorizontal : MonoBehaviour
{
    public float velocidad = 3f;
    public float limiteIzquierdo = -2f, limiteDerecho = 2f;
  
  

    [Header("UI y Escena")]
    public GameObject[] objetosVida; // Aquí arrastras los 3 corazones/objetos del escenario
    public int vidas = 5;
    public string tagDano = "proyectilAliado";

    private Rigidbody2D rb;
    private float direccion = 1f;
    private GameManager gameManager;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        gameManager = Object.FindFirstObjectByType<GameManager>();
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(direccion * velocidad, 0f);

        if (transform.position.x <= limiteIzquierdo) direccion = 1f;
        else if (transform.position.x >= limiteDerecho) direccion = -1f;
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