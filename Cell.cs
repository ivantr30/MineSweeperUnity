using System;
using UnityEngine;

public class Cell : MonoBehaviour
{
    public bool IsHidden { get; set; } = true;
    public bool IsMine { get; set; } = false;
    public bool IsFlagged { get; set; } = false;
    public Sprite HiddenSprite { get; set; }
    public event Action<Cell> CellRevealed;
    public int X { get; set; }
    public int Y { get; set; }
    public int MinesAround { get; set; }
    public bool OpenedByNeighbour { get; set; } = false;
    public void RevealCell()
    {
        CellRevealed?.Invoke(this);
    }
}
