using System.Collections;
using UnityEngine;

public class BoxSpawning : MonoBehaviour
{
    [Header("Game Objects")]
    public GameObject letter;
    public GameObject parcel;
    public GameObject objecttoLoad;

    [Header("Assignables")]
    public Transform placeToLoad;
    public SQLiteInteractions databases;

    [Header("variables")]
    public bool canSpawn;
    public float timeBetweenItems;

    public int LetterTotal;
    public int ParcelTotal;
    public int LettersToSpawn;
    public int ParcelsToSpawn;
    public int boxesToSpawn;
    public int boxesTotal;

    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private void Awake()
    {
    }
    void Start()
    {
        //sets values
        ParcelTotal = databases.Parcels();
        LetterTotal = databases.Letters();
        canSpawn = true;
        ParcelsToSpawn = ParcelTotal;
        LettersToSpawn = LetterTotal;
        boxesToSpawn = (LetterTotal + ParcelTotal);
        boxesTotal = boxesToSpawn;
    }

    // Update is called once per frame
    void Update()
    {
        //spawns boxes if there are boxes left
        if(boxesToSpawn > 0)
        {
            if (canSpawn == true)
            {
                genBox();
                canSpawn = false;
                StartCoroutine(SpawnIn());
            }
        }
    }

    //spawns random box and removes it from the total
    public void genBox()
    {
        if (ParcelsToSpawn > 0 && LettersToSpawn > 0)
        {
            int AorB = Random.Range(0, 10);
            print(AorB);

            if (AorB >=6)
            {
                ParcelsToSpawn -= 1;
                objecttoLoad = parcel;
            }
            else
            {
                LettersToSpawn -= 1;
                objecttoLoad = letter;
            }
        }

        else
        {
            if (ParcelsToSpawn > 0)
            {
                ParcelsToSpawn -= 1;
                objecttoLoad = parcel;
            }
            else if (LettersToSpawn > 0)
            {
                LettersToSpawn -= 1;
                objecttoLoad = letter;
            }
        }
        
    }

    //spanws randomised box, and waits to spawn next
    public IEnumerator SpawnIn()
    {
        Instantiate(objecttoLoad, placeToLoad.position, placeToLoad.rotation);
        yield return new WaitForSeconds(timeBetweenItems);
        canSpawn = true;
        boxesToSpawn -= 1;
    }
}
