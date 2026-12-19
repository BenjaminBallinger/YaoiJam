using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class Monster : MonoBehaviour
{

    public int id, strP, intP, moxP, perP;
    private Vector2 originalPos;
    public bool datedRecently = false, activeDate = false;

    private const int ELDRITCH_COOLDOWN = 30;
    private const int KIY_GRACE_PERIOD = 60;
    private bool eldritchBonusUsed = false;

    public int randomBehaviorMin, randomBehaviorMax;

    public GameObject gameStateObject;
    private GameStateScript gameStateScript;

    private List<GameObject> pastDates;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        originalPos = transform.position;
        gameStateScript = gameStateObject.GetComponent<GameStateScript>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public int[] getPreferences()
    {
        return new int[] { strP, intP, moxP, perP };
    }

    public void returnToSlot()
    {
        transform.position = originalPos;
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
        //yield return new WaitForSeconds(SNAKE_WAIT_TIME);
        //Does this ever get defined?
        yield return new WaitForSeconds(20);
    }

    IEnumerator randomTimeGimmick()
    {
        int roll = Random.Range(randomBehaviorMin, randomBehaviorMax);
        yield return new WaitForSeconds(roll);
        switch(id)
        {
            case 1:
                if(!activeDate)
                {
                    for(int i = Random.Range(0,gameStateScript.dateRooms.Length); i == -1; i += 0)
                    {
                        if(gameStateScript.dateRooms[i].partner1 == null && gameStateScript.dateRooms[i].partner1 == null)
                        {
                            gameStateScript.dateRooms[i].addDatePartner(gameObject);
                            // move snake to room;
                            StartCoroutine(SnakeWait());
                            break;
                        }
                    }
                }
                break;
            case 2:
                break;
        }
    }

    public void preDateGimmick(DateRoomScript roomScript,GameObject partner)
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
            if(gameStateScript.monsters[5].gameObject.activeSelf && gameStateScript.monsters[5].datedRecently) return -25;
        }
        return 0;
    }

    public void postRollGimmick(DateRoomScript roomScript,GameObject partner)
    {
        if(id == 4)
        {
            if(roomScript.quality >= 95)
            {
                //kill partner
                roomScript.passDate();
            }
        }
    }

    public void postDateGimmick(DateRoomScript roomScript, GameObject partner)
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
    }
}
