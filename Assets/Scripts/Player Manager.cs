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

    public GameObject NextDayPrompt;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        NextDayPrompt.SetActive(false);
        var CurrentPlayerData = DBI.GetCurrentPlayerValues();

        pMove.speed = CurrentPlayerData[0].Speed;
        Pinteract.carryCapacity = CurrentPlayerData[0].CarryCapacity;
        BSpawn.timeBetweenItems = CurrentPlayerData[0].WaitTime;
        SS.level = CurrentPlayerData[0].SpeedLevel;
        CS.level = CurrentPlayerData[0].CarryLevel;
        WS.level = CurrentPlayerData[0].WaitLevel;
        Pinteract.Money = CurrentPlayerData[0].Money;
    }

    // Update is called once per frame
    void Update()
    {
        if (Pinteract.boxesPlaced == BSpawn.boxesToSpawn)
        {
            NextDayPrompt.SetActive(true);
        }
    }

    public void UpdateValues()
    {
        DBI.SavePlayerValues(pMove.speed, BSpawn.timeBetweenItems, Pinteract.carryCapacity, SS.level, WS.level, CS.level, Pinteract.Money);
    }


}
