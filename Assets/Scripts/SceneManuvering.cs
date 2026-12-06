using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneManuvering : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    //function to load to different scenes 
    public void BacktoMain()
    {
        SceneManager.LoadSceneAsync("sign in");
    }

    public void ToMainGame()
    {
        SceneManager.LoadSceneAsync("Test");
    }

    public void ToWinScreen()
    {
        SceneManager.LoadSceneAsync("middle");
    }
}
