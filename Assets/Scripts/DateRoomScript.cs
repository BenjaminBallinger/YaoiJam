using UnityEngine;

public class DateRoomScript : MonoBehaviour
{
    public bool unlocked;

    private GameObject image;
    private GameObject lock_image;

    public const int NUM_OF_ROLLS = 10;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        image = transform.Find("Image").gameObject;
        lock_image = transform.Find("LockImage").gameObject;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void UnlockRoom()
    {
        unlocked = true;
        image.SetActive(true);
        lock_image.SetActive(false);
    }

    /**
        * Rolls for the quality of a date between two partners.
        * @param partner1 The first partner.
        * @param partner2 The second partner.
    */
    private void DateRolls(GameObject partner1, GameObject partner2)
    {
        int quality = 0;
        if(partner1.HasComponent<EmployeeManager>() && partner2.HasComponent<EmployeeManager>())
        {
            for(int i = 0; i < NUM_OF_ROLLS; i++)
            {
                int employeeRollResult = employeeRoll(partner1, partner2);
                quality += employeeRollResult;
                if(quality < 0)
                { quality = 0;
                } else if (quality > 100)
                { quality = 100;
                }
            }
            finishEmployeeDate(partner1, partner2, quality);
        }
        else if(partner1.HasComponent<EmployeeManager>() && partner2.HasComponent<MonsterManager>())
        {
            for(int i = 0; i < NUM_OF_ROLLS; i++)
            {
                int monsterRollResult = monsterRoll(partner1, partner2);
                quality += monsterRollResult;
                if(quality < 0)
                { quality = 0;
                } else if (quality > 100)
                { quality = 100;
                }
            }
            finishMonsterDate(partner1, partner2, quality);
        }
        else if(partner1.HasComponent<MonsterManager>() && partner2.HasComponent<EmployeeManager>())
        {
            for(int i = 0; i < NUM_OF_ROLLS; i++)
            {
                int monsterRollResult = monsterRoll(partner2, partner1);
                quality += monsterRollResult;
                if(quality < 0)
                { quality = 0;
                } else if (quality > 100)
                { quality = 100;
                }
            }
            finishMonsterDate(partner2, partner1, quality);
        }
    }

    /**
        * Rolls for the quality of a date between two employees.
        * @param employee1 The first employee.
        * @param employee2 The second employee.
        * @return The quality of the date, from -10 to 20.
    */
    private int EmployeeRoll(GameObject employee1, GameObject employee2)
    {
        int roll = Random.Range(0, 100);
        roll += employee1.GetComponent<EmployeeManager>().getHighestStat();
        roll += employee2.GetComponent<EmployeeManager>().getHighestStat();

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
    private int MonsterRoll(GameObject employee, GameObject monster)
    {
        int roll = Random.Range(0, 100);
        int employeeStats = employee.GetComponent<EmployeeManager>().getStats();
        int monsterPrefs = monster.GetComponent<MonsterManager>().getPreferences();

        for (int i = 0; i < employeeStats.Length; i++)
        {
            int diff = Math.Abs(employeeStats[i] - monsterPrefs[i]);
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
}
