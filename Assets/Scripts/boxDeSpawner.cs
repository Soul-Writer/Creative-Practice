using UnityEngine;

public class boxDeSpawner : MonoBehaviour
{
    //destroys box when collision occurs
    public void OnCollisionEnter(Collision collision)
    {
        Destroy(collision.gameObject);
    }

}
