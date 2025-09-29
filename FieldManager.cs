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
        private Button[] _cellsMap;
        [SerializeField] private GameObject _fieldCell;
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
            switch (_difficulty)
            {
                case Difficulty.easy:
                    countOfCells = 30;
                    break;
                case Difficulty.medium:
                    countOfCells = 60;
                    break;
                case Difficulty.hard:
                    countOfCells = 100;
                    break;
                case Difficulty.none:
                    return;
                default:
                    countOfCells = 30;
                    break;
            }
            GenerateField(countOfCells);
        }
        private void GenerateField(int countOfCells)
        {
            for (int i = 0; i < countOfCells; i++)
            {
                for (int j = 0; j < countOfCells; j++)
                {
                    GameObject fieldCell = Instantiate(_fieldCell, _fieldContent.transform);
                }
            }
        }
    }
}
