using UnityEngine;
using static UnityEditor.PlayerSettings;

public class EmployeeManager : MonoBehaviour
{
    public Vector2 originalPos;
    public int strength, intelligence, moxie, perception;
    public Sprite characterImage;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        originalPos = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        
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
