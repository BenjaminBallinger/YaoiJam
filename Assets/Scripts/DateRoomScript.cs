using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using TMPro;

public class DateRoomScript : MonoBehaviour
{
    public int id;
    public bool unlocked;
    public GameObject image, gameStateObject;
    private GameStateScript gameStateScript;
    public Canvas canvas;
    public IEnumerator thingToStop;
    public GameObject lockButton, startButton, finishButton;
    public TMP_Text lockButtonText, moneyRewardText, rumorRewardText, qualityText, splashText;

    private string[] positiveSplash = new string[] { "Things are going swimmingly", "They seem to be hitting it off pretty well", "Love is in the air!", "*Kissy Faces*", "<3"};
    private string[] neutralSplash = new string[] { "They’re certainly in the date room together…", "How is the date going, you ask? Well, it’s going", "They’re not tearing each other’s faces off, but they’re not exactly making love either"};
    private string[] negativeSplash = new string[] {"Oh, yikes… that’s not…", "Should we stop them?", "You hear a loud scuffling noise coming from the date room. It’s probably fine… *screams of terror*"};

    public GameObject partner1, partner2;

    public const int NUM_OF_ROLLS = 10;

    public int roomCost;
    public int[] employeeStats;
    public int[] MonsterManagerPrefs;

    public int quality, moneyReward, rumorReward;
    private bool splashing = false;

    public bool activeDate = false, occupied = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        image = transform.Find("Image").gameObject;
        lockButton = canvas.GetComponent<RectTransform>().Find("LockButton").gameObject;
        lockButtonText = lockButton.GetComponent<RectTransform>().Find("Text").GetComponent<TMP_Text>();
        lockButtonText.text = "Unlock:\n$" +roomCost.ToString();
        startButton = canvas.GetComponent<RectTransform>().Find("StartDateButton").gameObject;
        finishButton = canvas.GetComponent<RectTransform>().Find("FinishDateButton").gameObject;
        moneyRewardText = finishButton.GetComponent<RectTransform>().Find("MoneyReward").GetComponent<TMP_Text>();
        rumorRewardText = finishButton.GetComponent<RectTransform>().Find("RumorReward").GetComponent<TMP_Text>();
        qualityText = canvas.GetComponent<RectTransform>().Find("QualityLabel").GetComponent<TMP_Text>();
        splashText = canvas.GetComponent<RectTransform>().Find("SplashText").GetComponent<TMP_Text>();
        gameStateScript = gameStateObject.GetComponent<GameStateScript>();
        if(!unlocked) unlocked = PlayerPrefs.GetInt("room"+id) == 1;

