using UnityEngine;

public class PlayerInteractions : MonoBehaviour
{
    public Camera cam;
    public float range;
    public Transform pickUpPlace;
    public Transform dropPoint;
    public bool canPickUp;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        canPickUp = true;
    }

    // Update is called once per frame
    void Update()
    {
        Ray ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, range) && Input.GetKeyDown(KeyCode.Mouse0))
        {
            interactions(hit);

        }

        if (canPickUp == false && Input.GetKeyDown(KeyCode.Q))
        {
            print("bleh");
            hit.transform.parent = null;
            hit.transform.position = dropPoint.position;
            hit.rigidbody.useGravity = true;
            canPickUp = true;
        }

    }

    public void interactions(RaycastHit item)
    {
        if (item.rigidbody && item.transform.tag == "pickup" && canPickUp == true)
        {
            item.transform.position = pickUpPlace.position;
            item.transform.parent = pickUpPlace;
            item.rigidbody.useGravity = false;
            canPickUp = false;
        }

        
    }
}
