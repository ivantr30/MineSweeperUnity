using System.Threading;
using UnityEngine;

namespace Assets.Scripts
{
    public class BottomMenuManager : MonoBehaviour
    {
        [SerializeField] private GameObject _mainMenuPanel;
        public static GameObject CurrentPanel { get; set; }
        public void ReturnToMenu()
        {
            _mainMenuPanel.SetActive(true);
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
