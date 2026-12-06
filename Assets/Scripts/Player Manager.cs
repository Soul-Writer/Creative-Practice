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
    public CameraController cam;
    public BoxSpawning BSpawn;
    public Skill SS;
    public Skill CS;
    public Skill WS;
    public SQLiteInteractions DBI;
    public SceneManuvering SM;

    public bool ended;

    public GameObject NextDayPrompt;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //sets initial vales
        ended = false;
        Pinteract.enabled = true;
        cam.enabled = true;
        pMove.enabled = true;
        Pinteract.day = DBI.SendDayOver();
        NextDayPrompt.SetActive(false);

        //gets player values
        var CurrentPlayerData = DBI.GetCurrentPlayerValues();

        //sets player values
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
        //checks if the player has placed all boxes in scene
        if (Pinteract.boxesPlaced == BSpawn.boxesTotal && ended == false)
        {
            EndUI();
        }
    }

    //sends player values to be updated in the data table
    public void UpdateValues()
    {
        DBI.SavePlayerValues(pMove.speed, BSpawn.timeBetweenItems, Pinteract.carryCapacity, SS.level, WS.level, CS.level, Pinteract.Money);
    }

    //moves ot next scene
    public void MoveToNext()
    {
        DBI.SaveDay();
        SM.ToWinScreen();
    }

    //enables end UI
    public void EndUI()
    {
        DBI.IncreaseDayCount();
        print(DBI.SendDayOver());
        NextDayPrompt.SetActive(true);
        Pinteract.enabled = false;
        cam.enabled = false;
        pMove.enabled = false;
        Cursor.lockState = CursorLockMode.None;
        ended = true;
    }


}
