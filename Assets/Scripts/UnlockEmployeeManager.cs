using UnityEngine;

public class UnlockEmployeeManager : MonoBehaviour
{
    public int unlockCost;
    public GameStateScript gameStateScript;
    public EmployeeManager employeeManager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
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
            employeeManager.StartUp();
            this.gameObject.SetActive(false);
        }
    }
}
