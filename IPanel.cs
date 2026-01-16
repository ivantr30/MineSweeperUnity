using System;

namespace Assets.Scripts
{
    public interface IPanel
    {
        void Deactivate();
        void Hide();
        void Open();
        bool CanHide { get; }
        event Action Opened;
    }
}
