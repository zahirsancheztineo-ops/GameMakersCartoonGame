using System.Security.Cryptography.X509Certificates;
using UnityEngine;

public class EnemyFollow : MonoBehaviour
{
    public float enemymoveSpeed;
    public GameObject playerCharacter;
    public int damage = 25;
    public float attackRange = 2f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
      transform.position = Vector3.MoveTowards(transform.position,playerCharacter.transform.position,enemymoveSpeed*Time.deltaTime);
    }

     public void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            attackPlayer();
            
            Debug.Log("I hit the player");

        }
    }

    void attackPlayer()
    {
        Collider[] hitObjects = Physics.OverlapSphere(transform.position, attackRange);
        foreach (Collider hitObject in hitObjects)

            if (hitObject.CompareTag("Player"))

            {
                Health playerHealth = hitObject.GetComponent<Health>();

                if (playerHealth != null)
                {
                    playerHealth.TakeDamage(damage);
                }
            }
    }




}
