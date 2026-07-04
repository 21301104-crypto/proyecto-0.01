using UnityEngine;
using System.Collections.Generic;

public class AdherenciaPallet : MonoBehaviour
{
    [Header("Configuración de Carga")]
    public string tagPallet = "Pallet";

    [HideInInspector]
    public GameObject palletActual;
    
    private Rigidbody rbPalletActual;
    private Transform padreOriginalPallet;
    private List<Collider> collidersIgnorados = new List<Collider>();

    void OnTriggerEnter(Collider otro)
    {
        // Si detecta la tarima y las palas están vacías
        if (otro.CompareTag(tagPallet) && palletActual == null)
        {
            Rigidbody rb = otro.GetComponent<Rigidbody>();
            if (rb != null)
            {
                AsegurarTarima(otro.gameObject, rb);
            }
        }
    }

    void AsegurarTarima(GameObject tarima, Rigidbody rb)
    {
        palletActual = tarima;
        rbPalletActual = rb;
        padreOriginalPallet = tarima.transform.parent;

        // 1. LA LÍNEA ANTIVUELO: Decimos a Unity que ignore las colisiones entre el montacargas y la tarima
        Collider[] collidersMontacargas = transform.root.GetComponentsInChildren<Collider>();
        Collider[] collidersPallet = tarima.GetComponentsInChildren<Collider>();

        collidersIgnorados.Clear();
        foreach (var colM in collidersMontacargas)
        {
            foreach (var colP in collidersPallet)
            {
                if (colM != null && colP != null)
                {
                    Physics.IgnoreCollision(colM, colP, true);
                }
            }
        }

        // 2. La convertimos en hija del sensor para que suba y baje con el elevador
        palletActual.transform.SetParent(transform);

        // 3. Congelamos sus físicas propias para que no pese ni tironee al vehículo
        rbPalletActual.isKinematic = true;

        Debug.Log("📦 Tarima asegurada con éxito. Inmunidad de colisión activada.");
    }

    public void LiberarTarimaParaRack()
    {
        if (palletActual == null) return;

        RestaurarFisicasTarima();
        
        rbPalletActual.isKinematic = true;
        palletActual = null;
        Debug.Log("🎯 Tarima colocada en el estante de forma segura.");
    }

    public void SoltarTarimaPorChoque()
    {
        if (palletActual == null) return;

        GameObject tarimaClon = palletActual;
        RestaurarFisicasTarima();

        rbPalletActual.isKinematic = false;
        rbPalletActual.AddForce(transform.forward * 2f, ForceMode.Impulse);

        palletActual = null;
        Debug.LogWarning("🚨 Mercancía caída por impacto.");
    }

    private void RestaurarFisicasTarima()
    {
        palletActual.transform.SetParent(padreOriginalPallet);

        Collider[] collidersMontacargas = transform.root.GetComponentsInChildren<Collider>();
        Collider[] collidersPallet = palletActual.GetComponentsInChildren<Collider>();

        foreach (var colM in collidersMontacargas)
        {
            foreach (var colP in collidersPallet)
            {
                if (colM != null && colP != null)
                {
                    Physics.IgnoreCollision(colM, colP, false);
                }
            }
        }
    }
}