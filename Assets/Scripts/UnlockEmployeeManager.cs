using UnityEngine;

public class UnlockEmployeeManager : MonoBehaviour
{
    public int unlockCost;
    public GameStateScript gameStateScript;
    public EmployeeManager employeeManager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if(unlockCost == 0)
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
        if (gameStateScript.money >= unlockCost)
        {
            gameStateScript.money -= unlockCost;
            if(unlockCost == 0) unlockCost = 100;
            employeeManager.StartUp();
            this.gameObject.SetActive(false);
        }
    }
}
