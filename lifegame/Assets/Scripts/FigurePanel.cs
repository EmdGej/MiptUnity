using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class FigurePanel : MonoBehaviour
{
    [SerializeField] private Button[] buttons;
    [SerializeField] private Color normalColor = Color.white;
    [SerializeField] private Color highlightedColor = Color.red;

    private Button lastButton;

    private void Start()
    {
        foreach (var btn in buttons)
        {
            if (btn == null) continue;

            Image img = btn.GetComponent<Image>();
            if (img != null)
                img.color = normalColor;

            btn.onClick.AddListener(() => OnButtonClick(btn));
        }
    }

    private void OnButtonClick(Button clickedButton)
    {

        if (lastButton != null)
        {
            var lastImg = lastButton.GetComponent<Image>();
            if (lastImg != null)
                lastImg.color = normalColor;
        }

        var img = clickedButton.GetComponent<Image>();
        if (img != null)
            img.color = highlightedColor;

        lastButton = clickedButton;
    }
}
