using Unity.VisualScripting;
using UnityEngine;

public class TriggerProjectile : MonoBehaviour
{

    public GameObject Projectiles;
    

    void OnTriggerEnter(Collider other)
    {
        bool IsAlive= false;
        if (!IsAlive && Projectiles)
        {
            Projectiles.SetActive(true);
            IsAlive = true;
            Destroy(gameObject);    
        }
        
    }
    

    void Start()
    {
        
        Projectiles.SetActive(false);
        
    }

    void Update()
    {
        
    }
}
