using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
namespace Assets.Scripts
{
    public enum Difficulty
    {
        none,
        easy,
        medium,
        hard
    }
    public class FieldManager : MonoBehaviour
    {
        private Button[,] _cellsMap;
        private int[,] _gridData;
        [SerializeField] private Button _fieldCell;
        [SerializeField] private GameObject _fieldContent;

        [SerializeField] private Sprite _baseCellSprite;
        [SerializeField] private Sprite _zeroMinesAroundSprite;
        [SerializeField] private Sprite _oneMineAroundSprite;
        [SerializeField] private Sprite _twoMinesAroundSprite;
        [SerializeField] private Sprite _threeMinesAroundSprite;
        [SerializeField] private Sprite _fourMinesAroundSprite;
        [SerializeField] private Sprite _fiveMinesAroundSprite;
        [SerializeField] private Sprite _sixMinesAroundSprite;
        [SerializeField] private Sprite _sevenMinesAroundSprite;
        [SerializeField] private Sprite _eightMinesAroundSprite;
        [SerializeField] private Sprite _mine;
        [SerializeField] private Sprite _flag;
        [SerializeField] private Sprite _flagClickTypeSprite;
        [SerializeField] private Sprite _SimpleClickTypeSprite;

        [SerializeField] private GameObject _soundClickingManager;

        [SerializeField] private Text _resultText;

        private Difficulty _difficulty;

        private bool _generated = false;

        private int _gridSize;
        private int _minesCount;
        private int _cellsOpened;

        private string _clickType = "showel";
        public void SetEasy()
        {
            _difficulty = Difficulty.easy;
        }
        public void SetMedium()
        {
            _difficulty = Difficulty.medium;
        }
        public void SetHard()
        {
            _difficulty = Difficulty.hard;
        }
        public void SetNoneDiff()
        {
            _difficulty = Difficulty.none;
        }
        public void GenerateLevel()
        {
            if (_generated) return;

            GridLayoutGroup fieldGrouping = _fieldContent.GetComponent<GridLayoutGroup>();

            switch (_difficulty)
            {
                case Difficulty.easy:
                    SetCellsCount(ref _gridSize, fieldGrouping, 5, new Vector2(100, 100));
                    _minesCount = 4;
                    SetupRect(500, 870);
                    _resultText.fontSize = 55;
                    _resultText.alignment = TextAnchor.MiddleCenter;
                    break;
                case Difficulty.medium:
                    SetCellsCount(ref _gridSize, fieldGrouping, 8, new Vector2(75, 75));
                    _minesCount = 10; 
                    SetupRect(500, 870);
                    _resultText.fontSize = 45;
                    _resultText.alignment = TextAnchor.UpperCenter;
                    break;
                case Difficulty.hard:
                    SetCellsCount(ref _gridSize, fieldGrouping, 10, new Vector2(60, 60));
                    _minesCount = 18;
                    _resultText.fontSize = 45;
                    _resultText.alignment = TextAnchor.UpperCenter;
                    break;
                case Difficulty.none:
                    return;
            }

            GenerateButtons(_gridSize);

            _fieldContent.transform.position = new Vector2(0, _fieldContent.transform.position.y);
        }
        private void SetCellsCount(ref int countOfCells, GridLayoutGroup fieldGrouping,
                                   int value, Vector2 cellSize)
        {
            countOfCells = value;
            fieldGrouping.constraintCount = value;
            fieldGrouping.cellSize = cellSize;
        }
        private void SpawnMines(int gridSize, int totalMines, int cellTouchedX, int cellTouchedY)
        {
            _gridData = new int[gridSize, gridSize];

            int placedMines = 0;

            while (placedMines < totalMines)
            {
                int x = Random.Range(0, gridSize);
                int y = Random.Range(0, gridSize);

                if (x == cellTouchedX || x == cellTouchedX - 1 || x == cellTouchedX + 1) continue;
                if (y == cellTouchedY || y == cellTouchedY - 1 || y == cellTouchedY + 1) continue;
                if (_gridData[x, y] != -1)
                {
                    _gridData[x, y] = -1; 
                    placedMines++;
                }
            }
        }

