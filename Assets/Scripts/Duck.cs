using UnityEngine;

// Clase que controla el comportamiento individual de cada pato
public class Duck : MonoBehaviour
{
    // Variables configurables desde el Inspector de Unity
    [SerializeField] private float bounceDerivation = 0.5f; // Cuánto varía la dirección al rebotar
    [SerializeField] private float speed = 5f;             // Velocidad de movimiento del pato
    
    // Variables internas de estado
    private Vector2 direction = Vector2.right; // Dirección actual del movimiento
    private bool inGameZone = false;           // Controla si el pato ya entró en la zona de juego
    private float initScaleX;                  // Escala inicial para poder voltear el sprite correctamente
    
    // Se ejecuta al crear el objeto o empezar la escena
    void Start ()
    {
        // Guardamos la escala X inicial
        initScaleX = transform.localScale.x;
        
        // Calculamos una dirección aleatoria inicial (hacia arriba y lados)
        direction = new Vector2(Random.Range(-1f, 1f), 1f).normalized;
        
        // Orientamos el sprite según la dirección inicial
        Flip();
    }

    // Se ejecuta una vez por cada frame del juego
    void Update ()
    {
        // Movemos el objeto en la dirección actual multiplicado por la velocidad y el tiempo transcurrido
        transform.Translate(direction * (speed * Time.deltaTime));
    }

    // Se activa cuando otro objeto entra en el Trigger del pato
    void OnTriggerEnter2D (Collider2D other)
    {
        // Solo rebotamos si el pato ya está dentro de la zona de juego (inGameZone)
        if (inGameZone)
        {
            // Decidimos aleatoriamente si el desvío será a la izquierda o derecha
            int dir = Random.value > 0.5f ? -1 : 1;
        
            // Si choca con una pared horizontal (superior/inferior)
            if (other.CompareTag("WallHorizontal"))
            {
                direction.y = -direction.y; // Invertimos eje Y
                direction.x += bounceDerivation * dir; // Añadimos un poco de desvío horizontal
            }
            // Si choca con una pared vertical (lados)
            else if (other.CompareTag("WallVertical"))
            {
                direction.x = -direction.x; // Invertimos eje X
                direction.y += bounceDerivation * dir; // Añadimos un poco de desvío vertical
            }
        
            // Normalizamos el vector para que la velocidad sea constante
            direction = direction.normalized;
            
            // Volteamos el sprite si ha cambiado de dirección horizontal
            Flip();
        }
    }

    // Se activa cuando el pato sale de un Trigger
    void OnTriggerExit2D (Collider2D other)
    {
        // Cuando el pato sale de la pared horizontal inferior al empezar, activamos el rebote
        if (other.CompareTag("WallHorizontal"))
        {
            inGameZone = true;
        }
    }

    // Método para orientar el sprite según hacia dónde se mueva
    private void Flip ()
    {
        // Si va hacia la derecha, escala normal
        if (direction.x > 0)
        {
            transform.localScale = new Vector3(initScaleX, transform.localScale.y, transform.localScale.z);
        }
        // Si va hacia la izquierda, invertimos la escala X
        else
        {
            transform.localScale = new Vector3(-initScaleX, transform.localScale.y, transform.localScale.z);
        }
    }
}
