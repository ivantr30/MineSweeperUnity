using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
namespace Assets.Scripts
{
    [RequireComponent (typeof (Animator))]
    public class PlayPanel : MonoBehaviour, IPanel
    {
        // 0.95f is an aproximate value of animation duration - 1 / 60 * 55
        private string _closeAnimName = "PlayPanelCloseAnimation";
        private float _closeAnimDuration = 0.9f;
        private string _openAnimName = "PlayPanelOpenAnimation";
        private float _openAnimDuration = 0.9f;
        [SerializeField] private GameObject _fieldManagerObject;
        private FieldManager _fieldManager;

        [SerializeField] private GameObject _bottomMenu;

        public event Action Opened;

        public bool CanHide { get; private set; }

        public void Open()
        {
            _fieldManager = _fieldManagerObject.GetComponent<FieldManager>();
            _fieldManager.GenerateLevel();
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
            _fieldManager.Exit();
        }
        private void ActivateBottomMenu()
        {
            for (int i = 0; i < _bottomMenu.GetComponentsInChildren<Button>().Length; i++)
            {
                _bottomMenu.GetComponentsInChildren<Button>()[i].interactable = true;
            }
        }
        private void DeactivateBottomMenu()
        {
            for (int i = 0; i < _bottomMenu.GetComponentsInChildren<Button>().Length; i++)
            {
                _bottomMenu.GetComponentsInChildren<Button>()[i].interactable = false;
            }
        }
    }
}
