using UnityEditor.Callbacks;

using UnityEngine;

public class Dropper : MonoBehaviour
{
    
    [SerializeField] float TimetoWait  = 2.0f;
    MeshRenderer MymeshRendererh; 
    Rigidbody rb;




    
    
    
    
    void Start()
    {
        MymeshRendererh = GetComponent<MeshRenderer>();
        rb = GetComponent<Rigidbody>();
        ObjectActivation(false);
        
     

    }

     void ObjectActivation( bool activate)
    {
        MymeshRendererh.enabled = activate;
        rb.useGravity = activate;
    }

    void Update()
    {
        if (Time.time > TimetoWait)
        {
            ObjectActivation(true);
        }

    }
}
