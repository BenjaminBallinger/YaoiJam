using UnityEngine;

public class HelpScreenScript : MonoBehaviour
{

    public GameObject helpStuff;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    public void pressButton()
    {
        helpStuff.SetActive(!helpStuff.activeSelf);
    }
}
