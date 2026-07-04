using UnityEngine;

public class ZonaSlotRack : MonoBehaviour
{
    [Header("Configuración de Almacenamiento")]
    public string tagPallet = "Pallet";
    public Transform puntoAlineacion; 

    private bool slotOcupado = false;

    void OnTriggerEnter(Collider otro)
    {
        if (slotOcupado) return;

        if (otro.CompareTag(tagPallet))
        {
            AdherenciaPallet scriptAdherencia = otro.transform.GetComponentInParent<AdherenciaPallet>();

            if (scriptAdherencia != null && scriptAdherencia.palletActual == otro.gameObject)
            {
                // 1. Le ordenamos al montacargas que la suelte
                scriptAdherencia.LiberarTarimaParaRack();

                // 2. Apagamos todas las fuerzas físicas (gravedad, inercia) al INSTANTE
                Rigidbody rbPallet = otro.GetComponent<Rigidbody>();
                if (rbPallet != null)
                {
                    rbPallet.velocity = Vector3.zero;
                    rbPallet.angularVelocity = Vector3.zero;
                    rbPallet.isKinematic = true; // La congelamos
                }

                // 3. La teletransportamos de forma segura al punto exacto
                otro.transform.position = puntoAlineacion.position;
                otro.transform.rotation = puntoAlineacion.rotation;

                slotOcupado = true;
                Debug.Log("✅ ¡Éxito Académico! Tarima almacenada correctamente.");
            }
        }
    }
}