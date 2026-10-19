using UnityEngine;

public class ConveyorBelt : MonoBehaviour
{
    public float speed;
    public Vector3 direction;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        direction = this.transform.forward;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnCollisionStay(Collision collision)
    {
        collision.gameObject.GetComponent<Rigidbody>().maxLinearVelocity = speed;
        collision.gameObject.GetComponent<Rigidbody>().linearVelocity = direction * speed;
    }
}
