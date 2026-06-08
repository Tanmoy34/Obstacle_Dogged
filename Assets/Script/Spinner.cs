using UnityEngine;

public class Spinner : MonoBehaviour
{
    [SerializeField] Vector3 Rotation;
    [SerializeField] float RotateSpeed = 2.0f;
     
    void Start()
    {
        
    }

    void Update()
    {
        transform.Rotate(Rotation.x * Time.deltaTime * RotateSpeed, Rotation.y * Time.deltaTime * RotateSpeed, Rotation.z * Time.deltaTime * RotateSpeed);
    }
}
