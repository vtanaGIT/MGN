using UnityEngine;

public class Ground : MonoBehaviour
{
    public Drag2D occupant;                    // кто стоит на клетке
    public bool isOccupied => occupant != null; // Seed.cs продолжает работать
    public string type;
}