        private void SetupRect(float x, float y)
        {
            _fieldContent.GetComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.Unconstrained;
            _fieldContent.GetComponent<RectTransform>().sizeDelta = new Vector2(x, y);
        }
        private void GenerateButtons(int countOfCells)
        {
            _cellsOpened = 0;
            _cellsMap = new Button[countOfCells, countOfCells];
            for (int i = 0; i < countOfCells; i++)
            {
                for (int j = 0; j < countOfCells; j++)
                {
                    Button newBtn = Instantiate(_fieldCell, _fieldContent.transform);
                    _cellsMap[i, j] = newBtn;
                    _cellsMap[i, j].onClick
                        .AddListener(() => _soundClickingManager.GetComponent<ClickWithSound>()
                        .MakeSound(newBtn));

                    _cellsMap[i, j].GetComponent<Cell>().X = i;
                    _cellsMap[i, j].GetComponent<Cell>().Y = j;
                    _cellsMap[i, j].GetComponent<Cell>().CellRevealed += OnCellRevealed;
                }
            }
        }
        private void GenerateField(int countOfCells, int cellTouchedX, int cellTouchedY)
        {
            SpawnMines(countOfCells, _minesCount, cellTouchedX, cellTouchedY);
            for (int i = 0; i < countOfCells; i++)
            {
                for (int j = 0; j < countOfCells; j++)
                {
                    if (_gridData[i, j] == -1)
                    {
                        _cellsMap[i, j].GetComponent<Cell>().IsMine = true;
                        _cellsMap[i, j].GetComponent<Cell>().HiddenSprite = _mine;
                        continue;
                    }

                    int minesAroundCell = 0;
                    for (int x = i - 1; x <= i + 1; x++)
                    {
                        for (int y = j - 1; y <= j + 1; y++)
                        {
                            if (x >= 0 && x < countOfCells && y >= 0 && y < countOfCells)
                            {
                                if (_gridData[x, y] == -1)
                                {
                                    minesAroundCell++;
                                }
                            }
                        }
                    }
                    _cellsMap[i,j].GetComponent<Cell>().MinesAround = minesAroundCell;
                    switch (minesAroundCell)
                    {
                        case 0:
                            _cellsMap[i, j].GetComponent<Cell>().HiddenSprite = _zeroMinesAroundSprite;
                            break;
                        case 1:
                            _cellsMap[i, j].GetComponent<Cell>().HiddenSprite = _oneMineAroundSprite;
                            break;
                        case 2:
                            _cellsMap[i, j].GetComponent<Cell>().HiddenSprite = _twoMinesAroundSprite;
                            break;
                        case 3:
                            _cellsMap[i, j].GetComponent<Cell>().HiddenSprite = _threeMinesAroundSprite;
                            break;
                        case 4:
                            _cellsMap[i, j].GetComponent<Cell>().HiddenSprite = _fourMinesAroundSprite;
                            break;
                        case 5:
                            _cellsMap[i, j].GetComponent<Cell>().HiddenSprite = _fiveMinesAroundSprite;
                            break;
                        case 6:
                            _cellsMap[i, j].GetComponent<Cell>().HiddenSprite = _sixMinesAroundSprite;
                            break;
                        case 7:
                            _cellsMap[i, j].GetComponent<Cell>().HiddenSprite = _sevenMinesAroundSprite;
                            break;
                        case 8:
                            _cellsMap[i, j].GetComponent<Cell>().HiddenSprite = _eightMinesAroundSprite;
                            break;
                    }
                }
            }
            _generated = true;
        }
        private void OnCellRevealed(Cell cell)
        {
            bool wasGenerated = false;
            if (!_generated && _clickType != "flag")
            {
                GenerateField(_gridSize, cellTouchedX: cell.X, cellTouchedY: cell.Y);
                wasGenerated = true;
            }
            if (!cell.IsHidden && !cell.IsFlagged)
            {
                OpenNeighbours(cell);
                cell.OpenedByNeighbour = false;
            }
            else
            {
                if (_clickType == "flag" && !cell.OpenedByNeighbour)
                {
                    if (cell.IsFlagged)
                    {
                        cell.GetComponent<Image>().sprite = _baseCellSprite;
                        cell.IsFlagged = false;
                        PlayerPrefs.SetInt("flagsPlaced", PlayerPrefs.GetInt("flagsPlaced") - 1);
                        _cellsOpened--;
                    }
                    else if (!cell.IsFlagged)
                    {
                        cell.GetComponent<Image>().sprite = _flag;
                        PlayerPrefs.SetInt("flagsPlaced", PlayerPrefs.GetInt("flagsPlaced") + 1);
                        cell.IsFlagged = true;
                        _cellsOpened++;
                        if (_cellsOpened >= _cellsMap.Length) Win();
                    }
                }
                else
                {
                    if (cell.IsFlagged) return;
                    cell.GetComponent<Image>().sprite = cell.HiddenSprite;
                    if (cell.IsMine) Defeat();
                    else
                    {
                        PlayerPrefs.SetInt("cellsOpenedSuccesfully",
                            PlayerPrefs.GetInt("cellsOpenedSuccesfully") + 1);

                        _cellsOpened++;
                        if (_cellsOpened >= _cellsMap.Length) Win();
                    }
                    cell.IsHidden = false;
                }
                PlayerPrefs.SetInt("cellsOpenedTotal", PlayerPrefs.GetInt("cellsOpenedTotal") + 1);
                PlayerPrefs.Save();
            }
            if (cell.OpenedByNeighbour || wasGenerated)
            {
                OpenNeighbours(cell);
                cell.OpenedByNeighbour = false;
            }
        }

