using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class DragManager : MonoBehaviour
{
    
    public GameObject characterInfo, characterInfoUI, monsterInfo, monsterInfoUI;
    public GameObject characterImage, monsterImage;
    public DateRoomScript lastRoom;
    public TextMeshProUGUI empName;
    public TextMeshProUGUI stats;
    public Vector2 mousePos, pos;
    public LayerMask selectableLayer, dropableLayer;
    public Collider2D detectedDollider, currentCollider;
    public GameStateScript gameStateScript;
    public AudioSource click;
    public TextMeshProUGUI monsterName, monsterStats;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Escape))
        {
            SceneManager.LoadScene(0);
        }

        if (Input.GetMouseButtonDown(0))
        {
            click.Play();
            if (EventSystem.current.IsPointerOverGameObject())
            {
                return;
            }
            mousePos = Input.mousePosition;
            pos = Camera.main.ScreenToWorldPoint(mousePos);
            detectedDollider = Physics2D.OverlapPoint(pos, selectableLayer);
            if (detectedDollider != null)
            {
                if (detectedDollider.gameObject.GetComponent<EmployeeManager>() != null)
                {
                    if (detectedDollider.gameObject.GetComponent<EmployeeManager>().inDate == false)
                    {
                        detectedDollider.GetComponent<Animator>().SetBool("Walking", true);
                    }
                    else
                    {
                        return;
                    }
                } else if(detectedDollider.gameObject.GetComponent<MonsterManager>() != null)
                {
                    if (detectedDollider.gameObject.GetComponent<MonsterManager>().activeDate == false)
                    {
                        detectedDollider.GetComponent<Animator>().SetBool("Walking", true);
                    }
                    else
                    {
                        return;
                    }
                }
                
            }
        }
        if (detectedDollider != null)
        {
            if (detectedDollider.gameObject.GetComponent<EmployeeManager>() != null)
            {
                if (detectedDollider.gameObject.GetComponent<EmployeeManager>().inDate == true)
                {
                    return;
                }
            }
            else if(detectedDollider.gameObject.GetComponent<MonsterManager>() != null)
            {
                if (detectedDollider.gameObject.GetComponent<MonsterManager>().activeDate == true)
                {
                    return;
                }
            }

            
            mousePos = Input.mousePosition;
            pos = Camera.main.ScreenToWorldPoint(mousePos);
            detectedDollider.gameObject.transform.position = pos;
            detectedDollider.GetComponent<SpriteRenderer>().sortingOrder = 5;
        }
        if (Input.GetMouseButtonUp(0) && detectedDollider != null)
        {
            currentCollider = detectedDollider;
            mousePos = Input.mousePosition;
            pos = Camera.main.ScreenToWorldPoint(mousePos);
            detectedDollider = Physics2D.OverlapPoint(pos, dropableLayer);
            
            if (detectedDollider != currentCollider)
            {
                if(currentCollider.gameObject.GetComponent<EmployeeManager>() != null) {
                    if (Mathf.Abs(currentCollider.gameObject.GetComponent<EmployeeManager>().originalPos.x - currentCollider.gameObject.transform.position.x) < 0.5f && Mathf.Abs(currentCollider.gameObject.GetComponent<EmployeeManager>().originalPos.y - currentCollider.gameObject.transform.position.y) < 0.5f)
                    {
                        CloseMenu();
                        characterInfo.SetActive(true);
                        characterInfoUI.SetActive(true);
                        characterImage.GetComponent<SpriteRenderer>().sprite = currentCollider.gameObject.GetComponent<EmployeeManager>().characterImage;
                        empName.text = currentCollider.gameObject.GetComponent<EmployeeManager>().employeeName.text;
                        RefreshText();
                    }
                    if (detectedDollider != null)
                    {
                        
                        currentCollider.gameObject.transform.position = detectedDollider.gameObject.transform.position;
                        detectedDollider.gameObject.GetComponent<DateRoomScript>().addDatePartner(currentCollider.gameObject);
                        lastRoom = detectedDollider.gameObject.GetComponent<DateRoomScript>();
                        currentCollider.GetComponent<Animator>().SetBool("Talking", true);
                        print(detectedDollider.gameObject.name);
                    }
                    else
                    {
                        currentCollider.gameObject.transform.position = currentCollider.gameObject.GetComponent<EmployeeManager>().originalPos;
                        if (lastRoom != null)
                        {
                            lastRoom.clearSlot(currentCollider.gameObject.GetComponent<EmployeeManager>().roomNumber);
                        }
                        
                        currentCollider.GetComponent<Animator>().SetBool("Talking", false);
                    }
                    currentCollider.GetComponent<SpriteRenderer>().sortingOrder = 3;
                    currentCollider.GetComponent<Animator>().SetBool("Walking", false);
                    detectedDollider = null;
                } else if(currentCollider.gameObject.GetComponent<MonsterManager>() != null)
                {
                    if (Mathf.Abs(currentCollider.gameObject.GetComponent<MonsterManager>().originalPos.x - currentCollider.gameObject.transform.position.x) < 0.5f && Mathf.Abs(currentCollider.gameObject.GetComponent<MonsterManager>().originalPos.y - currentCollider.gameObject.transform.position.y) < 0.5f)
                    {
                        CloseMenu();
                        currentCollider.GetComponent<Animator>().SetBool("Walking", false);
                        monsterInfo.SetActive(true);
                        monsterInfoUI.SetActive(true);
                        monsterName.text = currentCollider.gameObject.GetComponent<MonsterManager>().displayName;
                        monsterImage.GetComponent<SpriteRenderer>().sprite = currentCollider.gameObject.GetComponent<MonsterManager>().characterImage;
                        RefreshMonsterText();

                    }
                    if (detectedDollider != null)
                    {
                        
                        currentCollider.gameObject.transform.position = detectedDollider.gameObject.transform.position;
                        detectedDollider.gameObject.GetComponent<DateRoomScript>().addDatePartner(currentCollider.gameObject);
                        lastRoom = detectedDollider.gameObject.GetComponent<DateRoomScript>();
                        currentCollider.GetComponent<Animator>().SetBool("Talking", true);
                        print(detectedDollider.gameObject.name);
                    }
                    else
                    {
                        currentCollider.gameObject.transform.position = currentCollider.gameObject.GetComponent<MonsterManager>().originalPos;
                        if (lastRoom != null)
                        {
                            lastRoom.clearSlot(currentCollider.gameObject.GetComponent<MonsterManager>().roomNumber);
                        }
                        
                        currentCollider.GetComponent<Animator>().SetBool("Talking", false);
                    }
                    currentCollider.GetComponent<SpriteRenderer>().sortingOrder = 3;
                    currentCollider.GetComponent<Animator>().SetBool("Walking", false);
                    detectedDollider = null;
                }
                
            }
            else
            {
                if(currentCollider.gameObject.GetComponent<EmployeeManager>() != null) {
                    currentCollider.gameObject.transform.position = currentCollider.gameObject.GetComponent<EmployeeManager>().originalPos;
                    currentCollider.GetComponent<Animator>().SetBool("Talking", false);
                    currentCollider.GetComponent<Animator>().SetBool("Walking", false);
                    currentCollider.GetComponent<SpriteRenderer>().sortingOrder = 3;
                    lastRoom.clearSlot(currentCollider.gameObject.GetComponent<EmployeeManager>().roomNumber);
                } else if(currentCollider.gameObject.GetComponent<MonsterManager>() != null)
                {
                    currentCollider.gameObject.transform.position = currentCollider.gameObject.GetComponent<MonsterManager>().originalPos;
                    currentCollider.GetComponent<Animator>().SetBool("Talking", false);
                    currentCollider.GetComponent<Animator>().SetBool("Walking", false);
                    currentCollider.GetComponent<SpriteRenderer>().sortingOrder = 3;
                    lastRoom.clearSlot(currentCollider.gameObject.GetComponent<MonsterManager>().roomNumber);
                }

                detectedDollider = null;
                
            }
                
        }
    }
    public void RefreshMonsterText()
    {
        string messageStrength, messageInt, messageMox, messagePer;
        MonsterManager monster = currentCollider.gameObject.GetComponent<MonsterManager>();
        if (monster.strPKnown == 0)
        {
            messageStrength = "?";
        }
        else
        {
            messageStrength = monster.strPKnown.ToString();
        }
        if (monster.intPKnown == 0)
        {
            messageInt = "?";
        }
        else
        {
            messageInt = monster.intPKnown.ToString();
        }
        if (monster.moxPKnown == 0)
        {
            messageMox = "?";
        }
        else
        {
            messageMox = monster.moxPKnown.ToString();
        }
        if (monster.perPKnown == 0)
        {
            messagePer = "?";
        }
        else
        {
            messagePer = monster.perPKnown.ToString();
        }
        monsterStats.text = "S  I  M  P\r\n" + messageStrength + "  " + messageInt + "  " + messageMox + "  " + messagePer;
        currentCollider.gameObject.GetComponent<MonsterManager>().refreshText();
    }

    public void CloseMenu()
    {
        characterInfo.SetActive(false);
        characterInfoUI.SetActive(false);
        monsterInfo.SetActive(false);
        monsterInfoUI.SetActive(false);

    }

    //In all these comments, then math of how fast the money goes up needs to be better

    public void IncreaseStrength()
    {
        if (gameStateScript.money >= (10* currentCollider.gameObject.GetComponent<EmployeeManager>().strength * 2) && currentCollider.gameObject.GetComponent<EmployeeManager>().strength < 10)
        {
            if (currentCollider != null)
            {
                gameStateScript.money -= (10 * currentCollider.gameObject.GetComponent<EmployeeManager>().strength * 2);
                currentCollider.gameObject.GetComponent<EmployeeManager>().strength++;
                RefreshText();
            }
        }

    }
    public void IncreaseInt()
    {
        if (gameStateScript.money >= (10 * currentCollider.gameObject.GetComponent<EmployeeManager>().intelligence * 2) && currentCollider.gameObject.GetComponent<EmployeeManager>().intelligence < 10)
        {
            if (currentCollider != null)
            {
                gameStateScript.money -= (10 * currentCollider.gameObject.GetComponent<EmployeeManager>().intelligence * 2);
                currentCollider.gameObject.GetComponent<EmployeeManager>().intelligence++;
                RefreshText();
            }
        }
        
    }
    public void IncreaseMoxie()
    {
        if (gameStateScript.money >= (10 * currentCollider.gameObject.GetComponent<EmployeeManager>().moxie * 2) && currentCollider.gameObject.GetComponent<EmployeeManager>().moxie < 10)
        {
            if (currentCollider != null)
            {
                
                gameStateScript.money -= (10 * currentCollider.gameObject.GetComponent<EmployeeManager>().moxie * 2);
                currentCollider.gameObject.GetComponent<EmployeeManager>().moxie++;
                RefreshText();
            }
        }
        
    }
    public void IncreasePerseption()
    {
        if (gameStateScript.money >= (10 * currentCollider.gameObject.GetComponent<EmployeeManager>().perception * 2) && currentCollider.gameObject.GetComponent<EmployeeManager>().perception < 10)
        {
            if (currentCollider != null)
            {
                gameStateScript.money -= (10 * currentCollider.gameObject.GetComponent<EmployeeManager>().perception * 2);
                currentCollider.gameObject.GetComponent<EmployeeManager>().perception++;
                RefreshText();
            }
        }
        
    }
    public void UnlockStrength()
    {
        if (gameStateScript.money >= 100)
        {
            gameStateScript.money -= 100;
            MonsterManager monster = currentCollider.gameObject.GetComponent<MonsterManager>();
            monster.strPKnown = monster.strP;
            RefreshMonsterText();
        }
        
    }

    public void UnlockIntelligence()
    {
        if (gameStateScript.money >= 100)
        {
            gameStateScript.money -= 100;
            MonsterManager monster = currentCollider.gameObject.GetComponent<MonsterManager>();
            monster.intPKnown = monster.intP;
            RefreshMonsterText();
        }
        
    }

    public void UnlockMoxie()
    {
        if (gameStateScript.money >= 100)
        {
            gameStateScript.money -= 100;
            MonsterManager monster = currentCollider.gameObject.GetComponent<MonsterManager>();
            monster.moxPKnown = monster.moxP;
            RefreshMonsterText();
        }
        
    }

    public void UnlockPerception()
    {
        if (gameStateScript.money >= 100)
        {
            gameStateScript.money -= 100;
            MonsterManager monster = currentCollider.gameObject.GetComponent<MonsterManager>();
            monster.perPKnown = monster.perP;
            RefreshMonsterText();
        }
        
    }

    public void RefreshText()
    {
        stats.text = "S  I  M  P\r\n" + currentCollider.gameObject.GetComponent<EmployeeManager>().strength + "  " + currentCollider.gameObject.GetComponent<EmployeeManager>().intelligence + "  " + currentCollider.gameObject.GetComponent<EmployeeManager>().moxie + "  " + currentCollider.gameObject.GetComponent<EmployeeManager>().perception;
        currentCollider.gameObject.GetComponent<EmployeeManager>().refreshText();
    }
}
