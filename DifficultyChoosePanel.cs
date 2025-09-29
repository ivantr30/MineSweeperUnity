using System.Collections;
using UnityEngine;
namespace Assets.Scripts
{
    [RequireComponent (typeof (Animator))]
    public class DifficultyChoosePanel : MonoBehaviour, IPanel
    {
        private string _closeAnimName = "DifficultyChoosePanelClose";
        private float _closeAnimDuration = 0.9f;
        private string _openAnimName = "DifficultyChoosePanelOpen";
        private float _openAnimDuration = 0.9f;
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
