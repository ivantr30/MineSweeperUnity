using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
namespace Assets.Scripts
{
    [RequireComponent (typeof (Animator))]
    public class SettingsPanel : MonoBehaviour, IPanel
    {
        private string _closeAnimName = "SettingsPanelCloseAnimation";
        private float _closeAnimDuration = 0.9f;
        private string _openAnimName = "SettingsPanelOpenAnimation";
        private float _openAnimDuration = 0.9f;

        [SerializeField] private GameObject _bottomMenu;

        public event Action Opened;

        public bool CanHide { get; private set; }
        public void Open()
        {
            gameObject.SetActive(true);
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
