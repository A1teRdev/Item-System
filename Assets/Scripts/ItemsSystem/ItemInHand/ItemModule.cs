using UnityEngine;

namespace Altr.ItemsSystem
{
    public abstract class ItemModule : MonoBehaviour
    {
        protected HeldItem Owner { get; private set; }

        internal void Init(HeldItem owner)
        {
            Owner = owner;
            OnInit();
        }

        protected virtual void OnInit() { }
    }
}
