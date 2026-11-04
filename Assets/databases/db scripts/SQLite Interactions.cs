using UnityEngine;
using System.IO;
using SQLite;
using System.Collections.Generic;
using UnityEngine.UI;
using TMPro;

public class SQLiteInteractions : MonoBehaviour
{

    public SQLiteConnection database;
    public SQLiteConnection PlayerData;

    public PlayerManager PM;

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
    }

    public void Start()
    {
        speedTest();
    }

    public void OnDestroy()
    {
        PM.UpdateValues();
        SaveSpeed(PM.speed);
        if(database != null)
            database.Close();
        print("WERE DEAD");

        if (PlayerData != null) 
            PlayerData.Close();
    }

    public float speedTest()
    {
        List<Test> values = database.Query<Test>("SELECT * FROM Test WHERE Id=1");
        float speed = values[0].speed;
        return speed;
    }

    public void SaveSpeed(float speed)
    {
        database.Execute("UPDATE Test SET speed = ? WHERE Id = 1", speed);
    }

    public void NewLine()
    {
        var newchara = new Test
        {
            speed = 28
        };
        database.Insert(newchara);
    }

    public void AddString(TMP_InputField text)
    {
        string username = text.text;
        var newguy = new Test
        {
            word = username
        };

        database.Insert(newguy);
    }

    public void NameTest()
    {
        PlayerData.Execute("UPDATE PlayerData SET name = ? WHERE ID = 1", "Ya Mum");
    }

    public void PlayerCheck(TMP_InputField text)
    {
        bool isName = false;
        List<Test> check = database.Query<Test>("SELECT * FROM Test WHERE word=?", text.text);
        foreach (Test test in check)
        {
            if (test.word == text.text)
            {
                isName = true;
                print("THEY EXIST");
            }
                
        }

        if (isName)
        {
            print("go ahead guy");
        }

        else
            print("wtf u doin");
    }

    public void NewPlayer(TMP_InputField text)
    {
        string User = text.text;
        var newplayer = new PlayerData
        {
            Name = User
        };

        PlayerData.Insert(newplayer);
    }

}
