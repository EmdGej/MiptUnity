using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CardsHider : MonoBehaviour
{
    [SerializeField] private KeyCode key = KeyCode.LeftShift;
    private Image panelImage;
    [SerializeField] private GameObject panel;
    public GameObject[] panelButtons;
    [SerializeField] private GameObject textToHide;




    private bool isHidden = false;
    
    void Start()
    {
        panelImage = panel.GetComponent<Image>();
        int count = panel.transform.childCount;
        panelButtons = new GameObject[count];

        for (int i = 0; i < count; i++)
        {
            panelButtons[i] = panel.transform.GetChild(i).gameObject;
        }
    }

    void Update()
    {
        if(panel.gameObject.activeSelf)
        {
            int count = panel.transform.childCount;
            panelButtons = new GameObject[count];

            for (int i = 0; i < count; i++)
            {
                panelButtons[i] = panel.transform.GetChild(i).gameObject;
            }
            if (Input.GetKey(key))
            {
                SetObjectsActive(false);
                isHidden = true;
            }
            else {
                SetObjectsActive(true);
                isHidden = false;
            }
        }
    }

    void SetObjectsActive(bool state)
    {
        panelImage.enabled = state;
        foreach (var button in panelButtons)
        {
            button.SetActive(state);
        }
        textToHide.SetActive(state);
    }
}
