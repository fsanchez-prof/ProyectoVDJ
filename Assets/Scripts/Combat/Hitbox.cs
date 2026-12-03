using UnityEngine;
using System.Collections.Generic;

public class Hitbox : MonoBehaviour
{
    [SerializeField] private int damage = 20;

    //Guarda los enemigos a los que ya haya quitado vida
    private List<GameObject> damagedEnemies = new();

    //Cuando la hitbox termine de "usarse", reinicia la lista de enemigos dañados
    private void OnDisable()
    {
        damagedEnemies.Clear();
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Enemy") == true)
        {
            TryDamageEnemy(other.gameObject);
        }
    }

    void TryDamageEnemy(GameObject enemy)
    {
        //Comprueba si el enemigo detectado ya está en la lista de enemigos dañados
        //Si no lo está, le aplica el daño y lo guarda en la lista
        if(damagedEnemies.Contains(enemy) == false)
        {
            damagedEnemies.Add(enemy);
            enemy.GetComponent<EnemyHealth>().TakeDamage(damage);
        }
    }
}