        private void OpenNeighbours(Cell cell)
        {
            int flagsPlacedAround = 0;
            List<Cell> cellsAround = new();
            for (int x = 0; x < 3; x++)
            {
                for (int y = 0; y < 3; y++)
                {
                    int nextX = cell.X - 1 + x;
                    int nextY = cell.Y - 1 + y;
                    if (cell.X == nextX && cell.Y == nextY) continue;
                    if (nextX >= 0 && nextX < _cellsMap.GetLength(0) && nextY >= 0 && nextY < _cellsMap.GetLength(1))
                    {
                        if (_cellsMap[nextX, nextY].GetComponent<Cell>().IsHidden)
                        {
                            if (_cellsMap[nextX, nextY].GetComponent<Cell>().IsFlagged)
                            {
                                flagsPlacedAround++;
                                if (flagsPlacedAround > cell.MinesAround)
                                {
                                    cellsAround = null;
                                    return;
                                }
                            }
                            cellsAround.Add(_cellsMap[nextX, nextY].GetComponent<Cell>());
                        }
                    }
                }
            }
            if (flagsPlacedAround != cell.GetComponent<Cell>().MinesAround) return;
            for (int i = 0; i < cellsAround.Count; i++)
            {
                cellsAround[i].OpenedByNeighbour = true;
                cellsAround[i].RevealCell();
            }
        }

        public void Defeat()
        {
            for (int i = 0; i < _cellsMap.GetLength(0); i++)
            {
                for (int j = 0; j < _cellsMap.GetLength(1); j++)
                {
                    _cellsMap[i, j].GetComponent<Button>().interactable = false;
                }
            }
            _resultText.text = "You lost, you will win next time";
            _resultText.gameObject.SetActive(true);
            PlayerPrefs.SetInt("defeats", PlayerPrefs.GetInt("defeats") + 1);
            PlayerPrefs.Save();
        }
        public void Win()
        {
            for (int i = 0; i < _cellsMap.GetLength(0); i++)
            {
                for (int j = 0; j < _cellsMap.GetLength(1); j++)
                {
                    _cellsMap[i, j].GetComponent<Button>().interactable = false;
                }
            }
            _resultText.text = "You won, i admire you";
            _resultText.gameObject.SetActive(true);
            PlayerPrefs.SetInt("wins", PlayerPrefs.GetInt("wins") + 1);
            PlayerPrefs.Save();
        }
        public void Exit()
        {
            DestroyField();
            _resultText.gameObject.SetActive(false);
        }
        public void ResetField()
        {
            DestroyField();
            GenerateButtons(_gridSize);

            _fieldContent.transform.position = new Vector2(0, _fieldContent.transform.position.y);
            _resultText.gameObject.SetActive(false);
        }
        private void DestroyField()
        {
            for (int i = 0; i < _cellsMap.GetLength(0); i++)
            {
                for (int j = 0; j < _cellsMap.GetLength(1); j++)
                {
                    Destroy(_cellsMap[i, j].gameObject);
                }
            }
            _generated = false;
        }
        public void SwitchClickType(Button invoker)
        {
            _clickType = _clickType == "showel" ? "flag" : "showel";
            invoker.GetComponent<Image>().sprite =
                invoker.GetComponent<Image>().sprite == _SimpleClickTypeSprite ? _flagClickTypeSprite :
                _SimpleClickTypeSprite;
        }
    }
}
