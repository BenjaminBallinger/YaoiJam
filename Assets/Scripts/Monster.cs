using UnityEngine;

public class Monster : MonoBehaviour
{

    public int strP, intP, moxP, perP;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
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
        //transform.position = GetComponent<DragManager>().pos;
    }
}
