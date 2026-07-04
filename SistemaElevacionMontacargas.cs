using UnityEngine;
using UnityEngine.InputSystem; 

public class SistemaElevacionMontacargas : MonoBehaviour
{
    [Header("Conexión con el Motor")]
    public ControladorMontacargas cerebroMotor;

    [Header("Piezas Móviles (Hidráulico)")]
    public Transform elevador, marcoPalas, palaIzq, palaDer;      

    [Header("Animación Visual de Palancas")]
    public Transform visPalancaElevacion;
    public Transform visPalancaInclinacion;
    public Transform visPalancaSeparacion;
    [Tooltip("Grados máximos que se inclinará el plástico hacia adelante/atrás")]
    public float anguloMaximoPalanca = 30f;
    [Tooltip("Velocidad a la que la palanca sigue el movimiento del dedo")]
    public float suavizadoPalanca = 15f;

    [Header("Control VR")]
    public InputActionProperty joystickIzquierdo;

    [Header("Estados")]
    public bool elevacionAgarrada = false;
    public bool inclinacionAgarrada = false;
    public bool separacionAgarrada = false;

    [Header("Ajustes de Velocidad")]
    public float velElevacion = 1.5f, altMin = 0f, altMax = 2.5f;   
    public float velInclinacion = 15f, incAtras = -10f, incAdelante = 5f; 
    public float velSeparacion = 0.4f, sepMin = 0.2f, sepMax = 0.7f;

    private float altAct, incAct, sepAct;
    
    // Guardamos la rotación original de las palancas para no perder su posición base
    private Quaternion rotOrigElevacion, rotOrigInclinacion, rotOrigSeparacion;

    void OnEnable()  { if (joystickIzquierdo.action != null) joystickIzquierdo.action.Enable(); }
    void OnDisable() { if (joystickIzquierdo.action != null) joystickIzquierdo.action.Disable(); }

    void Start()
    {
        if(marcoPalas != null) altAct = marcoPalas.localPosition.y;
        if(palaDer != null) sepAct = palaDer.localPosition.x; 

        // Memorizamos cómo estaban rotadas las palancas al inicio del juego
        if(visPalancaElevacion != null) rotOrigElevacion = visPalancaElevacion.localRotation;
        if(visPalancaInclinacion != null) rotOrigInclinacion = visPalancaInclinacion.localRotation;
        if(visPalancaSeparacion != null) rotOrigSeparacion = visPalancaSeparacion.localRotation;
    }

    // --- EVENTOS INTELIGENTES ---
    public void AgarrarElevacion()   { elevacionAgarrada = true;   ActualizarTratadoDePaz(); }
    public void SoltarElevacion()    { elevacionAgarrada = false;  ActualizarTratadoDePaz(); }

    public void AgarrarInclinacion() { inclinacionAgarrada = true; ActualizarTratadoDePaz(); }
    public void SoltarInclinacion()  { inclinacionAgarrada = false;ActualizarTratadoDePaz(); }

    public void AgarrarSeparacion()  { separacionAgarrada = true;  ActualizarTratadoDePaz(); }
    public void SoltarSeparacion()   { separacionAgarrada = false; ActualizarTratadoDePaz(); }

    private void ActualizarTratadoDePaz()
    {
        if (cerebroMotor == null) return;
        bool tocandoHidraulicos = elevacionAgarrada || inclinacionAgarrada || separacionAgarrada;
        cerebroMotor.conduccionActiva = !tocandoHidraulicos;
    }
    // ----------------------------

    void Update()
    {
        Vector2 stick = joystickIzquierdo.action != null ? joystickIzquierdo.action.ReadValue<Vector2>() : Vector2.zero;

        // 1. LÓGICA DE FÍSICAS DE ELEVACIÓN
        if (elevacionAgarrada && marcoPalas != null)
        {
            altAct = Mathf.Clamp(altAct + (stick.y * velElevacion * Time.deltaTime), altMin, altMax); 
            Vector3 p = marcoPalas.localPosition; p.y = altAct; marcoPalas.localPosition = p;
        }

        if (inclinacionAgarrada && elevador != null)
        {
            incAct = Mathf.Clamp(incAct + (stick.y * velInclinacion * Time.deltaTime), incAtras, incAdelante);
            elevador.localRotation = Quaternion.Euler(incAct, 0, 0);
        }

        if (separacionAgarrada && palaDer != null && palaIzq != null)
        {
            sepAct = Mathf.Clamp(sepAct + (stick.x * velSeparacion * Time.deltaTime), sepMin, sepMax);
            Vector3 pD = palaDer.localPosition; pD.x = sepAct; palaDer.localPosition = pD;
            Vector3 pI = palaIzq.localPosition; pI.x = -sepAct; palaIzq.localPosition = pI;
        }

        // 2. LÓGICA DE ANIMACIÓN VISUAL DE LAS PALANCAS
        AnimarPalanca(visPalancaElevacion, rotOrigElevacion, elevacionAgarrada ? stick.y : 0f);
        AnimarPalanca(visPalancaInclinacion, rotOrigInclinacion, inclinacionAgarrada ? stick.y : 0f);
        AnimarPalanca(visPalancaSeparacion, rotOrigSeparacion, separacionAgarrada ? stick.x : 0f); // Usa X para separación
    }

    /// <summary>
    /// Calcula e interpola la rotación visual de la palanca sin usar físicas.
    /// </summary>
    private void AnimarPalanca(Transform palanca, Quaternion rotacionBase, float inputEje)
    {
        if (palanca == null) return;

        // Si el eje X es el correcto en tu modelo de Blender, se inclinará hacia adelante/atrás.
        // Si notas que se inclina hacia los lados, cambia el orden a (0, inputEje * anguloMaximoPalanca, 0) o en Z.
        Quaternion rotacionObjetivo = rotacionBase * Quaternion.Euler(inputEje * anguloMaximoPalanca, 0, 0);
        
        palanca.localRotation = Quaternion.Lerp(palanca.localRotation, rotacionObjetivo, Time.deltaTime * suavizadoPalanca);
    }
}