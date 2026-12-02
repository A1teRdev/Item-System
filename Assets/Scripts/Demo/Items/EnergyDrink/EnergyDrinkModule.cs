using System;
using UnityEngine;

namespace Altr.ItemsSystem.Demo
{
    public class EnergyDrinkModule : ItemInteractionModule
    {
        [Tooltip("Эффект, который получает игрок после выпивания")]
        [SerializeField] private EnergyDrinkConfig _effect;
        [Tooltip("Сколько секунд нужно удерживать кнопку использования, чтобы выпить")]
        [SerializeField, Min(0f)] private float _drinkDuration = 1.5f;

        private HoldProcess _hold;

        public static event Action<EnergyDrinkConfig> Drunk;

        protected override void OnInit()
        {
            _hold ??= new HoldProcess(Owner);
        }

        public override bool TryInteract()
        {
            if (_hold == null || _hold.IsRunning)
                return false;

            _hold.Start(_drinkDuration, Drink);
            return true;
        }

        public override void OnInteractReleased() => _hold?.Cancel();

        private void Drink()
        {
            Drunk?.Invoke(_effect);
            Owner.RemoveFromInventory();
        }

        private void OnDestroy()
        {
            _hold?.Dispose();
        }
    }
}
