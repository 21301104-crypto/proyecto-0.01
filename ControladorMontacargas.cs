using UnityEngine;
using UnityEngine.InputSystem; 

public class ControladorMontacargas : MonoBehaviour
{
    [Header("Controles VR (Stick Izquierdo)")]
    public InputActionProperty joystickVR; 
    public InputActionProperty botonFrenoVR;

    [Header("Referencias del Volante Visual")]
    public Transform volante;

    [Header("Wheel Colliders")]
    public WheelCollider wcDelIzq, wcDelDer, wcTrasIzq, wcTrasDer;

    [Header("Llantas Visuales")]
    public Transform visDelIzq, visDelDer, visTrasIzq, visTrasDer;

    [Header("Ajustes del Motor")]
    public float fuerzaMotor = 1500f;
    public float anguloMaximoGiro = 35f; // 35° es el estándar físico de giro en almacenes
    public float fuerzaFreno = 3000f;

    [Header("Estado del Vehículo")]
    public bool conduccionActiva = true; 

    [Header("Fluidez y Visuales")]
    public float suavizadoGiro = 5f;
    [Tooltip("Grados que rotará el volante 3D en la cabina (Ej: 120 grados)")]
    public float multiplicadorGiroVolante = 120f;

    private float entradaAceleracion;
    private float entradaFreno;
    private float anguloSuaveActual = 0f;
    
    private Quaternion rotOrigTrasIzq, rotOrigTrasDer, rotOrigVolante;

    void Start()
    {
        if (visTrasIzq != null) rotOrigTrasIzq = visTrasIzq.localRotation;
        if (visTrasDer != null) rotOrigTrasDer = visTrasDer.localRotation;
        if (volante != null)    rotOrigVolante = volante.localRotation;
    }

    void Update()
    {
        if (!conduccionActiva) return;

        Vector2 stick = joystickVR.action != null ? joystickVR.action.ReadValue<Vector2>() : Vector2.zero;
        float freno   = botonFrenoVR.action != null ? botonFrenoVR.action.ReadValue<float>() : 0f;

        // 1. ACELERACIÓN (Stick Arriba / Abajo)
        entradaAceleracion = stick.y * fuerzaMotor;
        entradaFreno       = freno > 0.1f ? fuerzaFreno : 0f;

        // 2. DIRECCIÓN (Stick Izquierda / Derecha)
        float giroObjetivo = stick.x * anguloMaximoGiro;
        anguloSuaveActual  = Mathf.Lerp(anguloSuaveActual, giroObjetivo, Time.deltaTime * suavizadoGiro);

        if (volante != null)
        {
            float porcentaje = anguloSuaveActual / anguloMaximoGiro;
            volante.localRotation = rotOrigVolante * Quaternion.Euler(0, porcentaje * multiplicadorGiroVolante, 0);
        }
    }

    void FixedUpdate()
    {
        if (!conduccionActiva)
        {
            AplicarFrenoTotal(); 
            return;
        }

        wcDelIzq.motorTorque = entradaAceleracion;
        wcDelDer.motorTorque = entradaAceleracion;

        wcDelIzq.brakeTorque  = entradaFreno;
        wcDelDer.brakeTorque  = entradaFreno;
        wcTrasIzq.brakeTorque = entradaFreno;
        wcTrasDer.brakeTorque = entradaFreno;

       
        wcTrasIzq.steerAngle = -anguloSuaveActual; 
        wcTrasDer.steerAngle = -anguloSuaveActual;

        ActualizarLlantasVisuales();
    }

    public void AplicarFrenoTotal()
    {
        wcDelIzq.motorTorque = 0; wcDelDer.motorTorque = 0;
        wcDelIzq.brakeTorque = fuerzaFreno; wcDelDer.brakeTorque = fuerzaFreno;
        wcTrasIzq.brakeTorque = fuerzaFreno; wcTrasDer.brakeTorque = fuerzaFreno;
    }

    void ActualizarLlantasVisuales()
    {
        ActualizarLlantaNormal(wcDelIzq, visDelIzq);
        ActualizarLlantaNormal(wcDelDer, visDelDer);
        ActualizarLlantaTraseraDireccional(wcTrasIzq, visTrasIzq, rotOrigTrasIzq);
        ActualizarLlantaTraseraDireccional(wcTrasDer, visTrasDer, rotOrigTrasDer);
    }

    void ActualizarLlantaNormal(WheelCollider wc, Transform visual)
    {
        if (wc == null || visual == null) return;
        wc.GetWorldPose(out Vector3 pos, out Quaternion rot);
        visual.position = pos; visual.rotation = rot;
    }

    void ActualizarLlantaTraseraDireccional(WheelCollider wc, Transform visual, Quaternion rotOrig)
    {
        if (wc == null || visual == null) return;
        wc.GetWorldPose(out Vector3 pos, out Quaternion rotFisica);
        visual.position = pos;
        
        visual.localRotation = rotOrig * Quaternion.Euler(rotFisica.eulerAngles.x, -anguloSuaveActual, 0);
    }
}