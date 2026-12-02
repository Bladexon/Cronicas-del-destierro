using Unity.Cinemachine;
using UnityEngine;

/// <summary>
/// Movimiento de Mei: caminar, correr (Shift / gatillo), salto y doble salto.
/// El movimiento es relativo a la cámara activa. Al cambiar de cámara se conserva
/// la dirección anterior solo mientras el jugador mantenga el mismo input;
/// en cuanto suelta o cambia la dirección del stick, se usa la cámara nueva.
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Velocidades")]
    [SerializeField] private float velocidadCaminar = 3f;
    [SerializeField] private float velocidadCorrer = 6f;
    [SerializeField] private float velocidadGiro = 12f;

    [Header("Salto")]
    [SerializeField] private float alturaSalto = 1.2f;
    [Tooltip("Altura del segundo salto (en el aire).")]
    [SerializeField] private float alturaSegundoSalto = 1f;
    [Tooltip("Saltos totales antes de tocar el suelo. 2 = doble salto.")]
    [SerializeField, Min(1)] private int saltosMaximos = 2;
    [SerializeField] private float gravedad = -20f;

    [Header("Cambio de cámara")]
    [Tooltip("Grados que debe girar el stick, respecto a cuando cambió la cámara, para adoptar la cámara nueva.")]
    [SerializeField, Range(5f, 90f)] private float umbralCambioInput = 25f;

    private CharacterController controller;
    private InputSystem_Actions controles;   // clase generada desde InputSystem_Actions.inputactions
    private Transform camara;
    private CinemachineBrain brain;

    private float velocidadVertical;
    private int saltosRealizados;

    // Ejes de referencia para convertir el input en dirección del mundo.
    private Vector3 adelanteRef = Vector3.forward;
    private Vector3 derechaRef = Vector3.right;

    // Estado del "congelado" tras un cambio de cámara.
    private ICinemachineCamera camaraAnterior;
    private bool ejesCongelados;
    private Vector2 inputAlCambiar;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        controles = new InputSystem_Actions();
        camara = Camera.main.transform; // Cinemachine mueve la Main Camera
        brain = Camera.main.GetComponent<CinemachineBrain>();
    }

    private void OnEnable() => controles.Player.Enable();
    private void OnDisable() => controles.Player.Disable();
    private void OnDestroy() => controles.Dispose();

    private void Update()
    {
        Vector2 input = controles.Player.Move.ReadValue<Vector2>();
        ActualizarEjesDeCamara(input);
        Mover(input);
    }

    private void Mover(Vector2 input)
    {
        Vector3 direccion = adelanteRef * input.y + derechaRef * input.x;
        if (direccion.sqrMagnitude > 1f) direccion.Normalize();

        float velocidad = controles.Player.Sprint.IsPressed() ? velocidadCorrer : velocidadCaminar;

        // Girar a Mei hacia donde se mueve.
        if (direccion.sqrMagnitude > 0.01f)
        {
            Quaternion objetivo = Quaternion.LookRotation(direccion);
            transform.rotation = Quaternion.Slerp(transform.rotation, objetivo, velocidadGiro * Time.deltaTime);
        }

        // Suelo: reiniciar saltos y pegar a Mei al piso.
        if (controller.isGrounded)
        {
            saltosRealizados = 0;
            if (velocidadVertical < 0f) velocidadVertical = -2f;
        }

        if (controles.Player.Jump.WasPressedThisFrame())
            IntentarSaltar();

        velocidadVertical += gravedad * Time.deltaTime;

        Vector3 movimiento = direccion * velocidad + Vector3.up * velocidadVertical;
        controller.Move(movimiento * Time.deltaTime);
    }

    private void IntentarSaltar()
    {
        if (controller.isGrounded)
        {
            velocidadVertical = Mathf.Sqrt(alturaSalto * -2f * gravedad); // v = √(2·g·h)
            saltosRealizados = 1;
        }
        else
        {
            // Si cayó de un borde sin saltar, el primer salto cuenta como gastado.
            if (saltosRealizados == 0) saltosRealizados = 1;
            if (saltosRealizados >= saltosMaximos) return;

            // Reemplaza la velocidad vertical: el segundo salto siempre se siente igual,
            // aunque Mei ya esté cayendo.
            velocidadVertical = Mathf.Sqrt(alturaSegundoSalto * -2f * gravedad);
            saltosRealizados++;
        }
    }

    /// <summary>
    /// Sin cambio de cámara, los ejes siguen a la cámara cada frame.
    /// Al cambiar de cámara con input pulsado, se congelan los ejes viejos
    /// hasta que el jugador suelte el stick o lo gire más de umbralCambioInput.
    /// </summary>
    private void ActualizarEjesDeCamara(Vector2 input)
    {
        bool hayInput = input.sqrMagnitude > 0.01f;

        // ¿Cambió la cámara activa de Cinemachine?
        ICinemachineCamera camaraActual = brain != null ? brain.ActiveVirtualCamera : null;
        if (camaraActual != camaraAnterior)
        {
            if (camaraAnterior != null && hayInput)
            {
                ejesCongelados = true;
                inputAlCambiar = input;
            }
            camaraAnterior = camaraActual;
        }

        // Liberar el congelado: soltó el stick o tomó una decisión nueva.
        if (ejesCongelados && (!hayInput || Vector2.Angle(inputAlCambiar, input) > umbralCambioInput))
            ejesCongelados = false;

        if (!ejesCongelados)
        {
            adelanteRef = Vector3.ProjectOnPlane(camara.forward, Vector3.up).normalized;
            derechaRef = Vector3.ProjectOnPlane(camara.right, Vector3.up).normalized;
        }
    }
}
