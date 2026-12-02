using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Altr.ItemsSystem.Demo
{
    [RequireComponent(typeof(FirstPersonController))]
    public class PlayerSpeedBoost : MonoBehaviour
    {
        private FirstPersonController _controller;
        private CancellationTokenSource _cts;

        private void Awake()
        {
            _controller = GetComponent<FirstPersonController>();
        }

        private void OnEnable()
        {
            EnergyDrinkModule.Drunk += OnEnergyDrinkDrunk;
        }

        private void OnDisable()
        {
            EnergyDrinkModule.Drunk -= OnEnergyDrinkDrunk;
            CancelBoost();
            _controller.SetSpeedMultiplier(1f);
        }

        private void OnDestroy()
        {
            CancelBoost();
        }

        private void OnEnergyDrinkDrunk(EnergyDrinkConfig effect)
        {
            if (effect == null)
                return;

            CancelBoost();
            _cts = new CancellationTokenSource();
            RunBoost(effect, _cts.Token).Forget();
        }

        private async UniTaskVoid RunBoost(EnergyDrinkConfig effect, CancellationToken token)
        {
            _controller.SetSpeedMultiplier(effect.SpeedMultiplier);

            bool isCanceled = await UniTask
                .Delay(TimeSpan.FromSeconds(effect.Duration), cancellationToken: token)
                .SuppressCancellationThrow();

            if (!isCanceled)
                _controller.SetSpeedMultiplier(1f);
        }

        private void CancelBoost()
        {
            _cts?.Cancel();
            _cts?.Dispose();
            _cts = null;
        }
    }
}
