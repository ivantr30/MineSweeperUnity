using UnityEngine;
using UnityEngine.EventSystems;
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
                    break;
                case Difficulty.medium:
                    SetCellsCount(ref _gridSize, fieldGrouping, 8, new Vector2(75, 75));
                    _minesCount = 10; 
                    SetupRect(500, 870);
                    break;
                case Difficulty.hard:
                    SetCellsCount(ref _gridSize, fieldGrouping, 10, new Vector2(60, 60));
                    _minesCount = 18; 
                    break;
                case Difficulty.none:
                    return;
            }

            SpawnMines(_gridSize, _minesCount);

            GenerateField(_gridSize);

            _generated = true;
            _fieldContent.transform.position = new Vector2(0, _fieldContent.transform.position.y);
        }
        private void SetCellsCount(ref int countOfCells, GridLayoutGroup fieldGrouping,
                                   int value, Vector2 cellSize)
        {
            countOfCells = value;
            fieldGrouping.constraintCount = value;
            fieldGrouping.cellSize = cellSize;
        }
        private void SpawnMines(int gridSize, int totalMines)
        {
            _gridData = new int[gridSize, gridSize];

            int placedMines = 0;

            while (placedMines < totalMines)
            {
                int x = Random.Range(0, gridSize);
                int y = Random.Range(0, gridSize);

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

        private void GenerateField(int countOfCells)
        {
            _cellsOpened = 0;
            _cellsMap = new Button[countOfCells, countOfCells];
            for (int i = 0; i < countOfCells; i++)
            {
                for (int j = 0; j < countOfCells; j++)
                {
                    Button newBtn = Instantiate(_fieldCell, _fieldContent.transform);
                    _cellsMap[i, j] = newBtn;

                    _cellsMap[i, j].GetComponent<Cell>().CellRevealed += OnCellRevealed;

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
        }
        private void OnCellRevealed(Cell cell)
        {
            if(_clickType == "flag")
            {
                if(cell.GetComponent<Image>().sprite == _flag)
                {
                    cell.GetComponent<Image>().sprite = _baseCellSprite;
                    if (cell.IsMine) _cellsOpened--;
                }
                else
                {
                    cell.GetComponent<Image>().sprite = _flag;
                    if (cell.IsMine) _cellsOpened++;
                }
                PlayerPrefs.SetInt("flagsPlaced", PlayerPrefs.GetInt("flagsPlaced") + 1);
            }
            else
            {
                cell.GetComponent<Image>().sprite = cell.HiddenSprite;
                if (cell.IsMine) Defeat();
                else
                {
                    PlayerPrefs.SetInt("cellsOpenedSuccesfully", 
                        PlayerPrefs.GetInt("cellsOpenedSuccesfully") + 1);

                    cell.GetComponent<Button>().interactable = false;

                    _cellsOpened++;
                    if (_cellsOpened >= _cellsMap.Length) Win();
                }
            }
            PlayerPrefs.SetInt("cellsOpenedTotal", PlayerPrefs.GetInt("cellsOpenendTotal") + 1);
            PlayerPrefs.Save();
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
            _generated = false;
            _resultText.gameObject.SetActive(false);
        }
        public void ResetField()
        {
            DestroyField();
            SpawnMines(_gridSize, _minesCount);

            GenerateField(_gridSize);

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
