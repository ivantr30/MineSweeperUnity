using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using static UnityEngine.UI.Button;
namespace Assets.Scripts
{
    [RequireComponent (typeof (Animator))]
    public class DifficultyChoosePanel : MonoBehaviour, IPanel
    {
        private string _closeAnimName = "DifficultyChoosePanelCloseAnimation";
        private float _closeAnimDuration = 0.9f;
        private string _openAnimName = "DifficultyChoosePanelOpenAnimation";
        private float _openAnimDuration = 0.9f;

        [SerializeField] private GameObject _bottomMenu;

        private List<ButtonClickedEvent> _buttonClicked;

        public event Action Opened;

        public bool CanHide { get; private set; }
        private void Awake()
        {
            _buttonClicked = new List<ButtonClickedEvent>();
            foreach (Button button in GetComponentsInChildren<Button>())
            {
                _buttonClicked.Add(button.onClick);
                button.onClick = new ButtonClickedEvent();
            }
        }
        public void Open()
        {
            gameObject.SetActive(true);
            StartCoroutine(PanelOpenAnim());
        }
        private IEnumerator PanelOpenAnim()
        {
            if (CanHide) yield break;
            PreInitialize();
            GetComponent<Animator>().Play(_openAnimName);

            yield return new WaitForSeconds(_openAnimDuration);

            CanHide = true;
            Opened?.Invoke();
            PostInitialize();
            ActivateBottomMenu();
        }
        private void PreInitialize()
        {
            foreach (Button button in GetComponentsInChildren<Button>())
            {
                button.onClick = new ButtonClickedEvent();
            }
        }
        private void PostInitialize()
        {
            int i = 0;
            foreach (Button button in GetComponentsInChildren<Button>())
            {
                button.onClick = _buttonClicked[i];
                button.onClick.AddListener( () => OnDiffButtonClick(button) );
                i++;
            }
        }
        private void OnDiffButtonClick(Button button)
        {
            button.onClick.RemoveAllListeners();
        }
        public void Hide()
        {
            StartCoroutine(PanelCloseAnim());
        }
        private IEnumerator PanelCloseAnim()
        {
            if (!CanHide) yield break; 
            PreInitialize();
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
