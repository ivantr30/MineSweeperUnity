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
        [SerializeField] private Button _fieldCell;
        [SerializeField] private GameObject _fieldContent;
        private Difficulty _difficulty;
        private bool _generated = false;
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
            int countOfCells = 0;
            GridLayoutGroup fieldGrouping = _fieldContent.GetComponent<GridLayoutGroup>();
            switch (_difficulty)
            {
                case Difficulty.easy:
                    SetCellsCount(ref countOfCells, fieldGrouping, 5, new Vector2(100, 100));
                    _fieldContent.GetComponent<ContentSizeFitter>().verticalFit =
                        ContentSizeFitter.FitMode.Unconstrained;
                    _fieldContent.GetComponent<RectTransform>().sizeDelta = new Vector2(500, 870);
                    break;
                case Difficulty.medium:
                    SetCellsCount(ref countOfCells, fieldGrouping, 8, new Vector2(75, 75));
                    _fieldContent.GetComponent<ContentSizeFitter>().verticalFit =
                        ContentSizeFitter.FitMode.Unconstrained;
                    _fieldContent.GetComponent<RectTransform>().sizeDelta = new Vector2(500, 870);
                    break;
                case Difficulty.hard:
                    SetCellsCount(ref countOfCells, fieldGrouping, 10, new Vector2(60, 60));
                    break;
                case Difficulty.none:
                    return;
                default:
                    SetCellsCount(ref countOfCells, fieldGrouping, 5, new Vector2(100,100));
                    break;
            }
            GenerateField(countOfCells);
            _generated = true;
        }
        private void SetCellsCount(ref int countOfCells, GridLayoutGroup fieldGrouping,
                                   int value, Vector2 cellSize)
        {
            countOfCells = value;
            fieldGrouping.constraintCount = value;
            fieldGrouping.cellSize = cellSize;
        }
        private void GenerateField(int countOfCells)
        {
            _cellsMap = new Button[countOfCells, countOfCells];
            for (int i = 0; i < countOfCells; i++)
            {
                for (int j = 0; j < countOfCells; j++)
                {
                    _cellsMap[i, j] = Instantiate(_fieldCell, _fieldContent.transform);
                }
            }
        }
        public void Exit()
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
    }
}
