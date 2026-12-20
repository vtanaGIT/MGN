using JetBrains.Annotations;
using System.Collections.Generic;
using System.Drawing;
using Unity.VectorGraphics;
using UnityEditor.Search;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI.Table;

public class Seed : MonoBehaviour
{
    public GameObject ground;
    public float XSize = 0.75f;
    public float YSize = 0.49f;
    public int size;
    private Camera mainCamera;
    private List<Collider2D> targetSlots = new List<Collider2D>();
    public GameObject targetSlot = null;
    void Start()
    {
        mainCamera = Camera.main;
        if (size!=3 || size != 1)
        {
            if (size - 3 < size - 1)
            {
                size =3;
            }
            else
            {
                size = 1;
            }
        }
        if(size == 1)
        {
            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                {

                    GameObject tile = Instantiate(ground, new Vector3(XSize * (i - j) - (0.94f - XSize) * j, YSize * (j + i) + (.36f - YSize) * j, 0) + transform.position, transform.rotation, gameObject.transform);
                    tile.GetComponent<SpriteRenderer>().color = new UnityEngine.Color(tile.GetComponent<SpriteRenderer>().color.r, tile.GetComponent<SpriteRenderer>().color.g, tile.GetComponent<SpriteRenderer>().color.b,0.5f);
                    tile.GetComponent<SpriteRenderer>().sortingOrder = -1;
                    tile.GetComponent<Collider2D>().enabled = false;
                }
            }
        }
        else
        {
            for (int i = -1; i < size-1; i++)
            {
                for (int j = -1; j < size-1; j++)
                {

                    GameObject tile = Instantiate(ground, new Vector3(XSize * (i - j) - (0.94f - XSize) * j, YSize * (j + i) + (.36f - YSize) * j, 0) + transform.position, transform.rotation, gameObject.transform);
                    tile.GetComponent<SpriteRenderer>().color = new UnityEngine.Color(tile.GetComponent<SpriteRenderer>().color.r, tile.GetComponent<SpriteRenderer>().color.g, tile.GetComponent<SpriteRenderer>().color.b, 0.5f);
                    tile.GetComponent<SpriteRenderer>().sortingOrder = -1;
                    tile.GetComponent<Collider2D>().enabled = false;
                }
            }
        }
        
    }
    void Update()
    {
        transform.position = GetMouseWorldPosition();
        if (Input.GetMouseButton(0))
        {   
            string err = "";
            GameObject[,] grounds = null;
            if (targetSlots != null)
            {
                float magn = 999999999f;
                foreach (var slot in targetSlots)
                {
                    float dist = Vector2.Distance(slot.transform.position, transform.position);
                    if (dist <= magn)
                    {
                        magn = dist;
                        targetSlot = slot.gameObject;
                    }
                }
                int foundRow = -1;
                int foundCol = -1;
                
                GameObject[,] tiles = targetSlot.GetComponent<Ground>().GetComponentInParent<Grid>().tiles;
                for (int row = 0; row < tiles.GetLength(0); row++)
                {
                    for (int col = 0; col < tiles.GetLength(1); col++)
                    {
                        if (tiles[row, col] == targetSlot)
                        {
                            foundRow = row;
                            foundCol = col;
                            break;
                        }
                    }

                    if (foundRow != -1) break;
                }
                
                if (size == 1 && targetSlot.GetComponent<Ground>().isOccupied == false)
                {
                    grounds = new GameObject[1, 1];
                    grounds[0,0] = targetSlot;
                }
                else if (size == 3)
                {
                    grounds = new GameObject[3,3];
                    if (!(foundRow <= 0 || foundRow >= tiles.GetLength(0)-1 || foundCol <= 0 || foundCol >= tiles.GetLength(1)-1))
                    {
                        for (int i = -1; i < 2; i++)
                        {
                            for (int j = -1; j < 2; j++)
                            {
                                if (tiles[i + foundRow, j + foundCol] == null)
                                {
                                    err = "net sosedei";
                                    break;
                                }
                                else
                                {
                                    if(tiles[i + foundRow, j + foundCol].GetComponent<Ground>().isOccupied == true)
                                    {
                                        err = "isOcc";
                                        break;
                                    }
                                    else
                                    {
                                        grounds[1+i, 1+j] = tiles[i + foundRow, j + foundCol];
                                    }
                                    
                                }
                                
                            }
                            if (err != "") { break; }
                        }
                    }
                    else { err = "nekuda postavit"+foundRow+"  "+foundRow; }

                }
                else { err = "TUT"; }
            }
            else { err = "navedi na ground"; }
            if (err == "" && grounds != null)
            {
                ChangeGound(grounds,ground);
            }
            else
            {
                Debug.LogError(err);
            }
            
        }
    }
    void ChangeGound(GameObject[,] grs,GameObject pr)
    {
        foreach (var g in grs)
        {
            g.name = pr.name;
            g.transform.localScale = pr.transform.localScale;
            g.GetComponent<SpriteRenderer>().sprite = pr.GetComponent<SpriteRenderer>().sprite;
            g.GetComponent<SpriteRenderer>().color = pr.GetComponent<SpriteRenderer>().color;
            g.GetComponent<SpriteRenderer>().sortingOrder = pr.GetComponent<SpriteRenderer>().sortingOrder;
            g.GetComponent<Ground>().type = pr.GetComponent<Ground>().type;

        }
        //Destroy(this.gameObject);
    }
    private Vector3 GetMouseWorldPosition()
    {
        Vector3 mousePos = Input.mousePosition;
        mousePos.z = -mainCamera.transform.position.z;
        Vector3 worldPos = mainCamera.ScreenToWorldPoint(mousePos);
        worldPos.z = transform.position.z;
        return worldPos;
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Slot"))
        {
            targetSlots.Add(other);
            //Debug.Log("+1")
        }
    }
    private void OnTriggerExit2D(Collider2D other)
    {
        foreach (var slot in targetSlots)
        {
            if (slot == other)
            {
                targetSlots.Remove(slot);
                break;
            }
        }
    }
}
