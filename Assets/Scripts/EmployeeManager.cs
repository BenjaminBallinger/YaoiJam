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

    public int[] GetStats()
    {
        return new int[] { strength, intelligence, moxie, perception };
    }

    public int GetHighestStat()
    {
        return Math.Max(Math.Max(strength, intelligence), Math.Max(moxie, perception));
    }
}
