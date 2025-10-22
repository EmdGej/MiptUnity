using UnityEngine.SceneManagement;
using UnityEngine;
using TMPro;
using System.Collections.Generic;

public enum GameState
{
    menu,
    firstPlayerTurn,
    secondPlayerTurn,
    gameStarted,
    gameOver,
    firstPlayerPlaceCard,
    secondPlayerPlaceCard,
}
public class GameManager : MonoBehaviour
{
    static public GameManager instance;
    [SerializeField] private int maxHistorySize;
    [SerializeField] public int[] goals;
    private int curRedGoal = 0;
    private int curBlueGoal = 0;
    [SerializeField] GameObject progressBars;
    [SerializeField]
    private int maxIter;

    [SerializeField] private GameObject figuresPanel;
    [SerializeField] private GameObject cardsPanel;
    [SerializeField] private GameObject backGround;
    [SerializeField] private int maxIterWithoutCard;
    [SerializeField] TextMeshProUGUI redResults;
    [SerializeField] TextMeshProUGUI blueResults;
    [SerializeField] GameObject resultsPanel;
    [SerializeField] GameObject cardsPaneltext;
    Color redTeamColor = Color.red;
    
    Color blueTeamColor = Color.blue;

    private int redTotalCardUsed = 0;
    private int blueTotalCardUsed = 0;
    private CellScript curCell;
    public GameObject quadPrefab;
    public static Dictionary<CellColor, Color> cellColToRealCol;
    public GameObject pauseMenu;

    public float xRange = 16;

    public float yRange = 9;

    private float quadSize = 0.5f;

    private CellScript[,] cells;

    private LinkedList<CellColor[,]> colorHistory;
    private int xSize;

    private int ySize;


    public bool isClickable = true;

    public float delay;

    private float curCooldown;


    public CameraScript cameraScript;
    public bool isMultiplayer;
    public GameState gameState = GameState.menu;

    public CellState curState = CellState.Cell;

    public int redCellsStartCount = 0;

    public int blueCellsStartCount = 0;

    private int maxCellsToSet = 15;

    public int redScore = 0;

    public int blueScore = 0;

    public int curRedCount = 0;

    public int curBlueCount = 0;

    private int lastBlueCardIter = 0;

    private int lastRedCardIter = 0;

    public TextMeshProUGUI blueScoreText;
    public TextMeshProUGUI redScoreText;

    public TextMeshProUGUI winText;

    public TextMeshProUGUI redLeftText;

    public TextMeshProUGUI blueLeftText;
    public Dictionary<CellState, bool[,]> stateToConfig;
    private int curIter = 0;

    [SerializeField] public int pointsToWin;

    System.Random random;

    int curRotation = 0;
    bool hasCardPanel = false;


    void Awake()
    {
        colorHistory = new LinkedList<CellColor[,]>();
        stateToConfig = new Dictionary<CellState, bool[,]>();
        stateToConfig[CellState.Cell] = new bool[,] { { true } };
        stateToConfig[CellState.Glider] = new bool[,] {{false, false, true},
                                                       {true,  false, true},
                                                       {false, true,  true}};
        stateToConfig[CellState.Toad] = new bool[,] {{false,true,true,true},
                                                     {true,true,true,false}};
        stateToConfig[CellState.Spaceship] = new bool[,] {{true,false,false,true,false},
                                                     {false,false,false,false,true},
                                                     {true,false,false,false,true},
                                                     {false,true,true,true,true}};
        stateToConfig[CellState.Explosion] = new bool[10, 10];

        random = new System.Random();

        for (int i = 0; i < 10; i++)
        {
            for (int j = 0; j < 10; j++)
            {
                stateToConfig[CellState.Explosion][i, j] = random.NextDouble() < 0.75;
            }
        }
        int[,] gunLiveCells = new int[,]
        {
        {4,0}, {4,1}, {5,0}, {5,1},
        {4,10}, {5,10}, {6,10}, {7,11}, {8,12},{8,13}, {7,15},{6,16},{5,16},{5,17},{4,16},{3,15}, {2,13},{2,12}, {3,11},{5,14},
        {2,20}, {2,21}, {3,20}, {3,21}, {4,20}, {4,21}, {1,22}, {1,24}, {0,24},{5,22}, {5,24}, {6,24},
        {2,34}, {2,35}, {3,34}, {3,35}
        };
        stateToConfig[CellState.Gun] = new bool[36, 9];
        for (int i = 0; i < gunLiveCells.GetLength(0); i++)
        {
            int x = gunLiveCells[i, 0]; // ряд
            int y = gunLiveCells[i, 1]; // колонка
            stateToConfig[CellState.Gun][y, x] = true;
        }


        cellColToRealCol = new Dictionary<CellColor, Color>();
        cellColToRealCol[CellColor.white] = Color.white;
        cellColToRealCol[CellColor.blue] = blueTeamColor;
        cellColToRealCol[CellColor.red] = redTeamColor;
        instance = this;
    }

