using System;
using UnityEngine;

namespace Altr.ItemsSystem.Demo
{
    public class PaintSplat : MonoBehaviour
    {
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

        [Tooltip("Рендерер пятна, который окрашивается в цвет попавшего шарика")]
        [SerializeField] private Renderer _renderer;
        [Tooltip("Отступ от поверхности, чтобы пятно не мерцало вместе с ней")]
        [SerializeField, Min(0f)] private float _surfaceOffset = 0.005f;

        private MaterialPropertyBlock _propertyBlock;
        private Action<PaintSplat> _onExpired;
        private float _expireTime;
        private bool _isPlaced;

        private void Awake()
        {
            _propertyBlock = new MaterialPropertyBlock();
        }

        public void Bind(Action<PaintSplat> onExpired)
        {
            _onExpired = onExpired;
        }

        public void Place(Vector3 point, Vector3 normal, Transform surface, Color color, float size, float lifetime)
        {
            transform.SetParent(null, false);
            transform.SetPositionAndRotation(
                point + normal * _surfaceOffset,
                Quaternion.LookRotation(-normal) * Quaternion.Euler(0f, 0f, UnityEngine.Random.Range(0f, 360f)));
            transform.localScale = Vector3.one * size;

            if (surface != null)
                transform.SetParent(surface, true);

            _propertyBlock.SetColor(BaseColorId, color);
            _renderer.SetPropertyBlock(_propertyBlock);

            _expireTime = Time.time + lifetime;
            _isPlaced = true;
        }

        private void Update()
        {
            if (_isPlaced && Time.time >= _expireTime)
            {
                _isPlaced = false;
                _onExpired?.Invoke(this);
            }
        }
    }
}
