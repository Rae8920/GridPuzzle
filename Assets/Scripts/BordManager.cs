using UnityEngine;

public class BoardManager : MonoBehaviour
{
    public GameObject cellPrefab;

    private int width = 10;
    private int height = 10;
    private Cell[,] cells;
    private int mineCount = 10;
    public static BoardManager Instance;

    private void Awake()
    {
        Instance = this;
    }
    public Cell GetCell(int x, int y)
    {
        if (x < 0 || x >= width ||
            y < 0 || y >= height)
            return null;

        return cells[x, y];
    }
    void Start()
    {
        cells = new Cell[width, height];

        GenerateBoard();

        PlaceMines();

        CountAdjacentMines();
    }
    void GenerateBoard()
    {
        float offsetX = (width - 1) / 2f;
        float offsetY = (height - 1) / 2f;

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                GameObject obj = Instantiate(
                    cellPrefab,
                    new Vector3(
                        x - offsetX,
                        y - offsetY,
                        0
                    ),
                    Quaternion.identity
                );

                if (obj.TryGetComponent<Cell>(out Cell cell))
                {
                    cell.X = x;
                    cell.Y = y;

                    cells[x, y] = cell;
                }
            }
        }
    }
    void PlaceMines()
    {
        int placed = 0;

        while (placed < mineCount)
        {
            int x = Random.Range(0, width);
            int y = Random.Range(0, height);

            if (!cells[x, y].IsMine)
            {
                cells[x, y].IsMine = true;
                placed++;
            }
        }
    }

    void CountAdjacentMines()
    {
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                if (cells[x, y].IsMine)
                    continue;

                int count = 0;

                for (int dy = -1; dy <= 1; dy++)
                {
                    for (int dx = -1; dx <= 1; dx++)
                    {
                        if (dx == 0 && dy == 0)
                            continue;

                        int nx = x + dx;
                        int ny = y + dy;

                        if (nx < 0 || nx >= width ||
                            ny < 0 || ny >= height)
                            continue;

                        if (cells[nx, ny].IsMine)
                            count++;
                    }
                }

                cells[x, y].MineCount = count;
            }
        }
    }
    public bool CheckWin()
    {
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                Cell cell = cells[x, y];

                if (!cell.IsMine &&
                    !cell.IsRevealed)
                {
                    return false;
                }
            }
        }

        return true;
    }
}