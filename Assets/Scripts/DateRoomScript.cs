using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using TMPro;

public class DateRoomScript : MonoBehaviour
{
    public bool unlocked;

    public GameObject image;
    public Canvas canvas;
    public GameObject lockButton, startButton;
    public TMP_Text lockButtonText;

    private GameObject partner1, partner2;

    public const int NUM_OF_ROLLS = 10;

    public int roomCost;

    public bool activeDate = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        image = transform.Find("Image").gameObject;
        lockButton = canvas.GetComponent<RectTransform>().Find("LockButton").gameObject;
        lockButtonText = lockButton.GetComponent<RectTransform>().Find("Text").GetComponent<TMP_Text>();
        lockButtonText.text = "$" +roomCost.ToString();
        startButton = canvas.GetComponent<RectTransform>().Find("StartDateButton").gameObject;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void UnlockRoom()
    {
        
        unlocked = true;
        image.SetActive(true);
        lockButton.SetActive(false);
    }

    /**
        * Rolls for the quality of a date between two partners.
        * @param partner1 The first partner.
        * @param partner2 The second partner.
    */
    private void DateRolls()
    {
        activeDate = true;
        int quality = 0;
        if((partner1.GetComponent<EmployeeManager>() != null) && (partner2.GetComponent<EmployeeManager>() != null))
        {
            for(int i = 0; i < NUM_OF_ROLLS; i++)
            {
                int employeeRollResult = employeeRoll();
                quality += employeeRollResult;
                quality = Mathf.Clamp(quality, 0, 100);
            }
            finishEmployeeDate(quality);
        }
        else if((partner1.GetComponent<EmployeeManager>() != null) && (partner2.GetComponent<Monster>() != null))
        {
            for(int i = 0; i < NUM_OF_ROLLS; i++)
            {
                int monsterRollResult = monsterRoll();
                quality += monsterRollResult;
                quality = Mathf.Clamp(quality, 0, 100);
            }
            finishMonsterDate(quality);
        }
        else if((partner1.GetComponent<Monster>() != null) && (partner2.GetComponent<EmployeeManager>() != null))
        {
            for(int i = 0; i < NUM_OF_ROLLS; i++)
            {
                int monsterRollResult = monsterRoll();
                quality += monsterRollResult;
                quality = Mathf.Clamp(quality, 0, 100);
            }
            finishMonsterDate(quality);
        }
        activeDate = false;
    }

    /**
        * Rolls for the quality of a date between two employees.
        * @param employee1 The first employee.
        * @param employee2 The second employee.
        * @return The quality of the date, from -10 to 20.
    */
    private int employeeRoll()
    {
        int roll = Random.Range(0, 100);
        roll += partner1.GetComponent<EmployeeManager>().getHighestStat();
        roll += partner2.GetComponent<EmployeeManager>().getHighestStat();

        switch (roll)
        {
            case int n when (n < 20):
                return -10;
            case int n when (n < 40):
                return 0;
            case int n when (n < 60):
                return 5;
            case int n when (n < 80):
                return 10;
            default:
                return 20;
        }
    }

    /**
        * Rolls for the quality of a date between an employee and a monster.
        * @param employee The employee.
        * @param monster The monster.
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
                return 0;
            case int n when (n < 60):
                return 5;
            case int n when (n < 80):
                return 10;
            default:
                return 20;
        }
    }

    public void addDatePartner(GameObject partner)
    {
        if (partner1 == null)
        {
            if((partner2.GetComponent<EmployeeManager>() != null || partner2 == null) || partner.GetComponent<EmployeeManager>() != null)
            {
                partner1 = partner;
                DateRolls();
            }
        }
        else if (partner2 == null)
        {
            if(partner1.GetComponent<EmployeeManager>() != null || partner.GetComponent<EmployeeManager>() != null)
            {
                partner2 = partner;
                DateRolls();
            }
        } else
        {
            Debug.Log("Date Room is full");
        }

        if(partner1 != null && partner2 != null)
        {
            startButton.SetActive(true);
        }
    }

    IEnumerator clearSlot(int slot)
    {
        yield return new WaitForSeconds(5);
        if(activeDate == false) {
            if(slot == 1) {
                partner1 = null;
                //return partner to their normal place
            }
            else {
                partner2 = null;
                //return partner to their normal place
            }
        }
    }

    private void finishEmployeeDate(int quality)
    {
        Debug.Log("Employee Date Finished: " + partner1.name + ", " + partner2.name + " quality: " + quality);
    }

    private void finishMonsterDate(int quality)
    {
        Debug.Log("Monster Date Finished: " + partner1.name + ", " + partner2.name + " quality: " + quality);
    }
}
