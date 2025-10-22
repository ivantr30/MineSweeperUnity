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
        void Start()
        {

        }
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
            int countOfCells = 0;
            GridLayoutGroup fieldGrouping = _fieldContent.GetComponent<GridLayoutGroup>();
            switch (_difficulty)
            {
                case Difficulty.easy:
                    fieldGrouping.childAlignment = TextAnchor.MiddleCenter;
                    SetCellsCount(ref countOfCells, fieldGrouping, 10, new Vector2(100, 100));
                    break;
                case Difficulty.medium:
                    fieldGrouping.childAlignment = TextAnchor.UpperLeft;
                    SetCellsCount(ref countOfCells, fieldGrouping, 30, new Vector2(75, 75));
                    break;
                case Difficulty.hard:
                    fieldGrouping.childAlignment = TextAnchor.UpperLeft;
                    SetCellsCount(ref countOfCells, fieldGrouping, 50, new Vector2(60, 60));
                    break;
                case Difficulty.none:
                    return;
                default:
                    fieldGrouping.childAlignment = TextAnchor.MiddleCenter;
                    SetCellsCount(ref countOfCells, fieldGrouping, 10, new Vector2(100,100));
                    break;
            }
            GenerateField(countOfCells);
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
        }
    }
}
