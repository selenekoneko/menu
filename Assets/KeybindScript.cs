using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using TMPro;

public class KeybindScript : MonoBehaviour
{

    private Dictionary<string, KeyCode> keys = new Dictionary<string, KeyCode>();

    public TMP_Text up, left, down, right;

    private GameObject currentKey;
    public Color32 normal = new Color32(39, 171, 249, 255);
    public Color32 selected = new Color32(239, 116, 36, 255);

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        keys.Add("Up", KeyCode.W);
        keys.Add("Left", KeyCode.A);
        keys.Add("Right", KeyCode.S);
        keys.Add("Down", KeyCode.D);

        up.text = keys["Up"].ToString();
        left.text = keys["Left"].ToString();
        right.text = keys["Right"].ToString();
        down.text = keys["Down"].ToString();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(keys["Up"]))
        {
            Debug.Log("Up");
        }
        if (Input.GetKeyDown(keys["Left"]))
        {
            Debug.Log("Left");
        }
        if (Input.GetKeyDown(keys["Right"]))
        {
            Debug.Log("Right");
        }
        if (Input.GetKeyDown(keys["Down"]))
        {
            Debug.Log("Down");
        }
        
    }
    private void OnGUI()
    {
        if (currentKey != null)
        {
            Event e = Event.current;
            if (e.isKey)
            {
                keys[currentKey.name] = e.keyCode;
                currentKey.transform.GetComponentInChildren<TMP_Text>().text = e.keyCode.ToString();
                currentKey.GetComponent<Image>().color = normal;

                currentKey = null;
            }
        }
    }
    public void ChangeKey(GameObject clicked)
    {
        currentKey = clicked;
        currentKey.GetComponent<Image>().color = selected;
    }
}
