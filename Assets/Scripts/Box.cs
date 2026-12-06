using UnityEngine;

public class Box : MonoBehaviour
{
    public float money;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    //adds money based off of value is set
    public void addMoney(PlayerInteractions player)
    {
        player.Money += money;
    }
}
