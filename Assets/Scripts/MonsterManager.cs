using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using TMPro;
using UnityEngine.SceneManagement;

public class MonsterManager : MonoBehaviour
{

    public int id, unlockCost, strP, intP, moxP, perP, roomNumber, strPKnown, intPKnown, moxPKnown, perPKnown;
    public Vector2 originalPos;

    public GameObject lockButton, sprite;
    public Sprite characterImage;
    public bool datedRecently = false, activeDate = false;

    private const int ELDRITCH_COOLDOWN = 30;
    private const int KIY_GRACE_PERIOD = 60;
    private bool eldritchBonusUsed = false;
    public bool unlocked, goodDate;

    public int randomBehaviorMin, randomBehaviorMax;

    public DateRoomScript roomScript;

    public GameObject gameStateObject;
    private GameStateScript gameStateScript;

    private List<GameObject> pastDates;
    public Canvas canvas;
    public TMP_Text lockText, nameText, statsText;
    public string displayName, trueName;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        pastDates = new List<GameObject>();
        originalPos = transform.position;
        gameStateScript = gameStateObject.GetComponent<GameStateScript>();
        //sprite = gameObject.transform.Find("MonsterSprite").gameObject;
        lockButton = canvas.GetComponent<RectTransform>().Find("LockButton").gameObject;
        unlocked = PlayerPrefs.GetInt("monster"+id) == 1;

