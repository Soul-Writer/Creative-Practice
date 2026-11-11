using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    public int carryPacity;
    public float reach;
    public float speed;
    public float waitTime;
    public int speedLevel;
    public int carryLevel;
    public int waitLevel;
    public PlayerMovement pMove;
    public PlayerInteractions Pinteract;
    public BoxSpawning BSpawn;
    public Skill SS;
    public Skill CS;
    public Skill WS;
    public SQLiteInteractions DBI;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        pMove.speed = DBI.speedTest();
        Pinteract.range = reach;
        Pinteract.carryCapacity = carryPacity;
        BSpawn.timeBetweenItems = waitTime;
        //SS.level = speedLevel;
        //CS.level = carryLevel;
        //WS.level = waitLevel;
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
        waitTime = BSpawn.timeBetweenItems;
        //waitLevel = WS.level;
        //carryLevel = CS.level;
        //speedLevel = SS.level;
    }
}
