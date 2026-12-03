using Unity.Cinemachine;
using UnityEngine;

public enum MovementType
{
    Default, Crouching
}

public class FPControllerRigidbody : MonoBehaviour
{
    public float movementSpeed = 4;
    public float rotationSpeed = 10;
    //El objeto que rota hacia arriba y abajo (camara, brazos, etc)
    public Transform pivot;
    public float jumpForce = 6;

    //Modificador de velocidad: normal, sprint, agachado, escalar...
    private float speedModifier = 1;

    //Tipo de movimiento que está usando (normal, agachado, sprint...)
    [SerializeField] private MovementType movementType;

    [Header("CROUCHING")]
    [SerializeField] private float crouchSpeedModifier = 0.5f;
    //El collider normal del personaje y el que usará cuando esté agachado
    [SerializeField] private Collider regularCollider, crouchingCollider;
    //Cuánto tiene que bajar la posición Y del pivote
    [SerializeField] private float pivotYDisplacement = 0.9f;
    //Para comprobar si hay un techo encima y que no nos deje levantarnos si lo hay
    private CeilingChecker ceilingChecker;



    //[Header("STAIRS")]
    //public bool OnStairs = false;
    //public float climbSpeed = 3f;

    //Guarda la rotacion en el eje X que necesita el pivote para mirar arriba y abajo
    private float pivotRotationX;

    //Almacenar el input del jugador
    public Vector3 input;

    private Rigidbody rb;
    public GroundChecker groundChecker;

    private float currentSpeed;
    //Posición original del pivote para que no se rompa el tween de la cámara
    private float originalPivotYPosition;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        groundChecker = GetComponent<GroundChecker>();
        ceilingChecker = GetComponent<CeilingChecker>();
        currentSpeed = movementSpeed;
        originalPivotYPosition = pivot.localPosition.y;
    }

    void Update()
    {
        //Guardar el valor de movimiento en los ejes X Z
        input = new Vector3(Input.GetAxisRaw("Horizontal"), 0, Input.GetAxisRaw("Vertical"));
        //Hay que cambiar el vector de input para que sea relativo al transform del jugador y siempre
        //se mueva según hacia donde esta mirando y no relativo al mundo
        input = transform.TransformDirection(input);

        if (Input.GetButtonDown("Jump") && groundChecker.IsGrounded == true)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.VelocityChange);
        }

        //Rotacion horizontal
        transform.Rotate(new Vector3(0, Input.GetAxisRaw("Mouse X") * rotationSpeed, 0));

        //Al valor actual de rotacion le sumamos o restamos segun si subimos o bajamos el raton
        pivotRotationX -= Input.GetAxisRaw("Mouse Y") * rotationSpeed;

        //Limitar el valor de la rotacion para que siempre este entre los valores -90 y 90
        pivotRotationX = Mathf.Clamp(pivotRotationX, -90, 90);

        //Actualizar los angulos de rotacion del pivote para que su rotacion en X sea la que hemos calculado con el raton
        pivot.localEulerAngles = new Vector3(pivotRotationX, 0, 0);

        //Cambiar el modificador de velocidad según el tipo de movimiento
        switch (movementType)
        {
            case MovementType.Default:
                speedModifier = 1;
                break;
            case MovementType.Crouching:
                speedModifier = crouchSpeedModifier;
                break;
        }

        //AGACHARSE
        if (Input.GetButtonDown("Crouch"))
        {
            Crouch();
        }
    }

    private void FixedUpdate()
    {
        Vector3 movement = input.normalized * movementSpeed * speedModifier;
        movement.y = rb.linearVelocity.y;
        rb.linearVelocity = movement;
    }

    void Crouch()
    {
        //Para que no líe si le damos muy rápido a la tecla, cancelamos los Tween que
        //estén afectando al pivote de la cámara
        LeanTween.cancel(pivot.gameObject);
        //Si se mueve normal, nos agachamos
        if(movementType == MovementType.Default)
        {
            //Cambiar el tipo de movimiento a AGACHADO
            movementType = MovementType.Crouching;
            //Cambiar el collider activo
            regularCollider.enabled = false;
            crouchingCollider.enabled = true;
            //Mover hacia abajo el pivote de la cámara
            pivot.LeanMoveLocalY(originalPivotYPosition - pivotYDisplacement, 0.25f);
        }
        //Si ya está agachado, se levanta SÓLAMENTE si no tiene un techo encima
        else if(movementType == MovementType.Crouching && ceilingChecker.HasCeiling == false)
        {
            //Cambiar el tipo de movimiento a NORMAL
            movementType = MovementType.Default;
            //Cambiar el collider activo
            regularCollider.enabled = true;
            crouchingCollider.enabled = false;
            //Mover hacia arriba el pivote de la cámara
            pivot.LeanMoveLocalY(originalPivotYPosition, 0.25f);
        }
    }

    //public void Climb(bool onStairs)
    //{
    //    OnStairs = onStairs;
    //    currentSpeed = OnStairs == true ? climbSpeed : movementSpeed;
    //    rb.useGravity = !onStairs;
    //}
}
