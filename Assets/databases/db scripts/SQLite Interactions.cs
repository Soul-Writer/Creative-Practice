using UnityEngine;
using System.IO;
using SQLite;
using System.Collections.Generic;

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

}
