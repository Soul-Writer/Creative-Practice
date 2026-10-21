using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Skill : MonoBehaviour
{
    public string SkillType;
    public TMP_Text skillText;
    public TMP_Text levelText;
    public TMP_Text costText;
    public float increaseAmount;
    public float cost;
    public float costIncrease;
    public int level;
    public int maxLevel;
    public bool canBuy;
    public GameObject Player;
    public GameObject boxs;
    void Start()
    {
        //setting UI elements to relevant values;
        skillText.text = SkillType;
        levelText.text = level.ToString() + "/" + maxLevel.ToString();
        costText.text = cost.ToString();
    }


    public void SpeedIncrease(Button button)
    {
        // calls check function
        MoneyCheck();

        //checks if player can buy and if the skill has capabiity to upgrade
        if(canBuy == true && level < maxLevel)
        {
            //increase speed
            Player.GetComponent<PlayerMovement>().speed += increaseAmount;

            // increase level amount
            level += 1;

            //calls remove function
            RemoveMoney();

            //Update UI
            levelText.text = level.ToString() + "/" + maxLevel.ToString();

            // increase price of skill
            cost += costIncrease;
            costText.text = cost.ToString();
        }

        //check if level max has been reached and dissable button
        if(level >= maxLevel)
        {
            button.interactable = false;
        }
        
    }

    public void CarryIncrease(Button button)
    {
        // calls check function
        MoneyCheck();

        //checks if player can buy and if the skill has capabiity to upgrade
        if (canBuy == true && level < maxLevel)
        {
            //increases carry capacity
            Player.GetComponent<PlayerInteractions>().carryCapacity += Mathf.RoundToInt(increaseAmount);

            // increase level amount
            level += 1;

            //calls remove function
            RemoveMoney();

            //Update UI
            levelText.text = level.ToString() + "/" + maxLevel.ToString();

            // increase price of skill
            cost += costIncrease;
            costText.text = cost.ToString();
        }

        //check if level max has been reached and dissable button
        if (level >= maxLevel)
        {
            button.interactable = false;
        }
    }

    public void WaitIncrease(Button button)
    {
        // calls check function
        MoneyCheck();

        //checks if player can buy and if the skill has capabiity to upgrade
        if (canBuy == true && level < maxLevel)
        {
            // decreases time taken to spawn boxes
            boxs.GetComponent<BoxSpawning>().timeBetweenItems -= increaseAmount;

            // increase level amount
            level += 1;

            //calls remove function
            RemoveMoney();

            //Update UI
            levelText.text = level.ToString() + "/" + maxLevel.ToString();

            // increase price of skill
            cost += costIncrease;
            costText.text = cost.ToString();
        }

        //check if level max has been reached and dissable button
        if (level >= maxLevel)
        {
            button.interactable = false;
        }
    }

    public void MoneyCheck()
    {
        //Grabs money variable from player
        float cash = Player.GetComponent<PlayerInteractions>().Money;

        // checks if the player can afford the upgrade and sets canBuy bool to relevant value
        if (cash >= cost)
        {
            canBuy = true;
        }
        else 
            canBuy = false;
    }

    public void RemoveMoney()
    {
        //gets interactions variable
        var cash = Player.GetComponent<PlayerInteractions>();

        //reduces players money
        cash.Money -= cost;

        //updates UI
        cash.AddMoneyToBank();
    }

}