    private void UpdateExplosion()
    {
        for (int i = 0; i < 10; i++)
        {
            for (int j = 0; j < 10; j++)
            {
                stateToConfig[CellState.Explosion][i, j] = random.NextDouble() < 0.75;
            }
        }
    }
    private void CreateField() {
        xSize = (int)(2 * xRange / quadSize);

        ySize = (int)(2 * yRange / quadSize);

        cells = new CellScript[xSize, ySize];
        int i = 0;
        for (float xCoord = -xRange + quadSize / 2; xCoord <= xRange - quadSize / 2; xCoord += quadSize, ++i) {
            int j = 0;
            for (float yCoord = -yRange + quadSize / 2; yCoord <= yRange - quadSize / 2; yCoord += quadSize, ++j) {
                cells[i, j] = Instantiate(quadPrefab, new Vector3(xCoord, yCoord), quadPrefab.transform.rotation).GetComponent<CellScript>();
                cells[i, j].ConfigureCell(i, j);
            }
        }
    }

    private void RandomField() {
        int i = 0;
        for (float xCoord = -xRange + quadSize / 2; xCoord <= xRange - quadSize / 2; xCoord += quadSize, ++i) {
            int j = 0;
            for (float yCoord = -yRange + quadSize / 2; yCoord <= yRange - quadSize / 2; yCoord += quadSize, ++j) {
                if (Random.Range(0, 2) == 0) {
                    cells[i, j].ChangeCellWhite(CellColor.red);
                }
            }
        }
    }

    private void AddCellsNeighbours()
    {
        int i = 0;
        for (float xCoord = -xRange + quadSize / 2; xCoord <= xRange - quadSize / 2; xCoord += quadSize, ++i)
        {
            int j = 0;
            for (float yCoord = -yRange + quadSize / 2; yCoord <= yRange - quadSize / 2; yCoord += quadSize, ++j)
            {
                for (int k = -1; k <= 1; ++k)
                {
                    for (int l = -1; l <= 1; ++l)
                    {
                        if (k == 0 && l == 0)
                        {
                            continue;
                        }
                        if (i + k >= 0 && i + k < xSize && j + l < ySize && j + l >= 0)
                        {
                            cells[i, j].AddNeighbour(cells[i + k, j + l]);

                        }

                    }
                }
            }
        }
    }

    public void ResetField()
    {
        UpdateHistory();
        int i = 0;
        for (float xCoord = -xRange + quadSize / 2; xCoord <= xRange - quadSize / 2; xCoord += quadSize, ++i)
        {
            int j = 0;
            for (float yCoord = -yRange + quadSize / 2; yCoord <= yRange - quadSize / 2; yCoord += quadSize, ++j)
            {
                cells[i, j].SetColor(CellColor.white, false);
            }
        }
    }
    public void ReturnField()
    {
        if (colorHistory.Count == 0)
        {
            Debug.Log("nothing happened");
            return;
        }
        Debug.Log("remove happened");
        CellColor[,] colors = colorHistory.Last.Value;
        int i = 0;
        for (float xCoord = -xRange + quadSize / 2; xCoord <= xRange - quadSize / 2; xCoord += quadSize, ++i)
        {
            int j = 0;
            for (float yCoord = -yRange + quadSize / 2; yCoord <= yRange - quadSize / 2; yCoord += quadSize, ++j)
            {
                cells[i, j].SetColor(colors[i, j], false);
            }
        }
        colorHistory.RemoveLast();
    }
    public void ConfigureField(float otherDelay, bool isMultiplayer, bool random = false) {

        delay = otherDelay;

        curCooldown = 0;


        CreateField();
        if (random) {
            RandomField();
        }

        AddCellsNeighbours();

        this.isMultiplayer = isMultiplayer;

        cameraScript.ResetCamera();
        if (isMultiplayer) {
            progressBars.SetActive(true);
            gameState = GameState.firstPlayerTurn;
        } else {
            figuresPanel.SetActive(true);
            gameState = GameState.gameStarted;
        }
    }

