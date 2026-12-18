using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using TMPro;

public class DateRoomScript : MonoBehaviour
{
    public bool unlocked;

    public GameObject image, gameStateObject;
    private GameStateScript gameStateScript;
    public Canvas canvas;
    public GameObject lockButton, startButton, finishButton;
    public TMP_Text lockButtonText, moneyRewardText, rumorRewardText, qualityText;

    public GameObject partner1, partner2;

    public const int NUM_OF_ROLLS = 10;

    public int roomCost;

    private int quality, moneyReward, rumorReward;

    public bool activeDate = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        image = transform.Find("Image").gameObject;
        lockButton = canvas.GetComponent<RectTransform>().Find("LockButton").gameObject;
        lockButtonText = lockButton.GetComponent<RectTransform>().Find("Text").GetComponent<TMP_Text>();
        lockButtonText.text = "$" +roomCost.ToString();
        startButton = canvas.GetComponent<RectTransform>().Find("StartDateButton").gameObject;
        finishButton = canvas.GetComponent<RectTransform>().Find("FinishDateButton").gameObject;
        moneyRewardText = finishButton.GetComponent<RectTransform>().Find("MoneyReward").GetComponent<TMP_Text>();
        rumorRewardText = finishButton.GetComponent<RectTransform>().Find("RumorReward").GetComponent<TMP_Text>();
        qualityText = canvas.GetComponent<RectTransform>().Find("QualityLabel").GetComponent<TMP_Text>();
        gameStateScript = gameStateObject.GetComponent<GameStateScript>();

