using UnityEngine;

namespace Altr.ItemsSystem
{
    public readonly struct DropPlacement
    {
        public Vector3 Position { get; }
        public Quaternion Rotation { get; }
        public Vector3 Impulse { get; }

        public DropPlacement(Vector3 position, Quaternion rotation, Vector3 impulse)
        {
            Position = position;
            Rotation = rotation;
            Impulse = impulse;
        }
    }
}