    public GameState GetGameState() {
        return gameState;
    }

    public void AddBlueCells(int cellsToAdd) {
        blueCellsStartCount += cellsToAdd;
    }

    public void AddRedCells(int cellsToAdd) {
        redCellsStartCount += cellsToAdd;
    }


    private void HideCells() {
        for (int i = 0; i < xSize; ++i) {
            for (int j = 0; j < ySize; ++j) {
                cells[i, j].Hide();
            }
        }
    }
    private void RevealCells() {
        for (int i = 0; i < xSize; ++i) {
            for (int j = 0; j < ySize; ++j) {
                cells[i, j].Reveal();
            }
        }
    }
    private void PauseGame() {
        ShowScoreInfo(false);
        progressBars.SetActive(false);
        hasCardPanel = cardsPanel.activeSelf;
        figuresPanel.SetActive(false);
        cardsPanel.SetActive(false);
        cardsPaneltext.SetActive(false);
        ShowCellsLeft(false);

        HideCells();
        pauseMenu.SetActive(true);
        backGround.SetActive(true);
    }

    public void UnpauseGame() {
        if (isMultiplayer) {
            progressBars.SetActive(true);
            cardsPanel.SetActive(hasCardPanel);
            cardsPaneltext.SetActive(hasCardPanel);
        } else
        {
            figuresPanel.SetActive(true);
        }
        RevealCells();
        pauseMenu.SetActive(false);
        backGround.SetActive(false);
    }
    private void CheckSpace()
    {
        if (Input.GetKeyDown(KeyCode.Space) && gameState == GameState.gameStarted && !IsPaused())
        {
            isClickable = !isClickable;
            curCooldown = 0;
        }
    }
    private void CheckRotation()
    {
        if(Input.GetKeyDown(KeyCode.R) && isClickable && !IsPaused())
        {
            curRotation = (curRotation + 1) % 4;
            RemoveHover();
        }
    }

