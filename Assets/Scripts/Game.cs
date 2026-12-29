
using UnityEngine;

public class Game : MonoBehaviour
{
    public int width = 16;
    public int height = 16;
    public int mineCount = 32;

    private board board;
    private cell[,] state;
    public bool gameOver;

    private void OnValidate()
    {
        mineCount = Mathf.Clamp(mineCount, 0, width * height);
    }
    private void Awake()
    {
        board = GetComponentInChildren<board>();
    }

    private void Start()
    {
        NewGame();
    }

    public void NewGame()
    {
        state = new cell[width, height];
        gameOver = false;
  

        GenerateCells();
        GenerateMines();
        GenerateNumbers();

        Camera.main.transform.position = new Vector3(width/2f, height/2f, -1);

        board.Draw(state);
    }

    private void GenerateCells()
    {
        for(int i=0;i<width; i++)
        {
            for(int j=0;j<height;j++)
            {
                cell c = new cell();
                c.position = new Vector3Int(i, j, 0);
                c.type = cell.Type.Empty;
                state[i, j] = c;
            }
        }
    }

    public void GenerateMines()
    {
        for(int i=0;i<mineCount;i++)
        {
            int x = Random.Range(0, width);
            int y = Random.Range(0, height);

            while(state[x,y].type == cell.Type.Mine)
            {
                x = Random.Range(0, width);
                y = Random.Range(0, height);
            }

            state[x, y].type = cell.Type.Mine;
            //state[x, y].revealed = true;
        }
    }

    private void GenerateNumbers()
    {
        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                cell c = state[i, j];

                if (c.type == cell.Type.Mine)
                    continue;

                c.number = CountMines(i, j);

                if(c.number > 0)
                {
                    c.type = cell.Type.Number;
                }

                state[i, j] = c;
                //state[i, j].revealed = true;
            }
        }
    }

    private int CountMines(int cellX, int cellY)
    {
        int count = 0;

        int[] row = {-1,0,1};
        int[] col = { -1, 0, 1 };

        for(int i=0;i<3;i++)
        {
            for(int j=0;j<3;j++)
            {
                if (i == 1 && j == 1)
                    continue;

                int x = cellX + row[i];
                int y = cellY + col[j];

                
                if (GetCell(x,y).type == cell.Type.Mine)
                   count++;

            }
        }

        return count;
    }

    private void Update()
    {
        if(!gameOver)
        {
            if (Input.GetMouseButtonDown(1))
            {
                Flag();
            }
            else if (Input.GetMouseButtonDown(0))
            {
                Reveal();
            }
        }

        if (Input.GetKeyDown(KeyCode.R))
            NewGame();
    }

    private void Flag()
    {
        Vector3 worldPosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector3Int cellPosition = board.tilemap.WorldToCell(worldPosition);

        cell c = GetCell(cellPosition.x, cellPosition.y);

        if (c.type == cell.Type.Invalid || c.revealed)
            return;

        c.flagged = !c.flagged;
        state[cellPosition.x, cellPosition.y] = c;
        board.Draw(state);
    }

    private void Reveal()
    {
        Vector3 worldPosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector3Int cellPosition = board.tilemap.WorldToCell(worldPosition);

        cell c = GetCell(cellPosition.x, cellPosition.y);

        if (c.type == cell.Type.Invalid || c.revealed || c.flagged)
            return;

        switch(c.type)
        {
            case cell.Type.Mine:
                Explode(c);
                break;
            case cell.Type.Empty:
                Flood(c);
                CheckWinCondition();
                break;
            default:
                c.revealed = true;
                state[cellPosition.x, cellPosition.y] = c;
                CheckWinCondition();
                break;

        }


        
        board.Draw(state);
    }

    public void Flood(cell c)
    {
        if (c.revealed)
            return;
        if (c.type == cell.Type.Mine || c.type == cell.Type.Invalid)
            return;



        c.revealed = true;
        state[c.position.x, c.position.y] = c;

        if (c.type == cell.Type.Empty)
        {
            Flood(GetCell(c.position.x - 1, c.position.y));
            Flood(GetCell(c.position.x + 1, c.position.y ));
            Flood(GetCell(c.position.x , c.position.y - 1));
            Flood(GetCell(c.position.x , c.position.y + 1));
        }
            
    }

    private void Explode(cell c)
    {
        gameOver = true;

        c.revealed = true;
        c.exploded = true;
        state[c.position.x, c.position.y] = c;

        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                c = state[i, j];
                if(c.type == cell.Type.Mine)
                {
                    c.revealed = true;
                    state[i, j] = c;                 
                }
            }
        }
     }

    private void CheckWinCondition()
    {
        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                cell c = state[i, j];
                if (c.type != cell.Type.Mine && !c.revealed)
                {
                    return;
                }
            }
        }

        Debug.Log("You Won");
        gameOver = true;

        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                cell c = state[i, j];
                if (c.type == cell.Type.Mine)
                {
                    c.flagged = true;
                    state[i, j] = c;
                }
            }
        }
    }

    private cell GetCell(int x, int y)
    {
        if(IsValid(x,y))
        {
            return state[x, y];
        }
        else
        {
            return new cell();
        }
    }

    private bool IsValid(int x, int y)
    {
        if (x < 0 || x >= width || y < 0 || y >= height)
            return false;

        return true;
    }

 
}
