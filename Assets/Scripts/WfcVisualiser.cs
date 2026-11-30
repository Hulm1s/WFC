using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using WFC.Core;

public enum TileSetMode { Full, NoEmptyNoCross, OnlyFour, Impossible };
public class WfcVisualiser : MonoBehaviour
{
    public TileSetMode tileSet = TileSetMode.Full;
    public int width = 10;
    public int height = 10;
    public int seed = 42;
    private WfcGrid wfcGrid;
    private List<TileData> tiles;

    private SpriteRenderer[,] cellViews;
    public Sprite cellSprite;

    // Start is called before the first frame update
    void Start()
    {
        InitWfc();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            StepResult result = wfcGrid.Step();
            UpdateView();
            switch (result)
            {
                case StepResult.Running:
                    Debug.Log($"popped: {wfcGrid.LastCellsPopped}, removed: {wfcGrid.LastTilesRemoved}");
                    break;
                case StepResult.Finished:
                    Debug.Log("Generation Finished!");
                    break;
                case StepResult.Contradicted:
                    Debug.Log($"Contradiction at x={wfcGrid.ContradictionCell.X}, y={wfcGrid.ContradictionCell.Y}");
                    break;
            }
        }
        if (Input.GetKeyDown(KeyCode.R))
        {
            InitWfc();
        }
        if (Input.GetKeyDown(KeyCode.T))
        {
            int runs = 100;
            int contradictions = 0; 

            for (int s = 0; s< runs; s++)
            {
                WfcGrid grid = new WfcGrid(width, height, tiles, s);

                StepResult result = StepResult.Running;
                while (result == StepResult.Running)
                {
                    result = grid.Step();
                    UpdateView();
                } 

                if(result == StepResult.Contradicted)
                {
                    contradictions++;
                }
            }

            Debug.Log($"{contradictions} / {runs} ended in a contradiction");
        }
    }

    void InitWfc()
    {
        foreach (Transform child in transform)
        {
            Destroy(child.gameObject);
        }

        //zakladni sada dilku
        switch (tileSet)
        {
            
            case TileSetMode.Full:
                tiles = new List<TileData>{
                    new TileData("Prazdno", ' ', 0, 0, 0, 0),
                    new TileData("Rovna_SJ", '║', 1, 0, 1, 0),
                    new TileData("Rovna_VZ", '═', 0, 1, 0, 1),
                    new TileData("Krizovatka", '╬', 1, 1, 1, 1),
                    new TileData("Roh_SV", '╚', 1, 1, 0, 0),
                    new TileData("Roh_VJ", '╔', 0, 1, 1, 0),
                    new TileData("Roh_JZ", '╗', 0, 0, 1, 1),
                    new TileData("Roh_ZS", '╝', 1, 0, 0, 1)
                };
                break;
            case TileSetMode.NoEmptyNoCross:
                tiles = new List<TileData>{
                //new TileData("Prazdno", ' ', 0, 0, 0, 0),
                new TileData("Rovna_SJ", '║', 1, 0, 1, 0),
                new TileData("Rovna_VZ", '═', 0, 1, 0, 1),
                //new TileData("Krizovatka", '╬', 1, 1, 1, 1),
                new TileData("Roh_SV", '╚', 1, 1, 0, 0),
                new TileData("Roh_VJ", '╔', 0, 1, 1, 0),
                new TileData("Roh_JZ", '╗', 0, 0, 1, 1),
                new TileData("Roh_ZS", '╝', 1, 0, 0, 1)
                };
                break;
            case TileSetMode.OnlyFour:
                tiles = new List<TileData>{
                //new TileData("Prazdno", ' ', 0, 0, 0, 0),
                new TileData("Rovna_SJ", '║', 1, 0, 1, 0),
                new TileData("Rovna_VZ", '═', 0, 1, 0, 1),
                //new TileData("Krizovatka", '╬', 1, 1, 1, 1),
                new TileData("Roh_SV", '╚', 1, 1, 0, 0),
                new TileData("Roh_VJ", '╔', 0, 1, 1, 0),
                //new TileData("Roh_JZ", '╗', 0, 0, 1, 1),
                //new TileData("Roh_ZS", '╝', 1, 0, 0, 1)
                };
                break;
            case TileSetMode.Impossible:
                tiles = new List<TileData>{
                //new TileData("Prazdno", ' ', 0, 0, 0, 0),
                //new TileData("Rovna_SJ", '║', 1, 0, 1, 0),
                //new TileData("Rovna_VZ", '═', 0, 1, 0, 1),
                //new TileData("Krizovatka", '╬', 1, 1, 1, 1),
                new TileData("Roh_SV", '╚', 1, 1, 0, 0),
                new TileData("Roh_VJ", '╔', 0, 1, 1, 0),
                //new TileData("Roh_JZ", '╗', 0, 0, 1, 1),
                //new TileData("Roh_ZS", '╝', 1, 0, 0, 1)
                };
                break;
        }
        
            
        
        wfcGrid = new WfcGrid(width, height, tiles, seed);
        Debug.Log("Mřížka připravena! Mačkej MEZERNÍK pro skládání krok za krokem.");
        cellViews = new SpriteRenderer[width, height];
        for(int x = 0; x < width; x++)
        {
            for(int y = 0; y < height; y++)
            {
                GameObject cellObj = new GameObject($"Cell_{x}_{y}");
                cellObj.transform.position = new Vector3(x, y, 0);
                cellObj.transform.localScale = Vector3.one * 0.9f;
                cellViews[x, y] = cellObj.AddComponent<SpriteRenderer>();
                cellViews[x, y].sprite = cellSprite;
                cellObj.transform.parent = this.transform;
            }
        }
        UpdateView();
    }

    void UpdateView()
    {
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Cell cell = wfcGrid.Grid[x, y];

                if (cell.IsContradiction)                       // contradiction?
                    cellViews[x, y].color = Color.red;
                else if (cell.IsCollapsed)                  // collapsed?
                    cellViews[x, y].color = Color.green;   // green
                else
                    cellViews[x, y].color = Color.gray;   // grey
            }
        }
    }

    void OnDrawGizmos()
    {
        if (wfcGrid == null) return;

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Cell cell = wfcGrid.Grid[x, y];
                Vector3 pos = new Vector3(x, y, 0);

                if (cell.IsContradiction)
                {
                    // Červená = Slepá ulička (0 možností)
                    Gizmos.color = Color.red;
                    Gizmos.DrawCube(pos, Vector3.one * 0.8f);
                }
                else if (cell.IsCollapsed)
                {
                    // Zelená = Hotové políčko + vykreslení čar podle toho, kam vede cesta
                    TileData tile = cell.PossibleTiles[0];
                    Gizmos.color = new Color(0.2f, 0.8f, 0.2f, 0.4f);
                    Gizmos.DrawCube(pos, Vector3.one * 0.9f);

                    Gizmos.color = Color.white;
                    if (tile.Sockets[0] == 1) Gizmos.DrawLine(pos, pos + Vector3.up * 0.5f);    // Sever
                    if (tile.Sockets[1] == 1) Gizmos.DrawLine(pos, pos + Vector3.right * 0.5f); // Východ
                    if (tile.Sockets[2] == 1) Gizmos.DrawLine(pos, pos + Vector3.down * 0.5f);  // Jih
                    if (tile.Sockets[3] == 1) Gizmos.DrawLine(pos, pos + Vector3.left * 0.5f);  // Západ
                }
                else
                {
                    // Šedá = Ještě nerozhodnuto (čím menší čtvereček, tím nižší entropie!)
                    Gizmos.color = Color.gray;
                    float scale = (float)cell.Entropy / tiles.Count;
                    Gizmos.DrawWireCube(pos, Vector3.one * (scale * 0.8f));
                }
            }
        }
    }
}
