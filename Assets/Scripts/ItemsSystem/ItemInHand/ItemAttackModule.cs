namespace Altr.ItemsSystem
{
    public abstract class ItemAttackModule : ItemModule
    {
        public abstract void TryAttack();

        public virtual void OnAttackPressed() => TryAttack();
        public virtual void OnAttackReleased() { }
    }
}
