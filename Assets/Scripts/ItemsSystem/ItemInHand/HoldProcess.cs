using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Altr.ItemsSystem
{
    public sealed class HoldProcess : IDisposable
    {
        private readonly HeldItem _owner;

        private CancellationTokenSource _cts;

        public bool IsRunning => _cts != null;

        public HoldProcess(HeldItem owner)
        {
            _owner = owner;
            _owner.OnHidden += Cancel;
        }

        public void Start(float duration, Action onComplete, Action onFinished = null)
        {
            if (IsRunning)
                return;

            _cts = new CancellationTokenSource();
            Run(duration, onComplete, onFinished, _cts.Token).Forget();
        }

        public void Cancel() => _cts?.Cancel();

        public void Dispose()
        {
            _owner.OnHidden -= Cancel;
            Cancel();
        }

        private async UniTaskVoid Run(float duration, Action onComplete, Action onFinished, CancellationToken token)
        {
            try
            {
                _owner.SetBusy(true);
                _owner.RaiseHoldStarted();

                float elapsed = 0f;

                while (elapsed < duration)
                {
                    token.ThrowIfCancellationRequested();

                    elapsed += Time.deltaTime;
                    _owner.RaiseHoldProgressChanged(Mathf.Clamp01(elapsed / duration));

                    await UniTask.Yield(PlayerLoopTiming.Update, token);
                }

                onComplete?.Invoke();
            }
            catch (OperationCanceledException)
            {
            }
            finally
            {
                if (_owner != null)
                {
                    _owner.RaiseHoldFinished();
                    _owner.SetBusy(false);
                }

                _cts?.Dispose();
                _cts = null;

                onFinished?.Invoke();
            }
        }
    }
}
