using UnityEngine;

public class boxDeSpawner : MonoBehaviour
{
    public void OnCollisionEnter(Collision collision)
    {
        Destroy(collision.gameObject);
    }

}
