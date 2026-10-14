using UnityEngine;
using UnityEngine.UI;

public class SkillTreeInteractions : MonoBehaviour
{
    public PlayerInteractions PI;
    public CameraController CC;
    public PlayerMovement PM;
    public GameObject skillTreeUI;
    public bool uiVisible;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        skillTreeUI.SetActive(false);
        uiVisible = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            uiVisible = !uiVisible;
            skillTreeUI.SetActive(uiVisible);
            PI.enabled = !uiVisible;
            CC.enabled = !uiVisible;
            PM.enabled = !uiVisible;

            if (uiVisible == true)
                Cursor.lockState= CursorLockMode.None;
            else
                Cursor.lockState= CursorLockMode.Locked;
        }
    }

    public void SpeedIncrease(Button button)
    {
        PM.speed += 20;
        button.interactable = false;
    }

    public void ReachIncrease()
    {

    }

    public void CarryCapacityIncrease()
    {

    }

    public void ShowNeighbors(GameObject[] connections)
    {
        int i = 0;
        foreach (GameObject connection in connections)
        {
            connections[i].SetActive(true);
            i++;
        }
    }
}
