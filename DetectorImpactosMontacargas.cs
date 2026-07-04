using UnityEngine;

public class DetectorImpactosMontacargas : MonoBehaviour
{
    [Header("Referencias")]
    public AdherenciaPallet scriptSensorCarga;

    [Header("Sensibilidad")]
    [Tooltip("Fuerza mínima del impacto para que la carga se caiga (Ej: 4 o 5)")]
    public float limiteFuerzaChoque = 4.5f;

    void OnCollisionEnter(Collision choque)
    {
        // Si el montacargas lleva una tarima encima...
        if (scriptSensorCarga != null && scriptSensorCarga.palletActual != null)
        {
            // Y chocamos contra un Rack, una Pared o el golpe fue muy violento por velocidad
            if (choque.gameObject.CompareTag("Rack") || 
                choque.gameObject.CompareTag("Pared") || 
                choque.relativeVelocity.magnitude > limiteFuerzaChoque)
            {
                // Ordenamos al sensor que tire la tarima inmediatamente
                scriptSensorCarga.SoltarTarimaPorChoque();
            }
        }
    }
}