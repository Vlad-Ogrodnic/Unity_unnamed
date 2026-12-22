namespace Game.Core
{
    /// <summary>
    /// Changes the damage its object takes (armour, weak spots). <see cref="Health"/> finds it on the
    /// same GameObject and asks it before every hit.
    /// </summary>
    public interface IDamageModifier
    {
        /// <summary>The damage to apply instead of <c>damage.Amount</c>. Zero or less blocks the hit.</summary>
        int ModifyDamage(in DamageInfo damage);
    }
}
