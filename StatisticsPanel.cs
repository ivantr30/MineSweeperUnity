using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
namespace Assets.Scripts
{
    [RequireComponent (typeof (Animator))]
    public class StatisticsPanel : MonoBehaviour, IPanel
    {
        private string _closeAnimName = "StatisticsPanelCloseAnimation";
        private float _closeAnimDuration = 0.9f;
        private string _openAnimName = "StatisticsPanelOpenAnimation";
        private float _openAnimDuration = 0.9f;

        [SerializeField] private GameObject _bottomMenu;
        [SerializeField] private Text _cellsOpenedTotal;
        [SerializeField] private Text _cellsOpenedSuccesfully;
        [SerializeField] private Text _flagsPlaced;
        [SerializeField] private Text _wins;
        [SerializeField] private Text _defeats;

        public event Action Opened;

        public bool CanHide { get; private set; }
        public void Open()
        {
            gameObject.SetActive(true);
            _cellsOpenedSuccesfully.text = PlayerPrefs.GetInt("cellsOpenedSuccesfully").ToString();
            _cellsOpenedTotal.text = PlayerPrefs.GetInt("cellsOpenedTotal").ToString();
            _flagsPlaced.text = PlayerPrefs.GetInt("flagsPlaced").ToString();
            _wins.text = PlayerPrefs.GetInt("wins").ToString();
            _defeats.text = PlayerPrefs.GetInt("defeats").ToString();
            StartCoroutine(PanelOpenAnim());
        }
        private IEnumerator PanelOpenAnim()
        {
            if (CanHide) yield break;
            GetComponent<Animator>().Play(_openAnimName);

            yield return new WaitForSeconds(_openAnimDuration);

            CanHide = true;
            Opened?.Invoke();
            ActivateBottomMenu();
        }
        public void Hide()
        {
            StartCoroutine(PanelCloseAnim());
        }
        private IEnumerator PanelCloseAnim()
        {
            if (!CanHide) yield break;
            DeactivateBottomMenu();
            GetComponent<Animator>().Play(_closeAnimName);

            yield return new WaitForSeconds(_closeAnimDuration);

            gameObject?.SetActive(false);
            CanHide = false;
        }
        public void ActivateBottomMenu()
        {
            for (int i = 0; i < _bottomMenu.GetComponentsInChildren<Button>().Length; i++)
            {
                _bottomMenu.GetComponentsInChildren<Button>()[i].interactable = true;
            }
        }
        public void DeactivateBottomMenu()
        {
            for (int i = 0; i < _bottomMenu.GetComponentsInChildren<Button>().Length; i++)
            {
                _bottomMenu.GetComponentsInChildren<Button>()[i].interactable = false;
            }
        }
        public void Deactivate()
        {
            CanHide = false;
            DeactivateBottomMenu();
        }
    }
}
