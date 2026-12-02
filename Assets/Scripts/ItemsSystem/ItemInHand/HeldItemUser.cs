using System;

namespace Altr.ItemsSystem
{
    public sealed class HeldItemUser : IDisposable
    {
        private readonly HeldItemsController _controller;

        private HeldItem _interactTarget;
        private HeldItem _attackTarget;

        public bool IsBlocked { get; private set; }

        public HeldItemUser(HeldItemsController controller)
        {
            _controller = controller;
            _controller.CurrentItemChanged += OnCurrentItemChanged;
        }

        public void Dispose()
        {
            if (_controller != null)
                _controller.CurrentItemChanged -= OnCurrentItemChanged;
        }

        public void SetBlocked(bool blocked)
        {
            IsBlocked = blocked;

            if (blocked)
                ReleaseAll();
        }

        public void InteractPressed()
        {
            HeldItem item = _controller.CurrentItem;

            if (IsBlocked || item == null)
                return;

            if (item.InteractPressed())
                _interactTarget = item;
        }

        public void InteractReleased()
        {
            HeldItem target = _interactTarget;
            _interactTarget = null;

            if (target != null)
                target.InteractReleased();
        }

        public void AttackPressed()
        {
            HeldItem item = _controller.CurrentItem;

            if (IsBlocked || item == null)
                return;

            if (item.AttackPressed())
                _attackTarget = item;
        }

        public void AttackReleased()
        {
            HeldItem target = _attackTarget;
            _attackTarget = null;

            if (target != null)
                target.AttackReleased();
        }

        private void ReleaseAll()
        {
            InteractReleased();
            AttackReleased();
        }

        private void OnCurrentItemChanged(HeldItem _)
        {
            _interactTarget = null;
            _attackTarget = null;
        }
    }
}
