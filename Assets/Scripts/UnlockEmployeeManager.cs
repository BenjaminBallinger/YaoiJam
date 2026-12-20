using UnityEngine;

public class UnlockEmployeeManager : MonoBehaviour
{
    public int unlockCost;
    public bool startUnlock;
    public GameStateScript gameStateScript;
    public EmployeeManager employeeManager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if(PlayerPrefs.HasKey(employeeManager.empNumber + "FirstName") || startUnlock)
        {
            UnlockNewEmp();
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void UnlockNewEmp()
    {
        if (gameStateScript.money >= unlockCost || startUnlock)
        {
            if(!startUnlock) gameStateScript.money -= unlockCost;
            employeeManager.StartUp();
            this.gameObject.SetActive(false);
        }
    }
}
