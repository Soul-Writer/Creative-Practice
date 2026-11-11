using UnityEngine;
using SQLite;

public class Test
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }
    public float speed { get; set; }

    public int work { get; set; }
    public string word { get; set; }
}

public class PlayerData
{
    [PrimaryKey, AutoIncrement]

    public int ID { get; set; }
    public string Name { get; set; }
    public int DayCount { get; set; }
    public float Money { get; set; }
    public float Speed { get; set; }
    public int CarryCapacity { get; set; }
    public float WaitTime { get; set; }
    public int SpeedLevel { get; set; }
    public int CarryLevel { get; set; }
    public int WaitLevel { get; set; }

}

public class DayData
{
    [PrimaryKey, AutoIncrement]

    public int Day { get; set; }
    public int LetterNumber { get; set; }
    public int ParcelNumber { get; set; }
}