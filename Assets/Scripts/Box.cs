using UnityEngine;

public class Box : MonoBehaviour
{
    public float money;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void addMoney(PlayerInteractions player)
    {
        player.Money += money;
    }
}
