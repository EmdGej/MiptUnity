using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class StartButtonScript : MonoBehaviour
{

    public GameManager gameManager;

    public Toggle randomToggle;

    public Slider delaySlider;

    private Button startButton;
    [SerializeField] private GameObject backGround;



    // Start is called before the first frame update
    void Start()
    {

        startButton = GetComponent<Button>();

        startButton.onClick.AddListener(StartGame);
    }

    void StartGame() {
        if (randomToggle != null)
        {
            gameManager.ConfigureField(delaySlider.value, false, randomToggle.isOn);
        }
        else
        {
            gameManager.ConfigureField(delaySlider.value, true);
        }
        backGround.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
