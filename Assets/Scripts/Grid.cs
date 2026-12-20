using UnityEngine;

public class Grid : MonoBehaviour
{
    public GameObject tile;
    public float XSize = 0.75f;
    public float YSize = 0.49f;
    public int cols = 10;
    public int rows = 10;
    public GameObject[,] tiles;
    public bool[] cells;
    void OnValidate()
    {
        if (cells == null || cells.Length != rows * cols)
        {
            System.Array.Resize(ref cells, rows * cols);
            for (int i = 0; i < cells.Length; i++) { cells[i] = true; }
        }
    }
    void Start()
    {
        tiles = new GameObject[rows, cols];
        DrawGrid();
    }
    //-0.94x   .36f*j
    private void DrawGrid()
    {
        for(int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                if (cells[(rows - i -1) * cols + cols-j-1] == true)
                {
                    tiles[i, j] = Instantiate(tile, new Vector3(XSize * (i - j) - (0.94f - XSize) * j, YSize * (j + i) + (.36f - YSize) * j, 0) + transform.position, transform.rotation, gameObject.transform);
                }
            }
        }
    }
    void Update()
    {
        
    }
}
