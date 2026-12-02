using UnityEngine;

namespace Altr.ItemsSystem.Demo
{
    public class PlayerItemInteractor : MonoBehaviour
    {
        [Header("Links")]
        [Tooltip("Точка обзора игрока (камера). Из неё идёт луч подбора и от неё считается точка выброса")]
        [SerializeField] private Transform _viewPoint;

        [Header("Pick up")]
        [Tooltip("Максимальная дистанция подбора предмета, м")]
        [SerializeField, Min(0f)] private float _pickUpDistance = 3f;
        [Tooltip("Слои, по которым идёт луч подбора")]
        [SerializeField] private LayerMask _pickUpMask = ~0;

        [Header("Drop")]
        [Tooltip("Смещение точки выброса относительно камеры (x — вправо, y — вверх, z — вперёд)")]
        [SerializeField] private Vector3 _dropOffset = new(0f, -0.2f, 1f);
        [Tooltip("Сила броска выброшенного предмета вперёд")]
        [SerializeField, Min(0f)] private float _dropForce = 3f;

        private PlayerInputReader _input;
        private ItemTransferService _transfer;
        private bool _isBlocked;

        public void Init(PlayerInputReader input, ItemTransferService transfer)
        {
            _input = input;
            _transfer = transfer;

            _input.PickUpPressed += OnPickUpPressed;
            _input.DropPressed += OnDropPressed;
        }

        public void SetBlocked(bool blocked) => _isBlocked = blocked;

        private void OnDestroy()
        {
            if (_input == null)
                return;

            _input.PickUpPressed -= OnPickUpPressed;
            _input.DropPressed -= OnDropPressed;
        }
        
        private void OnPickUpPressed()
        {
            if (_isBlocked)
                return;

            var ray = new Ray(_viewPoint.position, _viewPoint.forward);

            if (!Physics.Raycast(ray, out RaycastHit hit, _pickUpDistance, _pickUpMask, QueryTriggerInteraction.Ignore))
                return;

            WorldPickupItem item = hit.collider.GetComponentInParent<WorldPickupItem>();

            if (item != null)
                _transfer.TryPickUp(item, CreateDropPlacement());
        }

        private void OnDropPressed()
        {
            if (!_isBlocked)
                _transfer.TryDropCurrent(CreateDropPlacement());
        }

        private DropPlacement CreateDropPlacement() =>
            new(_viewPoint.TransformPoint(_dropOffset), Quaternion.identity, _viewPoint.forward * _dropForce);
    }
}
