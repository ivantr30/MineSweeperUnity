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
        private string _closeAnimName = "DifficultyChoosePanelClose";
        private float _closeAnimDuration = 0.9f;
        private string _openAnimName = "DifficultyChoosePanelOpen";
        private float _openAnimDuration = 0.9f;

        private List<ButtonClickedEvent> _buttonClicked;

        public bool CanHide { get; private set; }
        public void Open()
        {
            if(_buttonClicked == null) _buttonClicked = new List<ButtonClickedEvent>();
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
            PostInitialize();
        }
        private void PreInitialize()
        {
            if (_buttonClicked.Count > 0) _buttonClicked.Clear();
            foreach(Button button in GetComponentsInChildren<Button>())
            {
                _buttonClicked.Add(button.onClick);
                button.onClick = new ButtonClickedEvent();
            }
        }
        private void PostInitialize()
        {
            int i = 0;
            foreach (Button button in GetComponentsInChildren<Button>())
            {
                button.onClick = _buttonClicked[i];
                i++;
            }
        }
        public void Hide()
        {
            StartCoroutine(PanelCloseAnim());
        }
        private IEnumerator PanelCloseAnim()
        {
            if (!CanHide) yield break;
            GetComponent<Animator>().Play(_closeAnimName);

            yield return new WaitForSeconds(_closeAnimDuration);

            gameObject.SetActive(false);
            CanHide = false;
        }
    }
}
