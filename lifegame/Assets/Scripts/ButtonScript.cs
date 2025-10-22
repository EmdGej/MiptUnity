using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ButtonScript : MonoBehaviour
{
    public GameObject nextMenu;

    public GameObject curMenu;

    private Button button;
    // Start is called before the first frame update
    void Start()
    {
        button = GetComponent<Button>();

        button.onClick.AddListener(ChangeMenu);
    }

    void ChangeMenu() {
        if(nextMenu != null) {
            nextMenu.SetActive(true);
        }
        curMenu.SetActive(false);

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
