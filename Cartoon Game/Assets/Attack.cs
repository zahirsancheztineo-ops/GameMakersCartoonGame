using UnityEngine;

public class Attack : MonoBehaviour
{

    public int damage = 25;
    public float attackRange = 2f;
    
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            attackEnemy();
        }
    }


void attackEnemy()
{
    Collider[] hitObjects = Physics.OverlapSphere(transform.position, attackRange);
    foreach (Collider hitObject in hitObjects)
     
     if (hitObject.CompareTag("Enemy"))
        
        {
        Health enemyHealth = hitObject.GetComponent<Health>();

        if (enemyHealth != null)
        {
            enemyHealth.TakeDamage(damage);
        }
    }
}
}