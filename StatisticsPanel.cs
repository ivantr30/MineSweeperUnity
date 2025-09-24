using System.Collections;
using System.Threading;
using UnityEngine;
namespace Assets.Scripts
{
    [RequireComponent (typeof (Animator))]
    public class StatisticsPanel : MonoBehaviour, IPanel
    {
        private string _closeAnimName = "StatisticsPanelClose";
        private float _closeAnimDuration = 0.8f;
        private string _openAnimName = "StatisticsPaneOpen";
        private float _openAnimDuration = 0.8f;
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