        if(unlocked)
        {
            image.SetActive(true);
            lockButton.SetActive(false);
            qualityText.gameObject.SetActive(false);
            finishButton.SetActive(false);
            
            startButton.SetActive(true);
        }
        else
        {
            image.SetActive(false);
            lockButton.SetActive(true);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void UnlockRoom()
    {
        if(gameStateScript.money >= roomCost)
        {
            gameStateScript.money -= roomCost;
            unlocked = true;
            image.SetActive(true);
            lockButton.SetActive(false);
        }
    }

    /**
        * Rolls for the quality of a date between two partners.
        * @param partner1 The first partner.
        * @param partner2 The second partner.
    */
    IEnumerator DateRolls()
    {
        activeDate = true;
        quality = 50;
        qualityText.text = quality.ToString() + "%";
        qualityText.gameObject.SetActive(true);
        if((partner1.GetComponent<EmployeeManager>() != null) && (partner2.GetComponent<EmployeeManager>() != null))
        {
            for(int i = 0; i < NUM_OF_ROLLS; i++)
            {
                int employeeRollResult = employeeRoll();
                quality += employeeRollResult;
                quality = Mathf.Clamp(quality, 0, 100);
                yield return new WaitForSeconds(1f);
                qualityText.text = quality.ToString() + "%";
            }
            unlockFinishButton();
        }
        else if((partner1.GetComponent<EmployeeManager>() != null) && (partner2.GetComponent<Monster>() != null))
        {
            for(int i = 0; i < NUM_OF_ROLLS; i++)
            {
                int monsterRollResult = monsterRoll();
                quality += monsterRollResult;
                quality = Mathf.Clamp(quality, 0, 100);
                yield return new WaitForSeconds(1f);
                qualityText.text = quality.ToString() + "%";
            }
            unlockFinishButton();
        }
        else if((partner1.GetComponent<Monster>() != null) && (partner2.GetComponent<EmployeeManager>() != null))
        {
            for(int i = 0; i < NUM_OF_ROLLS; i++)
            {
                int monsterRollResult = monsterRoll();
                quality += monsterRollResult;
                quality = Mathf.Clamp(quality, 0, 100);
                yield return new WaitForSeconds(1f);
                qualityText.text = quality.ToString() + "%";
            }
            unlockFinishButton();
        }
        activeDate = false;
    }

    /**
        * Rolls for the quality of a date between two employees.
        * @return The quality of the date, from -10 to 20.
    */
    private int employeeRoll()
    {
        int roll = Random.Range(0, 100);
        Debug.Log("Roll: " + roll);
        roll += partner1.GetComponent<EmployeeManager>().getHighestStat();
        roll += partner2.GetComponent<EmployeeManager>().getHighestStat();
        Debug.Log("Roll + bonus: " + roll);
        switch (roll)
        {
            case int n when (n < 20):
                return -10;
            case int n when (n < 40):
                return -5;
            case int n when (n < 60):
                return 0;
            case int n when (n < 80):
                return 5;
            default:
                return 10;
        }
    }

    /**
        * Rolls for the quality of a date between an employee and a monster.
        * @return The quality of the date, from -10 to 20.
    */
    private int monsterRoll()
    {
        int roll = Random.Range(0, 100);
        int[] employeeStats = partner1.GetComponent<EmployeeManager>().getStats();
        int[] monsterPrefs = partner2.GetComponent<Monster>().getPreferences();

        for (int i = 0; i < employeeStats.Length; i++)
        {
            int diff = Mathf.Abs(employeeStats[i] - monsterPrefs[i]);
            if (diff < 1) roll += 20;
            else if (diff < 2) roll += 10;
            else if (diff < 3) roll += 5;
            else if (diff < 4) roll += 1;
            else if (diff > 5) roll -= 5;
        }

        switch (roll)
        {
            case int n when (n < 20):
                return -10;
            case int n when (n < 40):
                return -5;
            case int n when (n < 60):
                return 0;
            case int n when (n < 80):
                return 5;
            default:
                return 10;
        }
    }

    public void addDatePartner(GameObject partner)
    {
        if (partner1 == null)
        {
            if((partner2.GetComponent<EmployeeManager>() != null || partner2 == null) || partner.GetComponent<EmployeeManager>() != null)
            {
                partner1 = partner;
                startButton.SetActive(true);
            }
        }
        else if (partner2 == null)
        {
            if(partner1.GetComponent<EmployeeManager>() != null || partner.GetComponent<EmployeeManager>() != null)
            {
                partner2 = partner;
                startButton.SetActive(true);
            }
        } else
        {
            Debug.Log("Date Room is full");
        }
    }

    public void startDate()
    {
        if(partner1 != null && partner2 != null)
        {
            startButton.SetActive(false);
            StartCoroutine(DateRolls());
        }
    }

    IEnumerator clearSlot(int slot)
    {
        yield return new WaitForSeconds(5);
        if(activeDate == false) {
            if(slot == 1) {
                startButton.SetActive(false);
                if(partner1.GetComponent<EmployeeManager>() != null)
                {
                    partner1.GetComponent<EmployeeManager>().returnToSlot();
                } else
                {
                    partner1.GetComponent<Monster>().returnToSlot();
                }
                partner1 = null;
                //return partner to their normal place
            }
            else {
                startButton.SetActive(false);
                if(partner2.GetComponent<EmployeeManager>() != null)
                {
                    partner2.GetComponent<EmployeeManager>().returnToSlot();
                } else
                {
                    partner2.GetComponent<Monster>().returnToSlot();
                }
                partner2 = null;
                //return partner to their normal place
            }
        }
    }

    private void unlockFinishButton()
    {
        calculateReward();
        moneyRewardText.text = "Money Earned: $" + moneyReward.ToString();
        rumorRewardText.text = "Rumors Silenced: " + rumorReward.ToString();
        finishButton.SetActive(true);
    }

    public void endDate()
    {
        /*if(partner1.GetComponent<EmployeeManager>() == null)
        {
            // call monster for gimmicks & give monster bonuses
        } else if(partner2.GetComponent<EmployeeManager>() == null)
        {
            // call monster for gimmicks & give monster bonuses
        } */
        gameStateScript.money += moneyReward;
        gameStateScript.rumorProgress -= rumorReward;
        finishButton.SetActive(false);
        qualityText.gameObject.SetActive(false);
        activeDate = false;
    }

    private void calculateReward()
    {
        moneyReward = quality * 10; //placeholder value, will be changed to a more complex formula later
        rumorReward = quality * 5;
    }
}
