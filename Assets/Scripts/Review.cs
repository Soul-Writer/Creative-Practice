using TMPro;
using UnityEngine;


public class Review : MonoBehaviour
{
    public SQLiteInteractions Database;

    public TMP_Text PName;
    public TMP_Text PDay;
    public TMP_Text PMoney;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //review page - sets player values to text assets on screen
        var player = Database.GetCurrentPlayerValues();

        PName.text += player[0].Name;
        PDay.text += (player[0].DayCount - 1).ToString();
        PMoney.text += player[0].Money.ToString("F2");
    }
}
