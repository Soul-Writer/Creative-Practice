using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    public int carryPacity;
    public float reach;
    public float speed;
    public PlayerMovement pMove;
    public PlayerInteractions Pinteract;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        pMove.speed = speed;
        Pinteract.range = reach;
        Pinteract.carryCapacity = carryPacity;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void UpdateValues()
    {
        speed = pMove.speed;
        reach = Pinteract.range;
        carryPacity = Pinteract.carryCapacity;
    }
}
