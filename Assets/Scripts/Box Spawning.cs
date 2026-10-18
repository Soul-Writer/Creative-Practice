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

    [Header("variables")]
    public bool canSpawn;
    public float timeBetweenItems;

    public int LetterTotal;
    public int ParcelTotal;
    public int LettersToSpawn;
    public int ParcelsToSpawn;
    public int boxesToSpawn;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        canSpawn = true;
        boxesToSpawn = (LetterTotal + ParcelTotal);
        ParcelsToSpawn = ParcelTotal;
        LettersToSpawn = LetterTotal;
    }

    // Update is called once per frame
    void Update()
    {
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

    public IEnumerator SpawnIn()
    {
        Instantiate(objecttoLoad, placeToLoad.position, placeToLoad.rotation);
        yield return new WaitForSeconds(timeBetweenItems);
        canSpawn = true;
        boxesToSpawn -= 1;
    }
}
