using Unity.VisualScripting;
using UnityEngine;

public class FlyAtPlayer : MonoBehaviour
{
    [SerializeField] Transform Player;
    Vector3 CurrentLocation;
    Vector3 TargetLocation;
     float maxDistanceDelta = 0.2f;
    [SerializeField] float ThrowSpeed = 0.2f;

    void Awake()
    {
         gameObject.SetActive(false);
    }

    void Start()
    {
        TargetLocation = Player.position;
       
        
    }

    void Update()
    {
        MoveToPlayer();
        DestroyWhenReached();
    }

    private void MoveToPlayer()
    {
        CurrentLocation = transform.position;

        maxDistanceDelta = 0.5f * ThrowSpeed;
        transform.position = Vector3.MoveTowards(CurrentLocation, TargetLocation, maxDistanceDelta);
    }

    void DestroyWhenReached()
    {
        bool Destroyed = false;
        if(transform.position  == CurrentLocation && !Destroyed)
        {
            Destroyed = true;
            Destroy(gameObject);
        }
    }
}
