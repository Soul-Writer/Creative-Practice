using UnityEngine;
using System.IO;
using SQLite;
using System.Collections.Generic;
using UnityEngine.UI;
using TMPro;

public class SQLiteInteractions : MonoBehaviour
{

    public SQLiteConnection database;

    public PlayerManager PM;

    public void Awake()
    {
        var path = Path.Combine(Application.dataPath,"Test.db");
        print(path);

        database = new SQLiteConnection(path);
        database.CreateTable<Test>();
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

    //public void PlayerCheck(TMP_InputField text)
    //{
    //    var check = database.Query<Test>("SELECT * FROM Test WHERE word=?", text.text);
    //    if (check.ToString() == text.text)
    //    {
    //        print("player found!");
    //    }
    //    else
    //        print("WHAT THE HELL ARE YOU SAYING RN??");
    //}

}
