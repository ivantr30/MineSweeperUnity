using UnityEngine;
using UnityEngine.UI;
namespace Assets.Scripts
{
    public enum Difficulty
    {
        easy,
        medium,
        hard
    }
    public class FieldManager : MonoBehaviour
    {
        private Button[] _cellsMap;
        void Start()
        {

        }
        public void GenerateLevel(Difficulty difficulty)
        {
            // Придумать колво клеточек
            int countOfCellsFromDiff = 0;
            switch (difficulty)
            {
                case Difficulty.easy:
                    break;
                case Difficulty.medium:
                    break;
                case Difficulty.hard:
                    break;
                default:
                    break;
            }
            GenerateField(countOfCellsFromDiff);
        }
        private void GenerateField(int countOfCells)
        {

        }
    }
}
