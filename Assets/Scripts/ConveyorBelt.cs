using UnityEngine;

public class ConveyorBelt : MonoBehaviour
{
    public float speed;
    public Vector3 direction;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Gets forward direction of conveyor so it knows what direction to send items in
        direction = this.transform.forward;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnCollisionStay(Collision collision)
    {
        //sets the max speed an object can go down at
        collision.gameObject.GetComponent<Rigidbody>().maxLinearVelocity = speed;

        //sends item down the conveyor belt at set speed
        collision.gameObject.GetComponent<Rigidbody>().linearVelocity = direction * speed;
    }
}
