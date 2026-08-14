using UnityEngine;
using TMPro;

public class Cell : MonoBehaviour
{
    public int X;
    public int Y;

    public bool IsMine;
    public bool IsRevealed;
    public int MineCount;
    public TextMeshProUGUI NumberText;

    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void OnMouseDown()
    {
        Reveal();
    }

    public void Reveal()
    {
        if (IsRevealed)
            return;

        IsRevealed = true;

        if (IsMine)
        {
            spriteRenderer.color = Color.red;

            Debug.Log("GAME OVER");

            return;
        }

        spriteRenderer.color = Color.gray;

        if (MineCount > 0)
        {
            Debug.Log(MineCount);
        }

        if (MineCount == 0)
        {
            OpenNeighbors();
        }

        if (BoardManager.Instance.CheckWin())
        {
            Debug.Log("YOU WIN");
        }
    }
    private void OpenNeighbors()
    {
        for (int dy = -1; dy <= 1; dy++)
        {
            for (int dx = -1; dx <= 1; dx++)
            {
                if (dx == 0 && dy == 0)
                    continue;

                Cell neighbor =
                    BoardManager.Instance.GetCell(
                        X + dx,
                        Y + dy
                    );

                if (neighbor == null)
                    continue;

                if (!neighbor.IsMine &&
                    !neighbor.IsRevealed)
                {
                    neighbor.Reveal();
                }
            }
        }
    }
}   