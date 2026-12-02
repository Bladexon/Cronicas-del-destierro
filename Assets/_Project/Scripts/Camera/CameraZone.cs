using Unity.Cinemachine;
using UnityEngine;

/// <summary>
/// Zona de cámara fija. Va en un objeto con un BoxCollider en modo trigger.
/// Cuando Mei entra, su cámara pasa a ser la activa (sube su prioridad)
/// y el CinemachineBrain hace el blend desde la anterior.
/// </summary>
[RequireComponent(typeof(BoxCollider))]
public class CameraZone : MonoBehaviour
{
    [SerializeField] private CinemachineCamera camara;

    private const int PrioridadActiva = 10;
    private const int PrioridadInactiva = 0;

    // La zona activa actualmente; compartida por todas las zonas.
    private static CameraZone zonaActiva;

    private void Reset()
    {
        // Al añadir el componente, el collider queda como trigger automáticamente.
        GetComponent<BoxCollider>().isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player") || zonaActiva == this) return;

        if (zonaActiva != null)
            zonaActiva.camara.Priority.Value = PrioridadInactiva;

        camara.Priority.Value = PrioridadActiva;
        zonaActiva = this;
    }
}
