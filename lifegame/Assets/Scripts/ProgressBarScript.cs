using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class ProgressBarScript : MonoBehaviour
{
    [SerializeField] private Slider redSlider;
    [SerializeField] private Slider blueSlider;
    [SerializeField] private RectTransform blueMarksContainer;
    [SerializeField] private RectTransform redMarksContainer;
    [SerializeField] private RectTransform markPrefab;

    void Start()
    {
        redSlider.minValue = 0;
        redSlider.maxValue = GameManager.instance.pointsToWin;
        redSlider.value = 0;
        blueSlider.minValue = 0;
        blueSlider.maxValue = GameManager.instance.pointsToWin;
        blueSlider.value = 0;
        CreateMarks();
    }

    void Update()
    {
        if(GameManager.instance.gameState != GameState.menu)
        {
            redSlider.value = GameManager.instance.redScore;
            blueSlider.value = GameManager.instance.blueScore;
        }
    }
void CreateMarks()
{
    foreach (int mark in GameManager.instance.goals)
    {
        // создаем экземпляр отметки
        RectTransform markInstanceBlue = Instantiate(markPrefab, blueMarksContainer);
        
        RectTransform markInstanceRed = Instantiate(markPrefab, redMarksContainer);
        
        float normalizedValue = mark / redSlider.maxValue;

        markInstanceRed.anchorMin = new Vector2(normalizedValue, 0f);
        markInstanceRed.anchorMax = new Vector2(normalizedValue, 1f);
        markInstanceRed.anchoredPosition = Vector2.zero;
        markInstanceBlue.anchorMin = new Vector2(normalizedValue, 0f);
        markInstanceBlue.anchorMax = new Vector2(normalizedValue, 1f);
        markInstanceBlue.anchoredPosition = Vector2.zero;
    }
}
}
