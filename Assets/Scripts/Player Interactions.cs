using UnityEngine;

public class PlayerInteractions : MonoBehaviour
{
    public Camera cam;
    public float range;
    public Transform pickUpPlace;
    public Transform dropPoint;
    public bool canPickUp;
    public GameObject itemInHand;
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

        if (canPickUp==false && Input.GetKeyDown(KeyCode.Mouse0) && hit.transform.tag == "Placement")
        {
            GetItemType(hit);
        }

        if (canPickUp == false && Input.GetKeyDown(KeyCode.Q))
        {
            print("bleh");
            itemInHand.transform.parent = null;
            itemInHand.transform.position = dropPoint.position;
            itemInHand.GetComponent<Rigidbody>().useGravity = true;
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
            itemInHand = item.transform.gameObject;
        }

        
    }

    public void GetItemType(RaycastHit place)
    {
        LayerMask HeldItem;
        HeldItem = itemInHand.layer;

        if(HeldItem == place.transform.gameObject.layer)
        {
            itemInHand.transform.parent = null;
            itemInHand.transform.position = place.transform.position;
            itemInHand.GetComponent<Rigidbody>().useGravity = true;
            canPickUp = true;
        }
        else
        {
            print("nuh uh");
        }
    }
}