        if(unlocked)
        {
            sprite.SetActive(true);
            lockButton.SetActive(false);
            nameText.gameObject.SetActive(true);
            statsText.gameObject.SetActive(true);
            nameText.text = displayName;

            strPKnown = PlayerPrefs.GetInt(id+"kStr");
            intPKnown = PlayerPrefs.GetInt(id+"kInt");
            moxPKnown = PlayerPrefs.GetInt(id+"kMox");
            perPKnown = PlayerPrefs.GetInt(id+"kPer");
            string messageStrength, messageInt, messagePer, messageMox;
            if (strPKnown == 0)
            {
                messageStrength = "?";
            }
            else
            {
                messageStrength = strPKnown.ToString();
            }
            if (intPKnown == 0)
            {
                messageInt = "?";
            }
            else
            {
                messageInt = intPKnown.ToString();
            }
            if (moxPKnown == 0)
            {
                messageMox = "?";
            }
            else
            {
                messageMox = moxPKnown.ToString();
            }
            if (perPKnown == 0)
            {
                messagePer = "?";
            }
            else
            {
                messagePer = perPKnown.ToString();
            }
            statsText.text = "S I M P\r\n" + messageStrength + " " + messageInt + " " + messageMox + " " + messagePer;
            StartCoroutine(randomTimeGimmick());
        } else
        {
            sprite.SetActive(false);
            nameText.gameObject.SetActive(false);
            statsText.gameObject.SetActive(false);
            lockText.text = "Unlock:\n$" +unlockCost.ToString();
            lockButton.SetActive(true);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void UnlockMonster()
    {
        if(gameStateScript.money >= unlockCost)
        {
            gameStateScript.money -= unlockCost;
            unlocked = true;
            sprite.SetActive(true);
            lockButton.SetActive(false);
            nameText.text = displayName;
            statsText.text = "S I M P\r\n" + "? ? ? ?";
            nameText.gameObject.SetActive(true);
            statsText.gameObject.SetActive(true);
            PlayerPrefs.SetInt("monster"+id, 1);
            if(id == 2)
            {
                StartCoroutine(randomTimeGimmick());
            }
        }
        
    }

    public int[] getPreferences()
    {
        return new int[] { strP, intP, moxP, perP };
    }

    public void returnToSlot()
    {
        transform.position = originalPos;
        roomScript = null;
        activeDate = false;
    }

    public void cooldownBonus()
    {
        eldritchBonusUsed = true;
        StartCoroutine(cooldown());
    }

    IEnumerator cooldown()
    {
        yield return new WaitForSeconds(ELDRITCH_COOLDOWN);
        eldritchBonusUsed = false;
    }

    IEnumerator KIYCooldown()
    {
        yield return new WaitForSeconds(KIY_GRACE_PERIOD);
        datedRecently = false;
    }
    IEnumerator SnakeWait()
    {
        yield return new WaitForSeconds(Random.Range(7.5f,10.0f));
        if(!activeDate && roomScript != null)
        {
            roomScript.failDate();
        }
        StartCoroutine(randomTimeGimmick());
    }

    IEnumerator randomTimeGimmick()
    {
        int roll = Random.Range(randomBehaviorMin, randomBehaviorMax);
        Debug.Log(roll);
        yield return new WaitForSeconds(roll);
        switch(id)
        {
            case 1:
                //needs profile to change
                break;
            case 2:
                Debug.Log("Snake sneakin");
                if(!activeDate)
                {
                    List<DateRoomScript> openRooms = new List<DateRoomScript>();
                    for(int i = 0; i < gameStateScript.dateRooms.Length; i ++)
                    {
                        if(!gameStateScript.dateRooms[i].occupied && gameStateScript.dateRooms[i].unlocked)
                        {
                            openRooms.Add(gameStateScript.dateRooms[i]);
                        }
                    }
                    if(openRooms.Count > 0)
                    {
                        int i = Random.Range(0, openRooms.Count);
                        
                        gameObject.transform.position = openRooms[i].gameObject.transform.position;
                        openRooms[i].addDatePartner(this.gameObject);
                        gameObject.GetComponent<Animator>().SetBool("Talking", true);
                        
                        StartCoroutine(SnakeWait());
                    } else
                    {
                        StartCoroutine(randomTimeGimmick());
                    }
                }
                break;
        }
    }

    public void preDateGimmick(GameObject partner)
    {
        switch(id)
        {
            case 3:
                if(pastDates.Contains(partner))
                {
                    roomScript.failDate();
                }
                break;
        }
    }

    public int midRollGimmick()
    {
        if(id != 5)
        {
            if(gameStateScript.monsters[5].unlocked && !gameStateScript.monsters[5].datedRecently) return -25;
        }
        return 0;
    }

    public void postRollGimmick(GameObject partner)
    {
        if(id == 4)
        {
            if(roomScript.quality >= 95)
            {
                StopCoroutine(roomScript.DateRolls());
                Debug.Log("Kill John Lenon");
                partner.GetComponent<EmployeeManager>().KillEmployee();
                roomScript.passDate();
            }
        }
    }

    public void postDateGimmick(GameObject partner)
    {
        switch(id)
        {
            case 0:
                if(roomScript.quality >= 80 && !eldritchBonusUsed)
                {
                    datedRecently = true;
                }
                break;
            case 3:
                if(!pastDates.Contains(partner))
                { 
                    pastDates.Add(partner);
                    if(pastDates.Count > 2)
                    {
                        pastDates.RemoveAt(0);
                    }
                }
                break;
            case 5:
                if(roomScript.quality >= 50)
                {
                    StopCoroutine(KIYCooldown());
                    datedRecently = true;
                    StartCoroutine(KIYCooldown());
                }
                break;
        }
        if(roomScript.quality >= 80 && !gameStateScript.hasWon)
        {
            goodDate = true;
            for(int i = 0; i < gameStateScript.monsters.Length; i++)
            {
                if(!gameStateScript.monsters[i].goodDate) return;
            }
            gameStateScript.hasWon = true;
            SceneManager.LoadScene(3);
        }
    }

    public void refreshText()
    {
        PlayerPrefs.SetInt(id+"kStr", strPKnown);
        PlayerPrefs.SetInt(id+"kInt", intPKnown);
        PlayerPrefs.SetInt(id+"kMox", moxPKnown);
        PlayerPrefs.SetInt(id+"kPer", perPKnown);
        string messageStrength, messageInt, messagePer, messageMox;
            if (strPKnown == 0)
            {
                messageStrength = "?";
            }
            else
            {
                messageStrength = strPKnown.ToString();
            }
            if (intPKnown == 0)
            {
                messageInt = "?";
            }
            else
            {
                messageInt = intPKnown.ToString();
            }
            if (moxPKnown == 0)
            {
                messageMox = "?";
            }
            else
            {
                messageMox = moxPKnown.ToString();
            }
            if (perPKnown == 0)
            {
                messagePer = "?";
            }
            else
            {
                messagePer = perPKnown.ToString();
            }
            statsText.text = "S I M P\r\n" + messageStrength + " " + messageInt + " " + messageMox + " " + messagePer;
    }
}
