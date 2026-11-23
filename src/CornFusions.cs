using Il2CppReloaded.Gameplay;
using PlantLibrary;

namespace FusionMod;

internal static class CornFusions
{
    internal const int HotKernel = 18, HotButter = 19, EmberKernel = 20, EmberButter = 21;

    internal static bool Owns(FusionPlant identity) => identity == FusionPlant.PopcornPult
        || identity == FusionPlant.DebrisPult;

    internal static bool Hot(int family) => family is HotKernel or HotButter;

    internal static void Shoot(Plant plant, Zombie? target, bool butter)
    {
        var board = plant.mBoard;
        uint plantId = plant.DataID;
        bool hot = FusionPlant.From(plant) == FusionPlant.PopcornPult;
        var shot = board.AddProjectile(plant.mX + plant.mWidth / 2f, plant.mY + plant.mHeight / 2f - 10,
            plant.mRenderOrder + 1, plant.mRow, butter ? ProjectileType.Butter : ProjectileType.Kernel);
        if (shot == null || shot.mDead) return;
        shot.mCobTargetX = LobberProjectiles.CornMarker(hot, butter);
        shot.mCobTargetRow = PopcornHeat.Damage(plant, (hot ? 30 : 40) + (butter ? 20 : 0));
        LobberProjectiles.Launch(shot, target, PuffLobbers.FlightTicks);
        // Shoot2 attempts both sides only when the saved charge covers both.
        if (!hot && butter && plant.mTargetY >= 2 && CornCopy.Current == null)
        {
            CornCopy.Shoot(plant, plantId, shot, -1);
            CornCopy.Shoot(plant, plantId, shot, 1);
        }
    }

    internal static void EmberDeath(Board board, int row)
    {
        for (int i = 0; i < board.m_plants.Count; ++i)
            if (board.m_plants[i] is { } plant && plant.mRow == row
                && FusionPlant.From(plant) == FusionPlant.DebrisPult && ChomperFusions.Active(plant)
                && plant.mTargetY < int.MaxValue)
                ++plant.mTargetY;
    }

    internal static void Impact(Projectile shot, Zombie? target, int family)
    {
        var board = shot.mBoard;
        if (target != null && !SquashFusions.Eligible(board, target, DamageRangeFlags.Ground)) return;
        var impact = ProjectileImpact.Capture(shot);
        uint shotId = shot.DataID, targetId = target?.DataID ?? 0;
        int damage = FumeProjectiles.ModifiedDamage(shot, shot.mCobTargetRow);
        shot.Die();
        if (shot.DataID != shotId || !shot.mDead || shot.mBoard?.Pointer != board.Pointer) return;

        if (family == HotButter)
        {
            if (target != null) target.RemoveColdEffects();
            DoomEffects.Damage(board, impact.Row, impact.X, impact.Y, impact.RenderOrder, fire: true, damage: damage);
            PopcornHeat.ApplyRow(board, impact.Row);
        }
        if (target != null && target.DataID == targetId && SquashFusions.Eligible(board, target, DamageRangeFlags.Ground))
        {
            if (family == HotKernel) Overheat.Apply(target);
            if (family != HotButter) target.TakeDamage(damage, DamageFlags.BypassesShield);
            if (target.DataID == targetId && SquashFusions.Eligible(board, target, DamageRangeFlags.Ground))
            {
                if (family is HotButter or EmberButter) FusionStatuses.Butter(target, 400);
                if (!Hot(family)) EmberEffects.Apply(target, explode: false);
            }
        }
    }
}
