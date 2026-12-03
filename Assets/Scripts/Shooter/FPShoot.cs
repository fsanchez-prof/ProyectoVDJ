using UnityEngine;

//Si no se añade el serializable, no puede verse en el editor
[System.Serializable]
public struct WeaponStats
{
    public int Damage;
    public float FireRate;
    public float WeaponRange;
    //Dispersión desde la cadera y apuntando
    public float Spread;
    public float AimingSpread;
    //Field Of View de la cámara desde la cadera y apuntando
    public float RegularFOV;
    public float AimingFOV;
}

public enum WeaponState
{
    NotAiming, Aiming
}

public class FPShoot : MonoBehaviour
{
    [SerializeField] protected WeaponStats stats;

    [SerializeField] private WeaponState state;

    //El animator del modelo de los brazos
    private Animator armsAnim;

    //Timer para la cadencia de disparo automatico
    private float timeToShoot = 0;

    private Vector3 randomSpread;

    //Controla si usa la dispersión desde la cadera o apuntando
    private float currentSpread;

    private Camera cam;

    //La posición original de los brazos con el arma
    private Vector3 defaultArmsPosition;

    void Start()
    {
        cam = Camera.main;
        //De normal, la dispersión es la que tenga desde la cadera
        currentSpread = stats.Spread;
        //Busca el primer componente Animator entre sus objetos hijo
        armsAnim = GetComponentInChildren<Animator>();
        defaultArmsPosition = armsAnim.transform.localPosition;
    }

    void Update()
    {
        //Incluir el timer con Time.time para que el disparo sea automático
        if (Input.GetMouseButton(0) && Time.time >= timeToShoot)
        {
            //Para usar una cadencia real de balas por segundo, se utiliza este cálculo
            timeToShoot = Time.time + 1f / stats.FireRate;
            Shoot();
        }

        if (Input.GetMouseButtonDown(1))
        {
            Aim();
        }

        if (Input.GetMouseButtonUp(1))
        {
            StopAiming();
        }
    }

    void Shoot()
    {
        //Esta funcion calcula un rayo que va desde la camara hacia una posicion exacta de la pantalla
        //En este caso, para que vaya al centro la posicion es 0.5 en X y en Y
        //El valor del eje Z siempre se pone ese para que no de fallos (o eso dice Unity...)
        Ray ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, cam.nearClipPlane));

        //Calcular una dispersión aleatoria
        randomSpread.x = Random.Range(-currentSpread, currentSpread);
        randomSpread.y = Random.Range(-currentSpread, currentSpread);
        randomSpread.z = Random.Range(-currentSpread, currentSpread);

        //Desplazar la dirección del disparo con la dispersión calculada
        ray.direction += randomSpread;
        ray.direction.Normalize();

        //Dibujar el rayo del disparo
        Debug.DrawRay(ray.origin, ray.direction * stats.WeaponRange, Color.indianRed, 1);

        //Para saber que ha golpeado el raycast, hay que usar una variable de tipo Raycasthit que guarda mucha infos
        if (Physics.Raycast(ray, out RaycastHit hit, stats.WeaponRange))
        {
            Debug.Log($"He disparado a: {hit.collider}");

            //Si encuentra un componente BodyPart, ejecuta su función de recibir daño
            if (hit.collider.TryGetComponent(out EnemyBodyPart bodyPart))
            {
                bodyPart.TakeDamage(stats.Damage);
                return;
            }
            //Si encuentra directamente el EnemyHealth, le quita vida
            if (hit.collider.TryGetComponent(out EnemyHealth enemyHealth))
            {
                enemyHealth.TakeDamage(stats.Damage);
            }
        }
    }

    void Aim()
    {
        state = WeaponState.Aiming;
        currentSpread = stats.AimingSpread;
        //Cancelar todos los tweens de este objeto y los brazos
        LeanTween.cancel(gameObject);
        LeanTween.cancel(armsAnim.gameObject);
        //Modifica un valor numérico con suavizado, pero no actualiza ninguna variable
        //Hay que añadir en su Update que ejecute una función que reciba un float como parámetro
        LeanTween.value(gameObject, stats.RegularFOV, stats.AimingFOV, 0.1f).setOnUpdate(ChangeCameraFOV);
        //Hacer un tween para mover los brazos a la posición correcta de apuntado
        armsAnim.transform.LeanMoveLocal(new Vector3(0, defaultArmsPosition.y, 0), 0.1f);
        armsAnim.SetBool("IsAiming", true);
    }

    void StopAiming()
    {
        state = WeaponState.NotAiming;
        currentSpread = stats.Spread;
        //Cancelar todos los tweens de este objeto y los brazos
        LeanTween.cancel(gameObject);
        LeanTween.cancel(armsAnim.gameObject);
        //Mismo tween pero de FOV de apuntado a FOV normal
        LeanTween.value(gameObject, stats.AimingFOV, stats.RegularFOV, 0.1f).setOnUpdate(ChangeCameraFOV);
        //Hacer un tween para mover los brazos a la posición correcta de apuntado
        armsAnim.transform.LeanMoveLocal(defaultArmsPosition, 0.1f);
        armsAnim.SetBool("IsAiming", false);
    }

    void ChangeCameraFOV(float fov)
    {
        cam.fieldOfView = fov;
    }
}
