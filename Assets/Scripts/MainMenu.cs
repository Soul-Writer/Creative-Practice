using TMPro;
using UnityEngine;

public class MainMenu : MonoBehaviour
{
    [Header("Panels")]
    public GameObject createAccount;
    public GameObject startPage;
    public GameObject signIn;
    public GameObject accountready;

    [Header ("Text objects")]
    public GameObject nameInuseText;
    public TMP_Text playerName;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //sets initial values
        nameInuseText.SetActive(false);
        startPage.SetActive(true);
        createAccount.SetActive(false);
        signIn.SetActive(false);
        accountready.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    //enables text
    public void NameinUse()
    {
        nameInuseText.SetActive(true);
    }

    //moves to next page
    public void AccountReady()
    {
        signIn.SetActive(false);
        createAccount.SetActive(false);
        accountready.SetActive(true);
    }

    //sign in page enables
    public void SignInPage()
    {
        startPage.SetActive(false);
        signIn.SetActive(true);
    }

    //create account page enables
    public void CreatePage()
    {
        startPage.SetActive(false);
        createAccount.SetActive(true);
    }
    
    //lets player go back to main menu
    public void BackToStart()
    {
        signIn.SetActive(false);
        createAccount.SetActive(false);
        startPage.SetActive(true);
    }

    //changes UI
    public void UpdateNameText(string name)
    {
        playerName.text = name;
    }

    //Quit
    public void leave()
    {
        Application.Quit();
    }
}
