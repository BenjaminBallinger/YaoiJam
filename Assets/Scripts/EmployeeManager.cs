using NUnit.Framework;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using static UnityEditor.PlayerSettings;

public class EmployeeManager : MonoBehaviour
{
    public Vector2 originalPos;
    public int strength, intelligence, moxie, perception, empNumber, roomNumber;
    public bool inDate, inRoom;
    public TMP_Text employeeText, employeeName;
    public RuntimeAnimatorController walking;
    public Sprite characterImage, characterKiss;
    public GameObject button;
    public GameStateScript gameStateScript;
    public DateRoomScript dateroomScript;
    public List<string> firstNames = new List<string>()
    {
        "Ben ", "Joe ", "Yo ", "Warner ", "Bruno ", "Kyle ", "James ", "Michael ", "John ", "William ", "Jeffrey ", "Arthur ", "Billy ", "Elliot ", "Page "
    };
    public List<string> lastNames = new List<string>()
    {
        "Jammin", "Mars", "Gurt", "Ballinger", "Burgess", "Barko", "Thornwood", "Doe", "Bobaguard", "Ilikemenderman", "Keeper", "Fellow", "Fenrir", "Afton"
    };
    public List<Sprite> charcterImages = new List<Sprite>();
    public List<Sprite> charcterKisses = new List<Sprite>();
    public List<RuntimeAnimatorController> charcterWalks = new List<RuntimeAnimatorController>();


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        refreshText();
        originalPos = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            //Kills all employees
            KillEmployee();
        }
    }

    public void refreshText()
    {
        if (strength == 0)
        {
            strength = 1;
        }
        if (intelligence == 0)
        {
            intelligence = 1;
        }
        if (moxie == 0)
        {
            moxie = 1;
        }
        if (perception == 0)
        {
            perception = 1;
        }
        employeeText.text = "S: " + strength + "\r\nI: " + intelligence + "\r\nM: " + moxie + "\r\nP: " + perception;
        PlayerPrefs.SetInt(empNumber + "Strength", strength);
        PlayerPrefs.SetInt(empNumber + "Intelligence", intelligence);
        PlayerPrefs.SetInt(empNumber + "Moxie", moxie);
        PlayerPrefs.SetInt(empNumber + "Perception", perception);
    }

    public int[] getStats()
    {
        return new int[] { strength, intelligence, moxie, perception };
    }

    public int getHighestStat()
    {
        return Mathf.Max(Mathf.Max(strength, intelligence), Mathf.Max(moxie, perception));
    }

    public void returnToSlot()
    {
        transform.position = originalPos;
    }
    public void StartUp()
    {
        if (PlayerPrefs.HasKey(empNumber + "FirstName"))
        {
            button.SetActive(false);
            int firstNameIndex = PlayerPrefs.GetInt(empNumber + "FirstName");
            int lastNameIndex = PlayerPrefs.GetInt(empNumber + "LastName");
            int imageIndex = PlayerPrefs.GetInt(empNumber + "Image");
            strength = PlayerPrefs.GetInt(empNumber + "Strength");
            intelligence = PlayerPrefs.GetInt(empNumber + "Intelligence");
            moxie = PlayerPrefs.GetInt(empNumber + "Moxie");
            perception = PlayerPrefs.GetInt(empNumber + "Perception");
            employeeName.text = firstNames[firstNameIndex] + lastNames[lastNameIndex];
            characterImage = charcterImages[imageIndex];
            walking = charcterWalks[imageIndex];
            characterKiss = charcterKisses[imageIndex];
            refreshText();
        }
        else
        {
            int randomNum1 = Random.Range(0, firstNames.Count);
            int randomNum2 = Random.Range(0, lastNames.Count);
            int randomNum3 = Random.Range(0, charcterImages.Count);
            employeeName.text = firstNames[randomNum1] + lastNames[randomNum2];
            characterImage = charcterImages[randomNum3];
            walking = charcterWalks[randomNum3];
            characterKiss = charcterKisses[randomNum3];
            PlayerPrefs.SetInt(empNumber + "FirstName", randomNum1);
            PlayerPrefs.SetInt(empNumber + "LastName", randomNum2);
            PlayerPrefs.SetInt(empNumber + "Image", randomNum3);
            PlayerPrefs.Save();
            
        }
        this.gameObject.GetComponent<Animator>().runtimeAnimatorController = walking;
        this.gameObject.GetComponent<SpriteRenderer>().sprite = characterImage;
    }
    public void KillEmployee()
    {
        button.SetActive(true);
        PlayerPrefs.DeleteKey(empNumber + "FirstName");
        PlayerPrefs.DeleteKey(empNumber + "Strength");
        PlayerPrefs.DeleteKey(empNumber + "Intelligence");
        PlayerPrefs.DeleteKey(empNumber + "Moxie");
        PlayerPrefs.DeleteKey(empNumber + "Perception");
        strength = 1;
        intelligence = 1;
        moxie = 1;
        perception = 1;
        refreshText();
    }
}
