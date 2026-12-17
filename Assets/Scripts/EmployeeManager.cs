using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static UnityEditor.PlayerSettings;

public class EmployeeManager : MonoBehaviour
{
    public Vector2 originalPos;
    public int strength, intelligence, moxie, perception;
    public TextMeshProUGUI employeeText;
    public Image characterImage;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        originalPos = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        employeeText.text = "S I M P\r\n" + strength + " " + intelligence + " " + moxie + " " + perception;
    }

    public int[] getStats()
    {
        return new int[] { strength, intelligence, moxie, perception };
    }

    public int getHighestStat()
    {
        return Mathf.Max(Mathf.Max(strength, intelligence), Mathf.Max(moxie, perception));
    }
}
