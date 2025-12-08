using System;
using UnityEngine;
using UnityEngine.UI;

public class Cell : MonoBehaviour
{
    public bool IsHidden { get; set; } = true;
    public bool IsMine { get; set; } = false;
    public Sprite HiddenSprite { get; set; }
    public event Action<Cell> CellRevealed;
    public void RevealCell()
    {
        CellRevealed?.Invoke(this);
    }
}
