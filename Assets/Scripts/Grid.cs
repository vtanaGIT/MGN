using UnityEngine;

public class Grid : MonoBehaviour
{
    public GameObject tile;
    public float XSize = 0.75f;
    public float YSize = 0.49f;
    public int cols = 10;
    public int rows = 10;
    public GameObject[,] tiles;
    void Start()
    {
        tiles = new GameObject[2*rows, 2 * cols];
        DrawGrid();
    }
    //-0.94x   .36f*j
    private void DrawGrid()
    {
        for(int i = -rows; i < rows; i++)
        {
            for (int j = -cols; j < cols; j++)
            {
                
                tiles[rows+i,cols+ j] = Instantiate(tile, new Vector3(XSize * (i - j) - (0.94f-XSize)*j, YSize*(j+i)+ (.36f-YSize) * j, 0), Quaternion.identity, gameObject.transform);
            }
        }
    }
    void Update()
    {
        
    }
}
