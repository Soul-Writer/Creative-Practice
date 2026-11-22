using SQLite;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static UnityEngine.UIElements.UxmlAttributeDescription;

public class SQLiteInteractions : MonoBehaviour
{

    public SQLiteConnection database;
    public SQLiteConnection PlayerData;
    public SQLiteConnection DayData;

    public PlayerManager PM;
    public SceneManuvering SM;

    [Header("Current Player Values")]
    public static int CUID;
    public static int CUDC;

    public void Awake()
    {
        var path = Path.Combine(Application.dataPath,"Test.db");
        print(path);

        database = new SQLiteConnection(path);
        database.CreateTable<Test>();

        var PD = Path.Combine(Application.dataPath, "PlayerData.db");
        print(PD);

        PlayerData = new SQLiteConnection(PD);
        PlayerData.CreateTable<PlayerData>();
        PlayerData.CreateTable<DayData>();

        var DD = Path.Combine(Application.dataPath, "DayData.db");
        print (DD);
        DayData = new SQLiteConnection(DD);
        DayData.CreateTable<DayData>();
    }

    public void Start()
    {
        speedTest();
    }

    public void OnDestroy()
    {
        PM.UpdateValues();
        if(database != null)
            database.Close();
        print("WERE DEAD");

        if (PlayerData != null) 
            PlayerData.Close();

        if (DayData != null) 
            DayData.Close();
    }

    public void IncreaseDayCount()
    {
        CUDC += 1;
    }

    public int SendDayOver()
    {
        return CUDC;
    }

    public float speedTest()
    {
        List<Test> values = database.Query<Test>("SELECT * FROM Test WHERE Id=1");
        float speed = values[0].speed;
        return speed;
    }


    public List<PlayerData> GetCurrentPlayerValues()
    {
        var values = PlayerData.Query<PlayerData>("SELECT * FROM PlayerData WHERE ID=?", CUID);
        CUDC = values[0].DayCount;
        return values;
    }

    public void SavePlayerValues(float speed, float wait, int carry, int SL, int WL, int CL, float money)
    {
        PlayerData.Execute("UPDATE PlayerData SET Speed=? WHERE ID=?", speed, CUID);
        PlayerData.Execute("UPDATE PlayerData SET WaitTime=? WHERE ID=?", wait, CUID);
        PlayerData.Execute("UPDATE PlayerData SET CarryCapacity=? WHERE ID=?", carry, CUID);
        PlayerData.Execute("UPDATE PlayerData SET SpeedLevel=? WHERE ID=?", SL, CUID);
        PlayerData.Execute("UPDATE PlayerData SET WaitLevel=? WHERE ID=?", WL, CUID);
        PlayerData.Execute("UPDATE PlayerData SET CarryLevel=? WHERE ID=?", CL, CUID);
        PlayerData.Execute("UPDATE PlayerData SET Money=? WHERE ID=?", money, CUID);
    }

    public void SaveDay()
    {
        PlayerData.Execute("UPDATE PlayerData SET DayCount=? WHERE ID=?", CUDC, CUID);
    }
    public int Letters()
    {
        int LN;
        List<DayData> load = PlayerData.Query<DayData>("SELECT * FROM DayData INNER JOIN PlayerData ON DayData.day=PlayerData.DayCount WHERE DayCount = ?", CUDC);
        LN = load[0].LetterNumber;
        return LN;
    }
    public int Parcels()
    {
        int PN;
        List<DayData> load = PlayerData.Query<DayData>("SELECT * FROM DayData INNER JOIN PlayerData ON DayData.day=PlayerData.DayCount WHERE DayCount = ?", CUDC);

        PN = load[0].ParcelNumber;
        return PN;
    }

    public void NewLine()
    {
        var newchara = new Test
        {
            speed = 28
        };
        database.Insert(newchara);
    }

    public void SignIn(TMP_InputField text)
    {
        bool inUse = false; 
        inUse= PlayerCheck(text.text, inUse);

        if(inUse == true)
        {
            List<PlayerData> grab = PlayerData.Query<PlayerData>("SELECT * FROM PlayerData WHERE Name=? ", text.text);
            CUID = grab[0].ID;
            CUDC = grab[0].DayCount;
            GetComponent<MainMenu>().UpdateNameText(text.text);
            GetComponent<MainMenu>().AccountReady();
        }
    }

    public void LoadPlayer(int UID)
    {
        List<PlayerData> currentPlayer = PlayerData.Query<PlayerData>("SELECt * FROM PlayerData WHERE ID=?", UID);

    }


    public bool PlayerCheck(string text, bool isreal)
    {
        bool isName = false;
        List<PlayerData> check = PlayerData.Query<PlayerData>("SELECT * FROM PlayerData WHERE Name=?", text);
        foreach (PlayerData data in check)
        {
            if (data.Name == text)
            {
                isName = true;
                print("THEY EXIST");
            }
                
        }

        if (isName)
        {
            isreal = true;
            print("go ahead guy");
            print(isreal);
            return isreal;
        }

        else
        {
            isreal = false;
            print("theres nothing here");
            print(isreal);
            return isreal;
        }
    }

    public void NewPlayer(TMP_InputField text)
    {
        bool doesntExist;
        doesntExist = false;
        doesntExist = PlayerCheck(text.text, doesntExist);
        print(doesntExist);

        if (doesntExist == false)
        {
            string User = text.text;
            var newplayer = new PlayerData
            {
                Name = User,
                Speed = 5,
                DayCount = 1,
                Money = 500,
                CarryCapacity = 1,
                WaitTime = 3,
                SpeedLevel = 0,
                CarryLevel = 0,
                WaitLevel = 0,
            };
            print("adding new player now!!!");
            PlayerData.Insert(newplayer);
            var grab = PlayerData.Query<PlayerData>("SELECT * FROM PlayerData WHERE Name=?", User);
            CUID = grab[0].ID;
            CUDC = grab[0].DayCount;
            GetComponent<MainMenu>().UpdateNameText(User);
            GetComponent<MainMenu>().AccountReady();
        }

        else
        {
            GetComponent<MainMenu>().NameinUse();
        }
    }

}
