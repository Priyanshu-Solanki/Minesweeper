 
using UnityEngine;
using UnityEngine.Tilemaps;

public class board : MonoBehaviour
{
    public Tilemap tilemap { get; private set; }

    public Tile tileUnknown;
    public Tile tileEmpty;
    public Tile tileFlag;
    public Tile tileMine;
    public Tile tileExploded;
    public Tile tileNum1;
    public Tile tileNum2;
    public Tile tileNum3;
    public Tile tileNum4;
    public Tile tileNum5;
    public Tile tileNum6;
    public Tile tileNum7;
    public Tile tileNum8;

    private void Awake()
    {
        tilemap = GetComponent<Tilemap>();
    }

    public void Draw(cell[,] state)
    {
        int width = state.GetLength(0);
        int height = state.GetLength(1);

        for(int i=0;i<width;i++)
        {
            for(int j = 0;j<height;j++)
            {
                cell c = state[i, j];
                tilemap.SetTile(c.position, GetTile(c));
            }
        }
    }

    private Tile GetTile(cell c)
    {
        if(c.revealed)
        {
            return GetRevealedTile(c);
        }
        else if(c.flagged)
        {
            return tileFlag;
        }
        else
        {
            return tileUnknown;
        }
    }

    private Tile GetRevealedTile(cell c)
    {
        switch(c.type)
        {
            case cell.Type.Empty: return tileEmpty;
            case cell.Type.Mine: return c.exploded ? tileExploded : tileMine;
            case cell.Type.Number: return GetNumberTile(c);
            default: return null;
        }
    }

    private Tile GetNumberTile(cell c)
    {
        switch(c.number)
        {
            case 1: return tileNum1;
            case 2: return tileNum2;
            case 3: return tileNum3;
            case 4: return tileNum4;
            case 5: return tileNum5;
            case 6: return tileNum6;
            case 7: return tileNum7;
            case 8: return tileNum8;
            default: return null;
        }
    }
}