        if(unlocked)
        {
            lockButton.SetActive(false);
            qualityText.gameObject.SetActive(false);
            splashText.gameObject.SetActive(false);
            finishButton.SetActive(false);
            startButton.SetActive(false);
        }
        else
        {
            lockButton.SetActive(true);
            qualityText.gameObject.SetActive(false);
            splashText.gameObject.SetActive(false);
            finishButton.SetActive(false);
            startButton.SetActive(false);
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
            PlayerPrefs.SetInt("room"+id, 1);
        }
    }

    /**
        * Rolls for the quality of a date between two partners.
        * @param partner1 The first partner.
        * @param partner2 The second partner.
    */
    public IEnumerator DateRolls()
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
                yield return new WaitForSeconds(2f);
                qualityText.text = quality.ToString() + "%";
            }
            unlockFinishButton();
        }
        else if((partner1.GetComponent<EmployeeManager>() != null) && (partner2.GetComponent<MonsterManager>() != null))
        {
            partner2.GetComponent<MonsterManager>().preDateGimmick(partner1);
            partner2.GetComponent<MonsterManager>().activeDate = true;
            for(int i = 0; i < NUM_OF_ROLLS; i++)
            {
                int MonsterManagerRollResult = MonsterManagerRoll(partner2);
                quality += MonsterManagerRollResult;
                quality = Mathf.Clamp(quality, 0, 100);
                partner2.GetComponent<MonsterManager>().postRollGimmick(partner1);
                yield return new WaitForSeconds(2.5f);
                qualityText.text = quality.ToString() + "%";
            }
            partner2.GetComponent<MonsterManager>().postDateGimmick(partner1);
            unlockFinishButton();
        }
        else if((partner1.GetComponent<MonsterManager>() != null) && (partner2.GetComponent<EmployeeManager>() != null))
        {
            partner1.GetComponent<MonsterManager>().preDateGimmick(partner1);
            partner1.GetComponent<MonsterManager>().activeDate = true;
            for(int i = 0; i < NUM_OF_ROLLS; i++)
            {
                int MonsterManagerRollResult = MonsterManagerRoll(partner1);
                quality += MonsterManagerRollResult;
                quality = Mathf.Clamp(quality, 0, 100);
                partner1.GetComponent<MonsterManager>().postRollGimmick(partner2);
                yield return new WaitForSeconds(2.5f);
                qualityText.text = quality.ToString() + "%";
            }
            partner1.GetComponent<MonsterManager>().postDateGimmick(partner1);
            unlockFinishButton();
        }
        activeDate = false;
    }

    IEnumerator stallPrevention()
    {
        yield return new WaitForSeconds(7.5f);
        if(finishButton.activeSelf)
        {
            endDate();
        }
    }

    /**
        * Rolls for the quality of a date between two employees.
        * @return The quality of the date, from -10 to 20.
    */
    private int employeeRoll()
    {
        int roll = Random.Range(0, 100);
        roll += partner1.GetComponent<EmployeeManager>().getHighestStat();
        roll += partner2.GetComponent<EmployeeManager>().getHighestStat();
        Debug.Log("roll " + roll);
        if(roll%10 == 0 && !splashing)
        {
            Debug.Log("splash text");
            if(roll > 60)
            {
                splashText.text = positiveSplash[Random.Range(0, positiveSplash.Length)];
            }
            else if(roll < 40)
            {
                splashText.text = negativeSplash[Random.Range(0, negativeSplash.Length)];
            }
            else
            {
                splashText.text = neutralSplash[Random.Range(0, neutralSplash.Length)];
            }
            StartCoroutine(playSplashText());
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

    /**
        * Rolls for the quality of a date between an employee and a MonsterManager.
        * @return The quality of the date, from -10 to 20.
    */
    private int MonsterManagerRoll(GameObject MonsterManager)
    {
        int roll = Random.Range(0, 100);
        if(partner1 == null || partner2 == null)
        {
            return -1;
        }
        if (partner1.GetComponent<EmployeeManager>() != null)
        {
             employeeStats = partner1.GetComponent<EmployeeManager>().getStats();
        }
        else
        {
             MonsterManagerPrefs = partner1.GetComponent<MonsterManager>().getPreferences();
        }
        if (partner2.GetComponent<EmployeeManager>() != null)
        {
             employeeStats = partner2.GetComponent<EmployeeManager>().getStats();
        }
        else
        {
             MonsterManagerPrefs = partner2.GetComponent<MonsterManager>().getPreferences();
        }


        roll += MonsterManager.GetComponent<MonsterManager>().midRollGimmick();

        for (int i = 0; i < employeeStats.Length; i++)
        {
            int diff = Mathf.Abs(employeeStats[i] - MonsterManagerPrefs[i]);
            if (diff < 1) roll += 20;
            else if (diff < 2) roll += 10;
            else if (diff < 3) roll += 5;
            else if (diff < 4) roll += 1;
            else if (diff > 5) roll -= 5;
        }
        if(roll%10 == 0 && splashing)
        {
            Debug.Log("splash text");
            if(roll > 60)
            {
                splashText.text = positiveSplash[Random.Range(0, positiveSplash.Length)];

            }
            else if(roll < 40)
            {
                splashText.text = negativeSplash[Random.Range(0, negativeSplash.Length)];
            }
            else
            {
                splashText.text = neutralSplash[Random.Range(0, neutralSplash.Length)];
            }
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

    IEnumerator playSplashText()
    {
        splashing = true;
        splashText.gameObject.SetActive(true);
        splashText.color = new Color(splashText.color.r, splashText.color.g, splashText.color.b, 0f);
        for(int i = 0; i < 10; i++)
        {
            splashText.color = new Color(splashText.color.r, splashText.color.g, splashText.color.b, splashText.color.a + 0.1f);
            yield return new WaitForSeconds(0.1f);
        }
        yield return new WaitForSeconds(3f);
        for(int i = 0; i < 10; i++)
        {
            splashText.color = new Color(splashText.color.r, splashText.color.g, splashText.color.b, splashText.color.a - 0.1f);
            yield return new WaitForSeconds(0.1f);
        }
        splashText.gameObject.SetActive(false);
        splashing = false;
    }

    public void addDatePartner(GameObject partner)
    {
        if (partner1 == null)
        {
            if(partner2 == null || (partner2 != null && partner2.GetComponent<EmployeeManager>() != null) || partner.GetComponent<EmployeeManager>() != null)
            {
                partner1 = partner;
                partner1.transform.position = new Vector2 (partner1.transform.position.x-1, partner1.transform.position.y);
                if(partner1.GetComponent<EmployeeManager>() != null) {
                    partner1.GetComponent<EmployeeManager>().inRoom = true;
                    partner1.GetComponent<EmployeeManager>().roomNumber = 1;
                } else if(partner1.GetComponent<MonsterManager>() != null)
                {
                    partner1.GetComponent<MonsterManager>().roomNumber = 1;
                }
                occupied = true;
                if(partner2 != null) startButton.SetActive(true);
                if(partner.GetComponent<MonsterManager>() != null)
                {
                    partner.GetComponent<MonsterManager>().roomScript = this;
                }
                //StopForReals();
                //thingToStop = autoEmptyRoom();
            }
        }
        else if (partner2 == null)
        {
            if(partner1.GetComponent<EmployeeManager>() != null || partner.GetComponent<EmployeeManager>() != null)
            {
                partner2 = partner;
                partner2.transform.position = new Vector2(partner2.transform.position.x +1, partner2.transform.position.y);
                if(partner2.GetComponent<EmployeeManager>() != null) {
                    partner2.GetComponent<EmployeeManager>().inRoom = true;
                    partner2.GetComponent<EmployeeManager>().roomNumber = 1;
                } else if(partner2.GetComponent<MonsterManager>() != null)
                {
                    partner2.GetComponent<MonsterManager>().roomNumber = 1;
                }
                partner2.GetComponent<SpriteRenderer>().flipX = true;
                occupied = true;
                startButton.SetActive(true);
                if(partner.GetComponent<MonsterManager>() != null)
                {
                    partner.GetComponent<MonsterManager>().roomScript = this;
                }
                //StopForReals();
                //thingToStop = autoEmptyRoom();

                


                //StartCoroutine(autoEmptyRoom());
            }
        } else
        {
            Debug.Log("Date Room is full");
            partner.transform.position = partner.GetComponent<EmployeeManager>().originalPos;
        }
    }
    public void StopForReals()
    {
        StopCoroutine(thingToStop);
        thingToStop = null;
    }
    IEnumerator autoEmptyRoom()
    {
        yield return new WaitForSeconds(5f);
        if(activeDate == false) {
            clearSlot(1);
            clearSlot(2);
        }
    }

    public void startDate()
    {
        if(partner1 != null && partner2 != null)
        {
            startButton.SetActive(false);
            if (partner1.GetComponent<EmployeeManager>() != null)
            {
                partner1.GetComponent<EmployeeManager>().inDate = true;
            }
            else
            {
                partner1.GetComponent<MonsterManager>().activeDate = true;
            }

            if (partner2.GetComponent<EmployeeManager>() != null)
            {
                partner2.GetComponent<EmployeeManager>().inDate = true;
            }
            else
            {
                partner2.GetComponent<MonsterManager>().activeDate = true;
            }
            StartCoroutine(DateRolls());
        }
    }

    public void clearSlot(int slot)
    {
        print("Hel");
        if(activeDate == false) {
            if(slot == 1 && partner1 != null) {
                startButton.SetActive(false);
                if(partner1.GetComponent<EmployeeManager>() != null)
                {
                    partner1.GetComponent<EmployeeManager>().returnToSlot();
                    partner1.GetComponent<EmployeeManager>().inDate = false;
                } else if(partner1.GetComponent<MonsterManager>() != null)
                {
                    partner1.GetComponent<MonsterManager>().returnToSlot();
                    partner1.GetComponent<MonsterManager>().activeDate = false;
                }
                partner1.GetComponent<Animator>().SetBool("Kissing", false);
                partner1.GetComponent<Animator>().SetBool("Scared", false);
                partner1.GetComponent<Animator>().SetBool("Talking", false);
                partner1 = null;
                //return partner to their normal place
            }
            else if(slot == 2 && partner2 != null){
                startButton.SetActive(false);
                if(partner2.GetComponent<EmployeeManager>() != null)
                {
                    partner2.GetComponent<EmployeeManager>().returnToSlot();
                    partner2.GetComponent<EmployeeManager>().inDate = false;
                } else if(partner2.GetComponent<MonsterManager>() != null)
                {
                    partner2.GetComponent<MonsterManager>().returnToSlot();
                    partner2.GetComponent<MonsterManager>().activeDate = false;
                }
                partner2.GetComponent<Animator>().SetBool("Kissing", false);
                partner2.GetComponent<Animator>().SetBool("Scared", false);
                partner2.GetComponent<Animator>().SetBool("Talking", false);
                partner2.GetComponent<SpriteRenderer>().flipX = false;
                partner2 = null;
                //return partner to their normal place
            }
        }
        if(partner1 == null && partner2 == null) occupied = false;
    }

    private void unlockFinishButton()
    {
        calculateReward();
        if (quality < 50)
        {
            partner1.GetComponent<Animator>().SetBool("Scared", true);
            partner2.GetComponent<Animator>().SetBool("Scared", true);
        }
        else if (quality > 50)
        {
            partner1.GetComponent<Animator>().SetBool("Kissing", true);
            partner2.GetComponent<Animator>().SetBool("Kissing", true);
        }
        else
        {
            partner1.GetComponent<Animator>().SetBool("Talking", false);
            partner2.GetComponent<Animator>().SetBool("Talking", false);
        }
            splashText.gameObject.SetActive(false);
        moneyRewardText.text = "Money Earned: $" + moneyReward.ToString();
        rumorRewardText.text = "Rumors Silenced: " + rumorReward.ToString();
        finishButton.SetActive(true);
        StartCoroutine(stallPrevention());
    }

    public void failDate()
    {
        print("Test Fail");
        if(partner1 != null) partner1.GetComponent<Animator>().SetBool("Scared", true);
        if(partner2 != null) partner2.GetComponent<Animator>().SetBool("Scared", true);
        StopCoroutine(DateRolls());
        quality = 0;
        qualityText.text = quality.ToString() + "%";
        if(!gameStateScript.monsters[0].datedRecently) {
            moneyReward = -250;
            rumorReward = -5;
        } else
        {
            moneyReward = 0;
            rumorReward = 0;
            gameStateScript.monsters[0].datedRecently = false;
            gameStateScript.monsters[0].cooldownBonus();
        }
        splashText.gameObject.SetActive(false);
        moneyRewardText.text = "Money Earned: $" + moneyReward.ToString();
        rumorRewardText.text = "Rumors Silenced: " + rumorReward.ToString();
        finishButton.SetActive(true);
        StartCoroutine(stallPrevention());
    }

    public void passDate()
    {
        print("Test pass");
        if(partner1 != null) partner1.GetComponent<Animator>().SetBool("Kissing", true);
        if(partner2 != null) partner2.GetComponent<Animator>().SetBool("Kissing", true);
        StopCoroutine(DateRolls());
        quality = 100;
        qualityText.text = quality.ToString() + "%";
        moneyReward = 1500;
        rumorReward = 15;
        splashText.gameObject.SetActive(false);
        moneyRewardText.text = "Money Earned: $" + moneyReward.ToString();
        rumorRewardText.text = "Rumors Silenced: " + rumorReward.ToString();
        finishButton.SetActive(true);
        StartCoroutine(stallPrevention());
    }

    public void endDate()
    {
        /*if(partner1.GetComponent<EmployeeManager>() == null)
        {
            // call MonsterManager for gimmicks & give MonsterManager bonuses
        } else if(partner2.GetComponent<EmployeeManager>() == null)
        {
            // call MonsterManager for gimmicks & give MonsterManager bonuses
        } */
        gameStateScript.money += moneyReward;
        gameStateScript.rumorProgress -= rumorReward;
        finishButton.SetActive(false);
        qualityText.gameObject.SetActive(false);
        activeDate = false;
        clearSlot(1);
        clearSlot(2);
    }

    private void calculateReward()
    {
        if(partner1.GetComponent<EmployeeManager>() != null && partner2.GetComponent<EmployeeManager>() != null)
        {
            rumorReward = 0;
            switch (quality)
            {
                case int n when (n < 20):
                    moneyReward = 0;
                    break;
                case int n when (n < 40):
                    moneyReward = 100;
                    break;
                case int n when (n < 60):
                    moneyReward = 250;
                    break;
                case int n when (n < 80):
                    moneyReward = 500;
                    break;
                default:
                    rumorReward = 1;
                    moneyReward = 1000;
                    break;
            }
        }
        else
        {
            switch (quality)
            {
                case int n when (n < 20):
                    if(!gameStateScript.monsters[0].datedRecently) {
                        moneyReward = -100;
                        rumorReward = -2;
                    } else
                    {
                        gameStateScript.monsters[0].datedRecently = false;
                        gameStateScript.monsters[0].cooldownBonus();
                        moneyReward = 0;
                        rumorReward = 0;
                    }
                    break;
                case int n when (n < 40):
                    moneyReward = 0;
                    rumorReward = 0;
                    break;
                case int n when (n < 60):
                    moneyReward = 250;
                    rumorReward = 1;
                    break;
                case int n when (n < 80):
                    moneyReward = 500;
                    rumorReward = 5;
                    break;
                default:
                    moneyReward = 1000;
                    rumorReward = 10;
                    break;
            }
        }
    }
}
