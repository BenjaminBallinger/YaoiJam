using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static UnityEditor.PlayerSettings;

public class DragManager : MonoBehaviour
{
    public GameObject characterInfo, characterInfoUI;
    public Image characterImage;
    public TextMeshProUGUI stats;
    public Vector2 mousePos, pos;
    public LayerMask selectableLayer, dropableLayer;
    public Collider2D detectedDollider;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            mousePos = Input.mousePosition;
            pos = Camera.main.ScreenToWorldPoint(mousePos);
            detectedDollider = Physics2D.OverlapPoint(pos, selectableLayer);
        }
        if (detectedDollider != null)
        {
            mousePos = Input.mousePosition;
            pos = Camera.main.ScreenToWorldPoint(mousePos);
            detectedDollider.gameObject.transform.position = pos;
        }
        if (Input.GetMouseButtonUp(0) && detectedDollider != null)
        {
            Collider2D currentCollider = detectedDollider;
            mousePos = Input.mousePosition;
            pos = Camera.main.ScreenToWorldPoint(mousePos);
            detectedDollider = Physics2D.OverlapPoint(pos, dropableLayer);
            if (detectedDollider != currentCollider)
            {
                if (detectedDollider != null)
                {
                    currentCollider.gameObject.transform.position = detectedDollider.gameObject.transform.position;
                }
                else
                {
                    currentCollider.gameObject.transform.position = currentCollider.gameObject.GetComponent<EmployeeManager>().originalPos;
                }
                detectedDollider = null;
                currentCollider = null;
            }
            else
            {
                if (Mathf.Abs(currentCollider.gameObject.GetComponent<EmployeeManager>().originalPos.x - currentCollider.gameObject.transform.position.x) < 0.5f && Mathf.Abs(currentCollider.gameObject.GetComponent<EmployeeManager>().originalPos.y - currentCollider.gameObject.transform.position.y) < 0.5f)
                {
                    //This doesn't work yet
                    print("working");
                    characterInfo.SetActive(true);
                    characterInfoUI.SetActive(true);
                    characterImage.sprite = currentCollider.gameObject.GetComponent<EmployeeManager>().characterImage;
                    stats.text = "S  I  M  P\r\n" + currentCollider.gameObject.GetComponent<EmployeeManager>().strength+ "  " + currentCollider.gameObject.GetComponent<EmployeeManager>().intelligence + "  " + currentCollider.gameObject.GetComponent<EmployeeManager>().moxie + "  " + currentCollider.gameObject.GetComponent<EmployeeManager>().perception;
                }
                currentCollider.gameObject.transform.position = currentCollider.gameObject.GetComponent<EmployeeManager>().originalPos;
                detectedDollider = null;
                currentCollider = null;
            }
                
        }
    }
    public void CloseMenu()
    {
        characterInfo.SetActive(false);
        characterInfoUI.SetActive(false);
    }
}
