using UnityEngine;
namespace Assets.Scripts
{
    public class MainMenuManager : MonoBehaviour
    {
        [SerializeField] private GameObject _mainMenuPanel;
        [SerializeField] private GameObject _playPanel;
        [SerializeField] private GameObject _difficultyChoosePanel;
        [SerializeField] private GameObject _settingsPanel;
        [SerializeField] private GameObject _statisticsPanel;
        public void PlayGame()
        {
            OpenPanel(_playPanel);
        }
        public void OpenDifficultyChooser()
        {
            OpenPanel(_difficultyChoosePanel);
        }
        public void OpenSettings()
        {
            OpenPanel(_settingsPanel);
        }
        public void OpenStatistics()
        {
            OpenPanel(_statisticsPanel);
        }
        public void ExitGame()
        {
            Application.Quit();
        }
        private void OpenPanel(GameObject panel)
        {
            BottomMenuManager.CurrentPanel = panel;
            IPanel iPanel = panel.GetComponent<IPanel>();
            iPanel.Open();
            if(iPanel.CanHide) _mainMenuPanel.SetActive(false);
        }
    }
}
