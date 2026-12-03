using Content.Shared.Damage.Components;
using Content.Shared.Damage;

namespace Content.Shared.Damage.Systems;

public sealed partial class DamageableSystem
{
    /// <summary>Gets a copy of the damage currently sustained by an entity.</summary>
    public DamageSpecifier GetAllDamage(Entity<DamageableComponent?> ent)
    {
        if (!_damageableQuery.Resolve(ent, ref ent.Comp))
            return new();

        return new DamageSpecifier(ent.Comp.Damage);
    }
}