    public void ResetGame() {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private void CheckEsc() {
        if (Input.GetKeyDown(KeyCode.Escape) && gameState != GameState.menu) {
            if (gameState == GameState.gameOver) {
                ResetGame();
            } else if (IsPaused()) {
                UnpauseGame();
            } else {
                PauseGame();
            }
        }
    }

    public bool IsPaused() {
        return pauseMenu.activeSelf;
    }
    private void UpdateScore() {
        curRedCount = 0;
        curBlueCount = 0;
        for (int i = 0; i < xSize; ++i) {
            for (int j = 0; j < ySize; ++j) {
                if (cells[i, j].CheckColor(CellColor.red)) {
                    redScore += 1;
                    curRedCount += 1;
                } else if (cells[i, j].CheckColor(CellColor.blue)) {
                    blueScore += 1;
                    curBlueCount += 1;
                }
            }
        }
    }
    private void UpdateScoreText() {
        redScoreText.text = "RED SCORE: " + redScore;
        blueScoreText.text = "BLUE SCORE: " + blueScore;
    }

    private void ShowScoreInfo(bool flag) {
        redScoreText.enabled = blueScoreText.enabled = flag;
    }

    private void ShowWinText() {
        if (blueScore > redScore)
        {
            winText.text = "Blue Team Wins!";
        }
        else if (blueScore == redScore)
        {
            winText.text = "Draw!";
        }
        else
        {
            winText.text = "Red Team Wins!";
        }
        redResults.text = "Red results \n" +
                        "Total Card Used : " + redTotalCardUsed + '\n' +
                        "Total Score: " + redScore + '\n';
        blueResults.text = "Blue results \n" +
                        "Total Card Used : " + blueTotalCardUsed + '\n' +
                        "Total Score: " + blueScore + '\n';
        resultsPanel.SetActive(true);
    }

    private void ShowCellsLeft(bool flag) {
        if (gameState == GameState.firstPlayerTurn) {
            redLeftText.enabled = flag;
            if (GetRedLeft() == 0) {
                redLeftText.text = "Press space to pass move";
            } else {
                redLeftText.text = GetRedLeft() + " red cells left";
            }
        } else if (gameState == GameState.secondPlayerTurn) {
            blueLeftText.enabled = flag;
            if (GetBlueLeft() == 0) {
                blueLeftText.text = "Press space to start game";
            } else {
                blueLeftText.text = GetBlueLeft() + " blue cells left";
            }
        }
    }

    public int GetRedLeft() {
        return maxCellsToSet - redCellsStartCount;
    }

    public int GetBlueLeft() {
        return maxCellsToSet - blueCellsStartCount;
    }

    public void QuitGame() {
        Application.Quit();
    }



    public void UpdateCellState(CellState newState)
    {
        curState = newState;
        if (gameState != GameState.menu)
        {
            RemoveHover();
        }
    }

    public void Clicked(CellScript cell)
    {
        if (cardsPanel.activeSelf)
        {
            return;
        }
        if (isClickable && !IsPaused())
        {
            if (!isMultiplayer)
            {
                UpdateHistory();
                if (curState == CellState.Cell)
                {
                    cell.ChangeCellWhite(CellColor.red);
                }
                else
                {
                    AddFigure(cell, CellColor.red);
                }
            }
            else if (isMultiplayer && GetGameState() == GameState.firstPlayerTurn && (cell.CheckColor(CellColor.red) || GetRedLeft() > 0))
            {
                UpdateHistory();
                cell.ChangeCellWhite(CellColor.red);
                if (cell.CheckColor(CellColor.red))
                {
                    AddRedCells(1);
                }
                else
                {
                    AddRedCells(-1);
                }
            }
            else if (isMultiplayer && GetGameState() == GameState.secondPlayerTurn && !cell.CheckColor(CellColor.red) && (cell.CheckColor(CellColor.blue) || GetBlueLeft() > 0))
            {
                UpdateHistory();
                cell.ChangeCellWhite(CellColor.blue);
                if (cell.CheckColor(CellColor.blue))
                {
                    AddBlueCells(1);
                }
                else
                {
                    AddBlueCells(-1);
                }
            }
            else if (GetGameState() == GameState.firstPlayerPlaceCard)
            {
                UpdateHistory();
                if (curState == CellState.Cell)
                {
                    cell.ChangeCellWhite(CellColor.red);
                }
                else
                {
                    AddFigure(cell, CellColor.red);
                }
                gameState = GameState.gameStarted;
                isClickable = false;
            }
            else if (GetGameState() == GameState.secondPlayerPlaceCard)
            {
                UpdateHistory();
                if (curState == CellState.Cell)
                {
                    cell.ChangeCellWhite(CellColor.blue);
                }
                else
                {
                    AddFigure(cell, CellColor.blue);
                }
                gameState = GameState.gameStarted;
                isClickable = false;
            }
        }
    }
    private (int, int) GetIndexesByRotation(int i, int j, int rows, int cols)
    {   
        int x = 0, y = 0;

        switch (curRotation)
        {
            case 0: // 0°
                x = i;
                y = j;
                break;
            case 1: // 90°
                x = j;
                y = rows - 1 - i;
                break;
            case 2: // 180°
                x = rows - 1 - i;
                y = cols - 1 - j;
                break;
            case 3: // 270°
                x = cols - 1 - j;
                y = i;
                break;
        }
        return (x, y);
    }
    public void HoverFigure(CellScript cell)
    {
        bool[,] figureConfig = stateToConfig[curState];
        int cellX = cell.GetXCoord();
        int cellY = cell.GetYCoord();
        int sizeX = figureConfig.GetLength(0);
        int sizeY = figureConfig.GetLength(1);
        Debug.Log(cellX);
        for (int i = 0; i < sizeX; ++i)
        {
            for (int j = 0; j < sizeY; ++j)
            {
                var (x, y) = GetIndexesByRotation(i, j, sizeX, sizeY);
                if (figureConfig[i, j] && x + cellX < cells.GetLength(0) && y + cellY < cells.GetLength(1))
                {
                    cells[x + cellX, y + cellY].SetRealColor(Color.red * 0.5f);
                }
            }
        }
    }

    public void RemoveHover()
    {
        for (int i = 0; i < cells.GetLength(0); ++i)
        {
            for (int j = 0; j < cells.GetLength(1); ++j)
            {
                cells[i, j].SetRealColor(cellColToRealCol[cells[i, j].GetColor()]);
            }
        }
    }

    public void AddFigure(CellScript cell, CellColor col)
    {
        bool[,] figureConfig = stateToConfig[curState];
        int cellX = cell.GetXCoord();
        int cellY = cell.GetYCoord();
        int sizeX = figureConfig.GetLength(0);
        int sizeY = figureConfig.GetLength(1);
        Debug.Log(cellX);
        for (int i = 0; i < sizeX; ++i)
        {
            for (int j = 0; j < sizeY; ++j)
            {
                var (x, y) = GetIndexesByRotation(i, j, sizeX, sizeY);
                if (figureConfig[i, j] && x + cellX < cells.GetLength(0) && y + cellY < cells.GetLength(1))
                {
                    cells[x + cellX, y + cellY].SetColor(col, true);
                }
            }
        }
        if (curState == CellState.Explosion)
        {
            UpdateExplosion();
        }
    }
    public void MouseOverCell(CellScript cell)
    {
        if (cardsPanel.activeSelf)
        {
            return;
        }
        curCell = cell;
        if (isClickable && !IsPaused())
        {
            if (curState == CellState.Cell && curCell.curColor != CellColor.white)
            {
                return;
            }
            HoverFigure(cell);
        } else
        {
            RemoveHover();
        }
    }
    public void MouseExitCell(CellScript cell)
    {
        if (isClickable && !IsPaused())
        {
            RemoveHover();
        }
    }
    private void UpdateHistory()
    {
        xSize = (int)(2 * xRange / quadSize);

        ySize = (int)(2 * yRange / quadSize);

        CellColor[,] colors = new CellColor[xSize, ySize];
        int i = 0;
        for (float xCoord = -xRange + quadSize / 2; xCoord <= xRange - quadSize / 2; xCoord += quadSize, ++i)
        {
            int j = 0;
            for (float yCoord = -yRange + quadSize / 2; yCoord <= yRange - quadSize / 2; yCoord += quadSize, ++j)
            {
                colors[i, j] = cells[i, j].GetColor();
            }
        }
        colorHistory.AddLast(colors);
        if (colorHistory.Count > maxHistorySize)
        {
            colorHistory.RemoveFirst();
        }
    }

    void RemoveHalfCells(CellColor col)
    {
        int i = 0;
        for (float xCoord = -xRange + quadSize / 2; xCoord <= xRange - quadSize / 2; xCoord += quadSize, ++i) {
            int j = 0;
            for (float yCoord = -yRange + quadSize / 2; yCoord <= yRange - quadSize / 2; yCoord += quadSize, ++j) {
                if (random.NextDouble() < 0.5 && cells[i, j].curColor == col)
                {
                    cells[i, j].SetColor(CellColor.white, false);
                }
            }
        }
    }
    private void SwapColors()
    {
        UpdateHistory();
        int i = 0;
        for (float xCoord = -xRange + quadSize / 2; xCoord <= xRange - quadSize / 2; xCoord += quadSize, ++i) {
            int j = 0;
            for (float yCoord = -yRange + quadSize / 2; yCoord <= yRange - quadSize / 2; yCoord += quadSize, ++j) {
                if (cells[i, j].CheckColor(CellColor.blue))
                {
                    cells[i, j].SetColor(CellColor.red, false);
                } else if (cells[i, j].CheckColor(CellColor.red))
                {
                    cells[i, j].SetColor(CellColor.blue, false);
                }
            }
        }
    }

    private void ProcessCard()
    {
        if (curState == CellState.RemoveHalfYourBar)
        {
            if (gameState == GameState.firstPlayerPlaceCard)
            {
                redScore /= 2;
            }
            else
            {
                blueScore /= 2;
            }
        }
        else if (curState == CellState.RemoveHalfYourCells)
        {
            if (gameState == GameState.firstPlayerPlaceCard)
            {
                RemoveHalfCells(CellColor.red);
            }
            else
            {
                RemoveHalfCells(CellColor.blue);
            }
        }
        else if (curState == CellState.ResetField)
        {
            ResetField();
        }
        else if (curState == CellState.Empty)
        {

        }
        else if (curState == CellState.RemoveHalfEnemyCells)
        {
            if (gameState == GameState.firstPlayerPlaceCard)
            {
                RemoveHalfCells(CellColor.blue);
            }
            else
            {
                RemoveHalfCells(CellColor.red);
            }
        }
        else if (curState == CellState.SwapColors)
        {
            SwapColors();
        }
        else
        {
            return;
        }
        gameState = GameState.gameStarted;
        isClickable = false;
    }

    private bool CheckIsCurSameWith(CellColor[,] other, CellColor col)
    {
        int i = 0;
        for (float xCoord = -xRange + quadSize / 2; xCoord <= xRange - quadSize / 2; xCoord += quadSize, ++i)
        {
            int j = 0;
            for (float yCoord = -yRange + quadSize / 2; yCoord <= yRange - quadSize / 2; yCoord += quadSize, ++j)
            {
                if (other[i, j] != cells[i, j].GetColor() && (other[i,j] == col || cells[i,j].CheckColor(col)))
                {
                    return false;
                }
            }
        }
        return true;
    }
    private bool CheckIsPrevNStateSame(int N, CellColor col)
    {
        if (colorHistory.Count < N)
        {
            return false;
        }
        var curNode = colorHistory.Last;
        for (int i = 0; i < N - 1; ++i)
        {
            curNode = curNode.Previous;
        }
        var curNodeVal = curNode.Value;
        return CheckIsCurSameWith(curNodeVal, col);

    }


    // Update is called once per frame
    void Update()
    {

        CheckEsc();
        if (cardsPanel.activeSelf || IsPaused())
        {
            return;
        }
        CheckRotation();
        if (gameState == GameState.firstPlayerPlaceCard || gameState == GameState.secondPlayerPlaceCard)
        {
            ProcessCard();
            return;
        }
        if(gameState == GameState.firstPlayerTurn  && !IsPaused()) {
            ShowCellsLeft(true);
            if(redCellsStartCount == maxCellsToSet) {
                if(Input.GetKeyDown(KeyCode.Space)) {
                    ShowCellsLeft(false);
                    gameState = GameState.secondPlayerTurn;
                }
            }
            return;
        }
        if(gameState == GameState.secondPlayerTurn && !IsPaused()) {
            ShowCellsLeft(true);
            if(blueCellsStartCount == maxCellsToSet) {
                if(Input.GetKeyDown(KeyCode.Space)) {
                    ShowCellsLeft(false);
                    gameState = GameState.gameStarted;
                    isClickable = false;
                }
            }
            return;
        }
        curCooldown -= Time.deltaTime;

        if(!isMultiplayer)
            CheckSpace();

        if(!isClickable && curCooldown <= 0 && gameState == GameState.gameStarted && !IsPaused()) {
            curCooldown = delay;
            for (int i = 0; i < xSize; ++i)
            {
                for (int j = 0; j < ySize; ++j)
                {
                    cells[i, j].CountAround();
                }
            }
            bool isStop = true;
            UpdateHistory();
            for (int i = 0; i < xSize; ++i)
            {
                for (int j = 0; j < ySize; ++j)
                {

                    if (isMultiplayer)
                    {
                        cells[i, j].MakeMoveMultiplayer();
                    }
                    else
                    {
                        cells[i, j].MakeMove();
                    }

                }
            }
            UpdateScore();
            UpdateScoreText();
            ++curIter;
            if (((curRedGoal < goals.Length && redScore >= goals[curRedGoal]) ||
               ((curIter - lastRedCardIter >= maxIterWithoutCard) && (curRedCount == 0 ||
               CheckIsPrevNStateSame(1, CellColor.red) ||
               CheckIsPrevNStateSame(2, CellColor.red)))) && isMultiplayer)
            {
                ++redTotalCardUsed;
                lastRedCardIter = curIter;
                isClickable = true;
                cardsPanel.SetActive(true);
                cardsPanel.GetComponent<CardsPanelScript>().ActivatePanel(CellColor.red);
                gameState = GameState.firstPlayerPlaceCard;
                if (curRedGoal < goals.Length && redScore >= goals[curRedGoal])
                {

                    ++curRedGoal;
                }
            } else if (((curBlueGoal < goals.Length && blueScore >= goals[curBlueGoal]) ||
               ((curIter - lastBlueCardIter >= maxIterWithoutCard) && (curBlueCount == 0 ||
               CheckIsPrevNStateSame(1, CellColor.blue) ||
               CheckIsPrevNStateSame(2, CellColor.blue)))) && isMultiplayer)
            {
                ++blueTotalCardUsed;
                lastBlueCardIter = curIter;
                if (curBlueCount == 0)
                    Debug.Log("Blue have zero");
                if (CheckIsPrevNStateSame(1, CellColor.blue))
                    Debug.Log("Same prev turn");
                if (CheckIsPrevNStateSame(2, CellColor.blue))
                    Debug.Log("Same prevprev turn");
                isClickable = true;
                cardsPanel.SetActive(true);
                cardsPanel.GetComponent<CardsPanelScript>().ActivatePanel(CellColor.blue);
                gameState = GameState.secondPlayerPlaceCard;
                if(curBlueGoal < goals.Length && blueScore >= goals[curBlueGoal])
                {
                    ++curBlueGoal;
                }
            }
            if((curIter > maxIter || redScore >= pointsToWin || blueScore >= pointsToWin) && isMultiplayer) {
                
                gameState = GameState.gameOver;
                ShowWinText();
            }
        }        
    }
    
}
