using UnityEngine;

public class CeilingChecker : GroundChecker
{
    //Crear una variable propia HasCeiling que devuelve exactamente el mismo valor
    //que tenga la variable IsGrounded de la clase base
    //Si, soy un cutre, pero es lo más programador que se puede hacer
    public bool HasCeiling => IsGrounded;
}
