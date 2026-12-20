using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class GameStateScript : MonoBehaviour
{

    public int money;
    public bool hasWon;
    public GameObject infoCanvas;
    public GameObject rumorBar;
    public MonsterManager[] monsters;
    public DateRoomScript[] dateRooms;
    public TMP_Text moneyText;

    public float rumorProgress;
    public float rumorSpeed;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
        money = PlayerPrefs.GetInt("Money");
        if (money == 0)
        {
            money = 10;
        }
        rumorProgress = PlayerPrefs.GetFloat("Rumor");
    }

    // Update is called once per frame
    void Update()
    {
        rumorProgress += rumorSpeed * Time.deltaTime;
        rumorProgress = Mathf.Clamp(rumorProgress, 0, 100);
        money = Mathf.Clamp(money, 0, int.MaxValue);
        moneyText.text = "Money: $" + money.ToString();
        rumorBar.GetComponent<Slider>().value = rumorProgress;
        PlayerPrefs.SetInt("Money", money);
        PlayerPrefs.SetFloat("Rumor", rumorProgress);
    }

    public void rumorFull()
    {
        if(rumorProgress >= 100) {
            PlayerPrefs.DeleteAll();
            SceneManager.LoadScene(2);
        }
    }
}
