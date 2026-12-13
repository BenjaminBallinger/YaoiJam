using UnityEngine;
using static UnityEditor.PlayerSettings;

public class EmployeeManager : MonoBehaviour
{
    public int strength, intelligence, moxie, perception;
    public Vector2 originalPos, mousePos, pos;
    public LayerMask selectableLayer;
    public Collider2D detectedDollider;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        originalPos = transform.position;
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
            detectedDollider.gameObject.transform.position = originalPos;
            detectedDollider = null;
        }
    }
}
