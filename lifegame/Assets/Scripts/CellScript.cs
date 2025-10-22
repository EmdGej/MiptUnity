using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.UIElements;
public enum CellState
{
    Cell,
    Glider,
    Gun,
    Toad,
    Spaceship,
    Explosion,
    RemoveHalfYourCells,
    RemoveHalfYourBar,
    ResetField,
    RemoveHalfEnemyCells,
    SwapColors,

    Empty
}
public enum CellColor {
    empty, white,red,blue
}
public class CellScript : MonoBehaviour
{
    [SerializeField] private Animator animator;
    public ParticleSystem birthFlash;
    public ParticleSystem deathFlash;
    int xCoord;
    int yCoord;

    public List<CellScript> neighbours;
    

    public MeshRenderer meshRenderer;

    private GameManager gameManager;
    public Dictionary<CellColor, int> curCount;

    public CellColor curColor;

    private Renderer animatorRenderer;
    
    // Start is called before the first frame update
    void Start()
    {

    }

    public void ConfigureCell(int xCoord, int yCoord)
    {
        this.xCoord = xCoord;
        this.yCoord = yCoord;
        // whiteMesh.enabled = true;
        // redMesh.enabled = false;
        // blueMesh.enabled = false;
        meshRenderer.material.SetColor("_Color", Color.white);
        curColor = CellColor.white;
        curCount = new Dictionary<CellColor, int>();
        curCount[CellColor.white] = 0;
        curCount[CellColor.blue] = 0;
        curCount[CellColor.red] = 0;
        // colorDict[Color.white] = whiteMesh;
        // colorDict[Color.red] = redMesh;
        // colorDict[Color.blue] = blueMesh;
        gameManager = GameObject.FindWithTag("Game Manager").GetComponent<GameManager>();
        animator.speed = 0.5f/gameManager.delay;
        animatorRenderer = animator.gameObject.GetComponent<Renderer>();
    }

    public int GetXCoord()
    {
        return xCoord;
    }
    public int GetYCoord()
    {
        return yCoord;
    }
    public void Hide() {
        meshRenderer.enabled = false;
    }
    public void Reveal() {
        meshRenderer.enabled = true;
    }

    public CellColor GetColor() {
        return curColor;
    }

    public void ChangeCellWhite(CellColor color) {
        if (CheckColor(CellColor.white))
        {
            curColor = color;
            meshRenderer.material.color = GameManager.cellColToRealCol[color];
            Assert.IsNotNull(animator);
            int hash = Animator.StringToHash("SomeAnim");
            Assert.IsTrue(animator.HasState(0, hash));
            animatorRenderer.material.color = Color.white;
            animator.Play("SomeAnim");

        }
        else
        {
            animatorRenderer.material.color = GameManager.cellColToRealCol[curColor];
            curColor = CellColor.white;
            meshRenderer.material.color = Color.white;
            animator.Play("SomeAnim");
        }
        
        // blueMesh.enabled = !blueMesh.enabled;
        // whiteMesh.enabled = !whiteMesh.enabled;
    }

    public void SetColor(CellColor color, bool withAnimation)
    {
        if (curColor == color) return;
        if(withAnimation)
        {
            animatorRenderer.material.color = GameManager.cellColToRealCol[curColor];
            animator.Play("SomeAnim");
        }
        curColor = color;
        meshRenderer.material.color = GameManager.cellColToRealCol[color];
    }
    
    public void SetRealColor(Color color) {
        if (meshRenderer.material.color == color) return;
        meshRenderer.material.color = color;
    }

    public bool CheckRealColor(Color color) {
        return meshRenderer.material.color == color;
    }
    public bool CheckColor(CellColor color) {
        return GetColor() == color;
    }

    public void CountAround() {
        foreach(var key in curCount.Keys.ToList()) {
            curCount[key] = 0;
        }
        for(int i = 0; i < neighbours.Count; ++i) {
            curCount[neighbours[i].GetColor()] += 1;
        }
    }

    public int CountAlive() {
        int sum = 0;
        foreach(var item in curCount) {
            if(item.Key != CellColor.white) {
                sum += item.Value;
            }
        }
        return sum;
    }

    public void AddNeighbour(CellScript other) {
        neighbours.Add(other);
    }

    private CellColor GetMaxColorAround() {
        int max = 0;
        CellColor maxColor = CellColor.white;
        foreach(var item in curCount) {
            if(item.Key != CellColor.white && item.Value >max) {
                max = item.Value;
                maxColor = item.Key;
            }
        }
        if(curCount[CellColor.blue] == curCount[CellColor.red]){
            maxColor = CellColor.white;
        }
        return maxColor;
    }


    public void MakeMove() {
        int alive = CountAlive();
        CellColor maxColor = GetMaxColorAround();
        if(!CheckColor(CellColor.white)) {
            if(alive != 2 && alive != 3) {
                ChangeCellWhite(maxColor);
            }
        } else {
            if(alive == 3) {
                ChangeCellWhite(maxColor);
            }
        }
    }

    public void MakeMoveMultiplayer() {
        int alive = CountAlive();
        CellColor maxColor = GetMaxColorAround();
        if(!CheckColor(CellColor.white)) {
            if(alive != 2 && alive != 3) {
                SetColor(CellColor.white, true);
            }
        } else {
            if(alive == 3) {
                SetColor(maxColor, true);
            }
        }
    }
    public void AddGlider() {
        SetColor(CellColor.white, true);
        for(int i = 0; i < neighbours.Count(); ++i) {
            if(i == 0 || i == 2 || i == 4) {
                neighbours[i].SetColor(CellColor.white, true);
            } else {
                neighbours[i].SetColor(CellColor.red, true);
            }
        }

    }
    void OnMouseDown()
    {
        gameManager.Clicked(this);
    }

    void OnMouseOver()
    {
        gameManager.MouseOverCell(this);
    }
    void OnMouseExit()
    {
        gameManager.MouseExitCell(this);
    }
    public IEnumerator TransitionColor(Color endColor, float duration)
    {
        Debug.Log("Start corutine");
        duration /= 2.0f;
        float elapsed = 0f;
        Color startColor;
        startColor = meshRenderer.material.color;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);

            Color currentColor = Color.Lerp(startColor, endColor, t);

            meshRenderer.material.color = currentColor;

            yield return null;
        }
        meshRenderer.material.color = endColor;
    }

    // Update is called once per frame
    void Update()
    { 
    }
}
