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