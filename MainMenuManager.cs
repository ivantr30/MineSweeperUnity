using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI;
namespace Assets.Scripts
{
    public class MainMenuManager : MonoBehaviour
    {
        [SerializeField] private GameObject _mainMenuPanel;
        [SerializeField] private GameObject _playPanel;
        [SerializeField] private GameObject _difficultyChoosePanel;
        [SerializeField] private GameObject _settingsPanel;
        [SerializeField] private GameObject _statisticsPanel;
        [SerializeField] private GameObject _gameCanvas;

        private Stack<GameObject> _previousPanels;

        private static GameObject CurrentPanel { get; set; }

        private void Start()
        {
            _previousPanels = new Stack<GameObject>();
        }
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
            if (CurrentPanel != null) _previousPanels.Push(CurrentPanel);
            CurrentPanel = panel;
            IPanel iPanel = panel.GetComponent<IPanel>();
            iPanel.Open();
            iPanel.Opened += OnPanelOpened;
        }
        public void OnPanelOpened()
        {
            _mainMenuPanel.SetActive(false);
            CurrentPanel.GetComponent<IPanel>().Opened -= OnPanelOpened;
        }
        public void ReturnToMenu()
        {
            _mainMenuPanel.SetActive(true);
            HideCurrentPanel();
            for (int i = 0; i < _previousPanels.Count; i++)
            {
                GameObject panel = _previousPanels.Pop();
                panel.GetComponent<IPanel>().Deactivate();
                panel.SetActive(false);
            }
            CurrentPanel = null;
            _previousPanels.Clear();
        }
        public void Return()
        {
            if (_previousPanels.Count == 0)
            {
                ReturnToMenu();
                return;
            }
            IPanel iPanel = _previousPanels.Peek().GetComponent<IPanel>();
            iPanel.Open();
            iPanel.Opened += OnPanelOpened;
            HideCurrentPanel();
            CurrentPanel = _previousPanels.Pop();
        }
        private void HideCurrentPanel()
        {
            try
            {
                CurrentPanel.GetComponent<IPanel>().Hide();
            }
            catch
            {
                CurrentPanel.SetActive(false);
            }
        }
    }
}
