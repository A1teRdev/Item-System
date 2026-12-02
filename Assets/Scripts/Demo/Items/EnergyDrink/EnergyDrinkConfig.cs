using UnityEngine;

namespace Altr.ItemsSystem.Demo
{
    [CreateAssetMenu(fileName = "EnergyDrinkConfig", menuName = "Altr/Items/Demo/Energy Drink Config")]
    public class EnergyDrinkConfig : ScriptableObject
    {
        [field: Tooltip("Во сколько раз увеличивается скорость ходьбы")]
        [field: SerializeField, Min(1f)] public float SpeedMultiplier { get; private set; } = 1.8f;

        [field: Tooltip("Длительность ускорения, с")]
        [field: SerializeField, Min(0f)] public float Duration { get; private set; } = 8f;
    }
}
