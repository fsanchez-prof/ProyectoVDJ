using UnityEngine;

public class ThirdPersonCombat : MonoBehaviour
{
    //El ataque de la cadena que esté haciendo actualmente
    [SerializeField] private int currentCombo = 0;
    //Cuántos ataques tiene la cadena de golpes
    [SerializeField] private int attackCount = 3;
    //Para saber si puede pasar al siguiente golpe de la cadena de ataques
    [SerializeField] private bool canCombo;

    private Animator anim;
    private Rigidbody rb;

    void Start()
    {
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if(Input.GetMouseButtonDown(0))
        {
            //El primer ataque de la cadena es diferente a los sucesivos
            if(currentCombo == 0)
            {
                Attack();
            }
            //Si no es el primer golpe Y puede continuar la cadena...
            else if(canCombo == true)
            {
                ComboAttack();
            }
        }
    }

    void Attack()
    {
        //Cada vez que se ataca se aumenta en 1 el contador de ataque actual
        currentCombo++;
        //Activar la animación del ataque actual de la cadena
        anim.SetInteger("AttackID", currentCombo);
    }

    void ComboAttack()
    {
        //Bloquear que pueda seguir el combo
        canCombo = false;
        //Cada vez que se ataca se aumenta en 1 el contador de ataque actual
        currentCombo++;
        //Activar la animación del ataque actual de la cadena
        anim.SetInteger("AttackID", currentCombo);
    }

    //Evento de animación que permite continuar la cadena de golpes
    public void EnableCombo()
    {
        canCombo = true;
    }

    //Evento de animación que se llamará cuando termine cualquier animación de ataque
    public void EndOfAttack()
    {
        //Si termina la animación de ataque y no se ha seguido con la cadena de golpes,
        //ya no se puede continuar con el combo
        canCombo = false;
        //El contador de ataques vuelve a empezar
        currentCombo = 0;
        //Reiniciar el parámetro de los ataques
        anim.SetInteger("AttackID", 0);
    }

    //Evento de animación que se llama por los ataques que desplacen al personaje
    public void AddMovement(float movementAmount)
    {
        //Añadir una fuerza hacia donde mira
        rb.AddForce(transform.forward * movementAmount, ForceMode.VelocityChange);
    }
}
