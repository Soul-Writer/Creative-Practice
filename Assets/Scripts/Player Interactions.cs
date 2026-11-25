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
    public int boxesPlaced;
    public int day;

    public TMP_Text bank;

    public int APrice;
    public int BPrice;


    void Start()
    {
        bank.text = Money.ToString("F2");
        boxesPlaced = 0;
        //sets base for hand location
        PickUpBase.position = pickUpPlace.position;

        //establishes that player is holding nothing at start of game 
        carryCurrent = 0;

        //guarentees player can pick up things from teh start of the level
        canPickUp = true;
    }

    void Update()
    {
        //Gets point from where the player is looking
        Ray ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        RaycastHit hit;

        //checks if the player is looking at and trying to interact with something that may be a box
        if (Physics.Raycast(ray, out hit, range) && Input.GetKeyDown(KeyCode.Mouse0) && hit.transform.tag!= "Placement")
        {
            //call function
            interactions(hit);

        }

        //checks if what player is trying to interact with is a place wher the player can put down a box and if the player is actually holding something
        if (itemInHand!= null && Input.GetKeyDown(KeyCode.Mouse0) && hit.transform.tag == "Placement")
        {

            //call function
            GetItemType(hit);
        }

        //if (canPickUp == false && Input.GetKeyDown(KeyCode.Q))
        //{
        //    print("bleh");
        //    itemInHand.transform.parent = null;
        //    itemInHand.transform.position = dropPoint.position;
        //    itemInHand.GetComponent<Rigidbody>().useGravity = true;
        //    canPickUp = true;
        //}

    }

    //function that grabs item the player is looking at 
    public void interactions(RaycastHit item)
    {
        //checks if the item is taged as being able to be picked up and if the player can actually pick it up
        if (item.rigidbody && item.transform.tag == "pickup" && canPickUp == true)
        {
            //adds to capacity
            carryCurrent += 1;

            //sets item to be in the same position as their "hand"
            item.transform.position = pickUpPlace.position;
            item.transform.parent = this.transform;
            item.transform.rotation = this.transform.rotation;

            //edits to items rigidbody to make sure it stays still in the players hand
            item.rigidbody.useGravity = false;

            //makes sure whatever velocity it had before entering hand gets reduced to nothing
            item.rigidbody.angularVelocity = new Vector3(0, 0, 0);
            item.rigidbody.linearVelocity = new Vector3(0, 0, 0);

            //sets item in hand to most recently picked up object
            itemInHand = item.transform.gameObject;

            //moves hand location up so next item grabbed can be stacked on top
            MoveHandPlace(item.transform.localScale.y);

            //adds new item to a list storing all items the player has held
            itemsHeld.Add(item.transform.gameObject);

            //disables items collider to stop it from hitting game objects while in the players hand
            item.transform.GetComponent<Collider>().enabled = false;

            //checks if the players carry capacity is full and disables their ability to pick things up if so
            if(carryCurrent == carryCapacity)
            {
                canPickUp = false;
            }
        }

        
    }

    //moves hand location
    public void MoveHandPlace(float direction)
    {
        //gets position above current object 
        float newY = pickUpPlace.position.y + direction;

        //creates new position
        Vector3 newPos = new Vector3(pickUpPlace.position.x, newY, pickUpPlace.position.z);

        //sets hand to new position
        pickUpPlace.transform.position = newPos;
    }

    public void GetItemType(RaycastHit place)
    {
        //gets box code from item
        Box box = itemInHand.GetComponent<Box>();

        //stores layer of item held
        LayerMask HeldItem;
        HeldItem = itemInHand.layer;

        //checks if th eitem being held's layer matches the layer of the place the player is looking at
        if(HeldItem == place.transform.gameObject.layer)
        {
            //calls function in box code
            box.addMoney(this);

            boxesPlaced += 1;

            //removes the item from the player
            itemInHand.transform.parent = null;

            //sets position to location they are looking at
            itemInHand.transform.position = place.transform.position;

            //re enables collide
            itemInHand.transform.GetComponent<Collider>().enabled = true;

            //lets box use gravity again
            itemInHand.GetComponent<Rigidbody>().useGravity = true;

            //lets the player pick things up again if they couldn't
            canPickUp = true;

            //calls function
            AddMoneyToBank();

            //checks if the item that is about to be removed is NOT the last one in hand
            if ((carryCurrent-1) > 0)
            {
                //removes item from list
                itemsHeld.Remove(itemInHand);

                //redices amount
                carryCurrent -= 1;

                //sets item in hand to the object now last in the list
                itemInHand = itemsHeld[carryCurrent - 1];

                MoveHandPlace(-place.transform.localScale.y);
            }
            //checks if the item that is about to be removed is the last one in hand
            else if ((carryCurrent-1) <= 0)
            {
                //removes item from list
                itemsHeld.Remove(itemInHand);

                //sets amount carrying to 0
                carryCurrent = 0;

                //resets hand to base location
                pickUpPlace.position = PickUpBase.position;

                //sets item held to nothing
                itemInHand = null;
            }
        }
        else
        {
            //debug line
            print("nuh uh");
        }
    }

    public void AddMoneyToBank()
    {
        //UI update to make currency text reflect money amount
        bank.text = Money.ToString("F2");
    }




}
