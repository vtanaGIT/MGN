using UnityEngine;

// Яйцо: хранит элементы, унаследованные от родителей в питомнике.
// Что яйцо делает дальше, будет описано отдельно.
public class Egg : MonoBehaviour
{
    public string[] elements = new string[0];

    public bool IsEmpty => elements == null || elements.Length == 0;
}
