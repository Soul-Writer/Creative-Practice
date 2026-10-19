using NUnit.Framework;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PlayerInteractions : MonoBehaviour
{
    public Camera cam;
    public float range;
    public Transform pickUpPlace;
    public Transform PickUpBase;
    public Transform dropPoint;
    public bool canPickUp;
    public GameObject itemInHand;
    public List<GameObject> itemsHeld;
    public int carryCapacity;
    public int carryCurrent;
    public float Money;

    public TMP_Text bank;

    public int APrice;
    public int BPrice;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        PickUpBase.position = pickUpPlace.position;
        carryCurrent = 0;
        canPickUp = true;
    }

    // Update is called once per frame
    void Update()
    {
        Ray ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, range) && Input.GetKeyDown(KeyCode.Mouse0) && hit.transform.tag!= "Placement")
        {
            interactions(hit);

        }

        if (itemInHand!= null && Input.GetKeyDown(KeyCode.Mouse0) && hit.transform.tag == "Placement")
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

            carryCurrent += 1;
            item.transform.position = pickUpPlace.position;
            item.transform.parent = this.transform;
            item.transform.rotation = this.transform.rotation;
            item.rigidbody.useGravity = false;
            item.rigidbody.angularVelocity = new Vector3(0, 0, 0);
            item.rigidbody.linearVelocity = new Vector3(0, 0, 0);
            itemInHand = item.transform.gameObject;
            MoveHandPlace(item.transform.localScale.y);
            itemsHeld.Add(item.transform.gameObject);
            item.transform.GetComponent<Collider>().enabled = false;
            if(carryCurrent == carryCapacity)
            {
                canPickUp = false;
            }
        }

        
    }

    public void MoveHandPlace(float direction)
    {
        float newY = pickUpPlace.position.y + direction;
        Vector3 newPos = new Vector3(pickUpPlace.position.x, newY, pickUpPlace.position.z);
        pickUpPlace.transform.position = newPos;
    }

    public void GetItemType(RaycastHit place)
    {
        Box box = itemInHand.GetComponent<Box>();
        LayerMask HeldItem;
        HeldItem = itemInHand.layer;

        if(HeldItem == place.transform.gameObject.layer)
        {
            box.addMoney(this);
            itemInHand.transform.parent = null;
            itemInHand.transform.position = place.transform.position;
            itemInHand.transform.GetComponent<Collider>().enabled = true;
            itemInHand.GetComponent<Rigidbody>().useGravity = true;
            canPickUp = true;
            AddMoneyToBank();
            if ((carryCurrent-1) > 0)
            {
                itemsHeld.Remove(itemInHand);
                carryCurrent -= 1;
                itemInHand = itemsHeld[carryCurrent - 1];

                MoveHandPlace(-place.transform.localScale.y);
            }
            else if ((carryCurrent-1) <= 0)
            {
                itemsHeld.Remove(itemInHand);
                carryCurrent = 0;
                pickUpPlace.position = PickUpBase.position;
                itemInHand = null;
            }
        }
        else
        {
            print("nuh uh");
        }
    }

    public void AddMoneyToBank()
    {
        bank.text = Money.ToString();
    }




}
