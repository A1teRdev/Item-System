using System;
using UnityEngine;

namespace Altr.ItemsSystem.Demo
{
    [RequireComponent(typeof(Rigidbody))]
    public class PaintBallProjectile : MonoBehaviour
    {
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

        [Tooltip("Рендерер шарика, который окрашивается в цвет выстрела")]
        [SerializeField] private Renderer _renderer;
        [Tooltip("Через сколько секунд шарик возвращается в пул, если ни во что не попал")]
        [SerializeField, Min(0.1f)] private float _maxLifetime = 5f;

        private Rigidbody _body;
        private MaterialPropertyBlock _propertyBlock;
        private Action<PaintBallProjectile, ContactPoint, Collider> _onHit;
        private Action<PaintBallProjectile> _onExpired;
        private float _expireTime;
        private bool _hasHit;

        public Color Color { get; private set; }

        private void Awake()
        {
            _body = GetComponent<Rigidbody>();
            _propertyBlock = new MaterialPropertyBlock();
        }

        public void Bind(Action<PaintBallProjectile, ContactPoint, Collider> onHit, Action<PaintBallProjectile> onExpired)
        {
            _onHit = onHit;
            _onExpired = onExpired;
        }

        public void Launch(Vector3 position, Vector3 velocity, Color color)
        {
            transform.SetPositionAndRotation(position, Quaternion.LookRotation(velocity));
            _body.position = position;
            _body.linearVelocity = velocity;
            _body.angularVelocity = Vector3.zero;

            Color = color;
            _propertyBlock.SetColor(BaseColorId, color);
            _renderer.SetPropertyBlock(_propertyBlock);

            _expireTime = Time.time + _maxLifetime;
            _hasHit = false;
        }

        private void Update()
        {
            if (!_hasHit && Time.time >= _expireTime)
            {
                _hasHit = true;
                _onExpired?.Invoke(this);
            }
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (_hasHit)
                return;

            _hasHit = true;
            _onHit?.Invoke(this, collision.GetContact(0), collision.collider);
        }
    }
}
