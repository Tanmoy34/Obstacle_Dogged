using UnityEngine;

public class Mover : MonoBehaviour
{

   [SerializeField] float moveSpeed = 2.0f;










    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       Rigidbody rb =  GetComponent<Rigidbody>();
       
    }










    // Update is called once per frame
    void Update()
    {
        MovePlayer();
        
    }

     void MovePlayer()
    {
        float xValue = Input.GetAxis("Horizontal") * Time.deltaTime * moveSpeed;
        float yVlaue = 0.0f;
        float zVlaue = Input.GetAxis("Vertical") * Time.deltaTime * moveSpeed;

        transform.Translate(xValue, yVlaue, zVlaue);
    }
}
