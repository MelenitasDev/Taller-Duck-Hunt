using UnityEngine;
using UnityEngine.InputSystem;

// Clase encargada de gestionar el flujo del juego y la aparición de los patos
public class GameManager : MonoBehaviour
{
    // El "Prefab" del pato que vamos a clonar/instanciar
    [SerializeField] private Duck duckPrefab;
    
    // Se ejecuta al inicio de la escena
    void Start ()
    {
        // Aparece el primer pato
        SpawnDuck();
    }

    // Se ejecuta una vez por frame
    void Update ()
    {
        // Si el botón izquierdo del ratón ha sido pulsado en este frame
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            // Convertimos la posición del ratón en la pantalla a coordenadas del mundo del juego
            Vector2 mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.value);
            
            // Lanzamos un rayo (Raycast) desde la posición del ratón para ver si golpea algo
            RaycastHit2D hit = Physics2D.Raycast(mousePos, Vector2.zero);

            // Si el rayo ha chocado con algo y ese objeto tiene la etiqueta "Duck"
            if (hit.collider != null && hit.collider.CompareTag("Duck"))
            {
                // Destruimos el objeto con el que hemos chocado
                Destroy(hit.collider.gameObject);
                
                // Creamos un nuevo pato para seguir jugando
                SpawnDuck();
            }
        }
    }

    // Método personalizado para crear un nuevo pato en una posición aleatoria
    private void SpawnDuck ()
    {
        // Calculamos una posición horizontal aleatoria en la base de la pantalla
        Vector2 spawnPos = new Vector2(Random.Range(-4.5f, 4.5f), -3.2f);
        
        // Creamos la instancia del pato en esa posición
        Instantiate(duckPrefab, spawnPos, Quaternion.identity);
    }
}
