using UnityEngine;

public class AnimacionCadenas : MonoBehaviour
{
    [Header("Referencias Visuales")]
    public Renderer renderCadenas;
    public Transform marcoPalas;

    [Header("Ajustes de Sincronización")]
    [Tooltip("Ajusta este valor para que la textura no patine. Usa negativos si la cadena gira al revés.")]
    public float multiplicadorVelocidad = 1.5f;

    private float alturaInicial;
    private Material materialCadena;

    void Start()
    {
        // 1. Guardamos la altura donde empieza el marco para tener un punto 0 exacto
        alturaInicial = marcoPalas.localPosition.y;
        
        // 2. Al acceder a .material, Unity crea un clon único para este objeto
        // Esto evita que modifiquemos accidentalmente otros materiales del proyecto
        materialCadena = renderCadenas.material; 
    }

    void Update()
    {
        // 1. Calculamos cuántos metros se ha movido el elevador desde su reposo
        float distanciaMovida = marcoPalas.localPosition.y - alturaInicial;

        // 2. Multiplicamos esa distancia por nuestro factor de velocidad visual
        float desfaseTextura = distanciaMovida * multiplicadorVelocidad;

        // 3. Aplicamos el desfase al eje Y (V en coordenadas UV) de la textura principal
        materialCadena.mainTextureOffset = new Vector2(0, desfaseTextura);
    }
}