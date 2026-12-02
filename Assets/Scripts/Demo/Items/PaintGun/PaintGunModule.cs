using UnityEngine;
using UnityEngine.Pool;

namespace Altr.ItemsSystem.Demo
{
    public class PaintGunModule : ItemAttackModule
    {
        [Header("Links")]
        [Tooltip("Точка вылета шарика")]
        [SerializeField] private Transform _muzzle;
        [Tooltip("Префаб шарика с краской")]
        [SerializeField] private PaintBallProjectile _projectilePrefab;
        [Tooltip("Префаб пятна краски")]
        [SerializeField] private PaintSplat _splatPrefab;

        [Header("Shot")]
        [Tooltip("Скорость вылета шарика, м/с")]
        [SerializeField, Min(0f)] private float _shotSpeed = 30f;
        [Tooltip("Минимальная пауза между выстрелами, с")]
        [SerializeField, Min(0f)] private float _cooldown = 0.2f;
        [Tooltip("Дальность, на которой ищется точка прицеливания по центру экрана")]
        [SerializeField, Min(1f)] private float _aimDistance = 100f;

        [Header("Paint")]
        [Tooltip("Цвета краски. Для каждого выстрела выбирается случайный")]
        [SerializeField] private Color[] _colors =
        {
            Color.red, new(1f, 0.5f, 0f), Color.yellow, Color.green, Color.cyan, Color.blue, Color.magenta
        };
        [Tooltip("Минимальный и максимальный размер пятна, м")]
        [SerializeField] private Vector2 _splatSizeRange = new(0.25f, 0.45f);
        [Tooltip("Сколько секунд пятно остаётся на поверхности")]
        [SerializeField, Min(0f)] private float _splatLifetime = 20f;

        [Header("Pools")]
        [Tooltip("Максимум шариков, которые хранятся в пуле")]
        [SerializeField, Min(1)] private int _projectilePoolSize = 16;
        [Tooltip("Максимум пятен, которые хранятся в пуле")]
        [SerializeField, Min(1)] private int _splatPoolSize = 64;

        private Camera _camera;
        private Transform _poolRoot;
        private ObjectPool<PaintBallProjectile> _projectiles;
        private ObjectPool<PaintSplat> _splats;
        private float _nextShotTime;
        private bool _isDisposed;

        private void Awake()
        {
            _camera = Camera.main;
            _poolRoot = new GameObject($"[{name} pool]").transform;

            _projectiles = new ObjectPool<PaintBallProjectile>(
                CreateProjectile, OnTakeFromPool, OnReturnToPool, OnDestroyPooled, true, 4, _projectilePoolSize);

            _splats = new ObjectPool<PaintSplat>(
                CreateSplat, OnTakeFromPool, OnReturnToPool, OnDestroyPooled, true, 8, _splatPoolSize);
        }

        private void OnDestroy()
        {
            _isDisposed = true;

            _projectiles?.Clear();
            _splats?.Clear();

            if (_poolRoot != null)
                Destroy(_poolRoot.gameObject, _splatLifetime);
        }

        public override void TryAttack()
        {
            if (Owner.IsBusy || Time.time < _nextShotTime || _colors.Length == 0)
                return;

            _nextShotTime = Time.time + _cooldown;

            Color color = _colors[Random.Range(0, _colors.Length)];
            _projectiles.Get().Launch(_muzzle.position, GetAimDirection() * _shotSpeed, color);
        }

        private Vector3 GetAimDirection()
        {
            Transform view = _camera.transform;
            var ray = new Ray(view.position, view.forward);

            Vector3 target = Physics.Raycast(ray, out RaycastHit hit, _aimDistance, ~0, QueryTriggerInteraction.Ignore)
                ? hit.point
                : ray.GetPoint(_aimDistance);

            return (target - _muzzle.position).normalized;
        }

        private void OnProjectileHit(PaintBallProjectile projectile, ContactPoint contact, Collider surface)
        {
            if (surface.GetComponentInParent<WorldPickupItem>() == null)
                PlaceSplat(contact, surface, projectile.Color);

            Release(_projectiles, projectile);
        }

        private void PlaceSplat(ContactPoint contact, Collider surface, Color color)
        {
            if (_isDisposed)
                return;

            Transform parent = surface.attachedRigidbody != null ? surface.attachedRigidbody.transform : _poolRoot;
            float size = Random.Range(_splatSizeRange.x, _splatSizeRange.y);

            _splats.Get().Place(contact.point, contact.normal, parent, color, size, _splatLifetime);
        }

        private PaintBallProjectile CreateProjectile()
        {
            PaintBallProjectile projectile = Instantiate(_projectilePrefab, _poolRoot);
            projectile.Bind(OnProjectileHit, p => Release(_projectiles, p));
            return projectile;
        }

        private PaintSplat CreateSplat()
        {
            PaintSplat splat = Instantiate(_splatPrefab, _poolRoot);
            splat.Bind(s => Release(_splats, s));
            return splat;
        }

        private void Release<T>(ObjectPool<T> pool, T item) where T : Component
        {
            if (_isDisposed)
                Destroy(item.gameObject);
            else
                pool.Release(item);
        }

        private static void OnTakeFromPool(Component item) => item.gameObject.SetActive(true);

        private void OnReturnToPool(Component item)
        {
            item.gameObject.SetActive(false);
            item.transform.SetParent(_poolRoot, false);
        }

        private static void OnDestroyPooled(Component item)
        {
            if (item != null)
                Destroy(item.gameObject);
        }
    }
}
