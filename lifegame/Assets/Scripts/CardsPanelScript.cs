using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using System;
using System.Linq;
using UnityEngine.UI;


public class CardsPanelScript : MonoBehaviour
{

    public GameObject CellStateButtonPrefab;
    public Transform panelContainer;
    [SerializeField] private TextMeshProUGUI chooseText;
    [SerializeField] private Color badCardsColor;
    [SerializeField] private Color goodCardsColor;
    private CellState[] badStates;
    private CellState[] goodStates;
    private CellState[] neutralStates;
    void Awake()
    {
        panelContainer = GetComponent<Transform>();
        badStates = new CellState[] { CellState.RemoveHalfYourBar, CellState.Empty, CellState.RemoveHalfYourCells };
        neutralStates = new CellState[] { CellState.ResetField, CellState.SwapColors };
        goodStates = new CellState[] { CellState.Toad, CellState.Cell, CellState.Explosion, CellState.Glider, CellState.Gun, CellState.Spaceship, CellState.RemoveHalfEnemyCells };

    }
    
    private CellColor GetColorWithAdvantage()
    {

        if(GameManager.instance.curRedCount > GameManager.instance.curBlueCount)
        {
            return CellColor.red;
        } else
        {
            return CellColor.blue;
        }
    }

    public void ActivatePanel(CellColor color)
    {
        chooseText.gameObject.SetActive(true);
        if (color == CellColor.red)
        {
            Debug.Log("Red Panel!");
            chooseText.text = "Red chooses the card";
            chooseText.color = Color.red;
        }
        else
        {
            Debug.Log("Blue Panel!");
            chooseText.text = "Blue chooses the card";
            chooseText.color = Color.blue;
        }
        CellColor advantageColor = GetColorWithAdvantage();
        CellState[] cellStatesToChoose = (CellState[])Enum.GetValues(typeof(CellState));
        bool hasAdvantage = (color == advantageColor);
        if(hasAdvantage)
        {
            cellStatesToChoose = neutralStates.Concat(badStates).ToArray();
        } else
        {
            cellStatesToChoose = neutralStates.Concat(goodStates).ToArray();
        }

        CellState[] randomCellStates = cellStatesToChoose.OrderBy(c => UnityEngine.Random.value)
                                     .Take(3)
                                     .ToArray();
        foreach (CellState c in randomCellStates)
        {
            GameObject buttonGO = Instantiate(CellStateButtonPrefab, panelContainer);

            if(badStates.Contains(c))
            {
                buttonGO.GetComponent<Image>().color = badCardsColor;
            } else if(goodStates.Contains(c))
            {
                buttonGO.GetComponent<Image>().color = goodCardsColor;
            }
            TextMeshProUGUI tmpText = buttonGO.GetComponentInChildren<TextMeshProUGUI>();
            if (tmpText != null)
                tmpText.text = c.ToString();

            Button button = buttonGO.GetComponent<Button>();
            if (button != null)
            {
                button.onClick.AddListener(() => OnCellStateSelected(c));
            }
        }
    }
    void OnCellStateSelected(CellState cellState)
    {
        chooseText.gameObject.SetActive(false);
        foreach (Transform child in panelContainer)
        {
            if (child.GetComponent<Button>() != null)
            {
                Destroy(child.gameObject);
            }
        }
        GameManager.instance.curState = cellState;
        gameObject.SetActive(false);
    }
}
