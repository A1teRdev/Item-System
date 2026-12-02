using UnityEngine;
using UnityEngine.UI;

namespace Altr.ItemsSystem.Demo
{
    public class HoldProgressView : MonoBehaviour
    {
        [Tooltip("Полоска прогресса")]
        [SerializeField] private Slider _progressSlider;

        private HeldItemsController _controller;
        private HeldItem _item;

        public void Init(HeldItemsController controller)
        {
            _controller = controller;
            _controller.CurrentItemChanged += Bind;

            Bind(_controller.CurrentItem);
        }

        private void OnDestroy()
        {
            if (_controller != null)
                _controller.CurrentItemChanged -= Bind;

            Unbind();
        }

        private void Bind(HeldItem item)
        {
            Unbind();
            _item = item;

            if (_item != null)
            {
                _item.HoldStarted += OnHoldStarted;
                _item.HoldProgressChanged += OnHoldProgressChanged;
                _item.HoldFinished += OnHoldFinished;
            }

            OnHoldFinished();
        }

        private void Unbind()
        {
            if (_item == null)
                return;

            _item.HoldStarted -= OnHoldStarted;
            _item.HoldProgressChanged -= OnHoldProgressChanged;
            _item.HoldFinished -= OnHoldFinished;
            _item = null;
        }

        private void OnHoldStarted()
        {
            _progressSlider.value = 0f;
            _progressSlider.gameObject.SetActive(true);
        }

        private void OnHoldProgressChanged(float progress) => _progressSlider.value = progress;

        private void OnHoldFinished() => _progressSlider.gameObject.SetActive(false);
    }
}
