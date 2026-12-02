namespace Altr.ItemsSystem
{
    public abstract class ItemInteractionModule : ItemModule
    {
        public abstract bool TryInteract();

        public virtual bool OnInteractPressed() => TryInteract();
        public virtual void OnInteractReleased() { }
    }
}
