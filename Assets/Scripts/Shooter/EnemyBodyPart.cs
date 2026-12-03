using UnityEngine;

public class EnemyBodyPart : MonoBehaviour
{
    [SerializeField] private float damageMultiplier = 1;
    private EnemyHealth enemyHealth;

    void Start()
    {
        enemyHealth = transform.root.GetComponent<EnemyHealth>();
    }

    public void TakeDamage(int damage) 
    {
        damage = Mathf.RoundToInt(damage * damageMultiplier);
        enemyHealth.TakeDamage(damage);
    }
}
