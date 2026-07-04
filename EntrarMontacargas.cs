using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class EntrarMontacargas : MonoBehaviour
{
    [Header("Referencias")]
    public Transform puntoConductor;
    public Transform jugadorXROrigin;
    public ControladorMontacargas scriptConduccion;

    private bool estaABordo = false; // El "imán" empieza apagado

    public void SubirAlMontacargas()
    {
        if (jugadorXROrigin == null || puntoConductor == null) return;

        // 1. APAGAR FÍSICAS (Para no chocar con la cabina)
        CharacterController cuerpoJugador = jugadorXROrigin.GetComponent<CharacterController>();
        if (cuerpoJugador != null) cuerpoJugador.enabled = false;

        CapsuleCollider capsula = jugadorXROrigin.GetComponent<CapsuleCollider>();
        if (capsula != null) capsula.enabled = false;

        Rigidbody rbJugador = jugadorXROrigin.GetComponent<Rigidbody>();
        if (rbJugador != null) rbJugador.isKinematic = true;

        // 2. APAGAR LOCOMOCIÓN
        var moveProviders = jugadorXROrigin.GetComponentsInChildren<LocomotionProvider>();
        foreach (var provider in moveProviders)
        {
            provider.enabled = false;
        }

        // 3. ACTIVAR EL IMÁN (Sin usar SetParent para evitar el bug de escala en las manos)
        estaABordo = true;

        // 4. ENCENDER MOTOR
        if (scriptConduccion != null)
        {
            scriptConduccion.conduccionActiva = true;
            Debug.Log("🚜 ¡Piloto anclado! Manos calibradas y Motor encendido.");
        }
    }

    void Update()
    {
        // 5. EL IMÁN EN ACCIÓN: Mantiene al jugador pegado al asiento en todo momento
        if (estaABordo && jugadorXROrigin != null && puntoConductor != null)
        {
            jugadorXROrigin.position = puntoConductor.position;
            jugadorXROrigin.rotation = puntoConductor.rotation;
        }
    }
}