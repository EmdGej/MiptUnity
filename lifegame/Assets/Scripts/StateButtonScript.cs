using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class StateButtonScript : MonoBehaviour
{
    private Button button;
    [SerializeField] private CellState state;

    void Awake()
    {
        button = GetComponent<Button>();

        // Подписка на клик
        button.onClick.AddListener(OnButtonClick);
    }

    void OnButtonClick()
    {
        GameManager.instance.UpdateCellState(state);
    }
}
