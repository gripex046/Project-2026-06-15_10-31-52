using UnityEngine;
using UnityEngine.UI;

public class PuzzleManager : MonoBehaviour
{
    [SerializeField] Text countText;
    [SerializeField] GameObject winPanel;
    public Tile tilePrefab;

    [SerializeField] int gridSize = 4;

    public float cellSize = 100f;
    public float cellSpacing = 5f;

    private Tile[,] board;
    private int emptyX;
    private int emptyY;

    private int clicks = 0;

    private bool suppressWin = true;
    private bool suppressCounting = false;

    void Start()
    {
        if (gridSize < 2) gridSize = 2;
        board = new Tile[gridSize, gridSize];

        suppressWin = true;
        suppressCounting = true;
        GenerateBoard();
        Shuffle(200);
        suppressCounting = false;
        suppressWin = false;
        if (countText != null) countText.text = clicks.ToString();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.UpArrow)) EmptyMove(0, -1);
        if (Input.GetKeyDown(KeyCode.DownArrow)) EmptyMove(0, 1);
        if (Input.GetKeyDown(KeyCode.LeftArrow)) EmptyMove(-1, 0);
        if (Input.GetKeyDown(KeyCode.RightArrow)) EmptyMove(1, 0);
    }

    private void GenerateBoard()
    {
        int number = 1;
        Transform parent = transform; // все плитки будут детьми этого объекта

        for (int y = 0; y < gridSize; y++)
        {
            for (int x = 0; x < gridSize; x++)
            {
                if (x == gridSize - 1 && y == gridSize - 1)
                {
                    emptyX = x;
                    emptyY = y;
                    continue;
                }

                // инстанцируем как дочерний элемент текущего объекта
                Tile tile = Instantiate(tilePrefab, parent, false);

                // если UI-префаб — установим размер
                var rect = tile.GetComponent<RectTransform>();
                if (rect != null)
                {
                    rect.localScale = Vector3.one;
                    rect.sizeDelta = new Vector2(cellSize, cellSize);
                }
                else
                {
                    float scale = cellSize / 100f;
                    tile.transform.localScale = new Vector3(scale, scale, tile.transform.localScale.z);
                }

                tile.SetNumber(number);
                board[x, y] = tile;
                number++;
            }
        }

        UpdateVisuals();
    }

    private void EmptyMove(int dx, int dy)
    {
        int targetX = emptyX + dx;
        int targetY = emptyY + dy;

        if (targetX < 0 || targetX >= gridSize) return;
        if (targetY < 0 || targetY >= gridSize) return;

        board[emptyX, emptyY] = board[targetX, targetY];
        board[targetX, targetY] = null;

        emptyX = targetX;
        emptyY = targetY;

        UpdateVisuals();

        if (!suppressCounting)
        {
            clicks++;
            if (countText != null) countText.text = clicks.ToString();
        }
    }

    private void UpdateVisuals()
    {
        float startX = -((gridSize - 1) * (cellSize + cellSpacing)) / 2f;
        float startY = ((gridSize - 1) * (cellSize + cellSpacing)) / 2f;

        for (int y = 0; y < gridSize; y++)
        {
            for (int x = 0; x < gridSize; x++)
            {
                var tile = board[x, y];
                if (tile == null) continue;

                RectTransform rect = tile.GetComponent<RectTransform>();
                Vector2 pos = new Vector2(startX + x * (cellSize + cellSpacing), startY - y * (cellSize + cellSpacing));

                if (rect != null)
                {
                    // если PuzzleManager находится под Canvas — rect.anchoredPosition будет работать корректно
                    rect.anchoredPosition = pos;
                }
                else
                {
                    var tr = tile.transform;
                    tr.localPosition = new Vector3(pos.x, pos.y, tr.localPosition.z);
                }
            }
        }

        if (!suppressWin && IsSolved())
        {
            Win();
        }
    }

    private void Shuffle(int moves)
    {
        suppressCounting = true;

        Vector2Int[] dirs =
        {
            new Vector2Int(0, -1),
            new Vector2Int(0, 1),
            new Vector2Int(-1, 0),
            new Vector2Int(1, 0),
        };

        for (int i = 0; i < moves; i++)
        {
            var valid = new System.Collections.Generic.List<Vector2Int>();
            foreach (var d in dirs)
            {
                int tx = emptyX + d.x;
                int ty = emptyY + d.y;
                if (tx >= 0 && tx < gridSize && ty >= 0 && ty < gridSize) valid.Add(d);
            }

            if (valid.Count == 0) break;
            Vector2Int dir = valid[Random.Range(0, valid.Count)];
            EmptyMove(dir.x, dir.y);
        }

        if (countText != null) countText.text = clicks.ToString();

        suppressCounting = false;
    }

    private bool IsSolved()
    {
        for (int y = 0; y < gridSize; y++)
        {
            for (int x = 0; x < gridSize; x++)
            {
                if (x == gridSize - 1 && y == gridSize - 1)
                {
                    if (board[x, y] != null) return false;
                }
                else
                {
                    if (board[x, y] == null) return false;
                    int expectedNumber = y * gridSize + x + 1;
                    if (board[x, y].Number != expectedNumber) return false;
                }
            }
        }

        return true;
    }

    private void Win()
    {
        Debug.Log("You win!");

        for (int y = 0; y < gridSize; y++)
        {
            for (int x = 0; x < gridSize; x++)
            {
                if (board[x, y] != null)
                {
                    board[x, y].gameObject.SetActive(false);
                }
            }
        }

        if (winPanel != null) winPanel.SetActive(true);
    }
}