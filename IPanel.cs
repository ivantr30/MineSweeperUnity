using System.Threading;
namespace Assets.Scripts
{
    public interface IPanel
    {
        void Hide();
        void Open();
        bool CanHide { get; }
    }
}
