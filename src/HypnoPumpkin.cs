using Il2CppReloaded.Gameplay;

namespace FusionMod;

internal static class HypnoPumpkin
{
    private const float AcquisitionRadius = .2f * ScaredyFusions.SourceUnit;
    private const float RetentionRadius = .5f * ScaredyFusions.SourceUnit;

    private static float Center(Plant shell) => shell.mX + shell.mWidth / 2f;
    private static float Anchor(Plant shell) => Center(shell) + .3f * ScaredyFusions.SourceUnit;

    private static bool Eligible(Plant shell, Zombie? zombie) => zombie != null
        && zombie.mBoard?.Pointer == shell.mBoard.Pointer && zombie.mRow == shell.mRow
        && !zombie.mDead && !zombie.IsDeadOrDying() && zombie.mMindControlled && !zombie.IsFlying()
        && zombie.mZombieType is not (ZombieType.Boss or ZombieType.Gravestone or ZombieType.Target);

    internal static Zombie? Guard(Plant shell)
    {
        if (shell.mTargetZombieID == 0 || !ChomperFusions.Active(shell)) return null;
        var zombie = shell.mBoard.ZombieTryToGet(shell.mTargetZombieID);
        if (zombie == null || !Eligible(shell, zombie)) return null;
        var rect = zombie.GetZombieRect();
        return Math.Abs(rect.center.x - Center(shell)) < rect.width * .5f + RetentionRadius ? zombie : null;
    }

    internal static void Tick(Plant shell)
    {
        var guard = Guard(shell);
        float anchor = Anchor(shell);
        if (guard == null)
        {
            shell.mTargetZombieID = 0;
            var zombies = shell.mBoard.m_zombies;
            for (int i = 0; i < zombies.Count; ++i)
            {
                if (zombies[i] is not { } candidate || !Eligible(shell, candidate)) continue;
                var rect = candidate.GetZombieRect();
                if (Math.Abs(rect.center.x - Center(shell)) >= RetentionRadius
                    || rect.xMin > anchor + AcquisitionRadius || rect.xMax < anchor - AcquisitionRadius) continue;
                guard = candidate;
                shell.mTargetZombieID = (ZombieID)guard.DataID;
                break;
            }
        }
        if (guard == null) return;
        guard.mPosX += anchor - guard.GetZombieRect().center.x;
        guard.mX = guard.mPosX;
        guard.UpdateZombiePosition();
    }

    internal static void AfterBite(Plant shell, Zombie attacker, int damage)
    {
        if (attacker.mMindControlled || attacker.mDead || attacker.IsDeadOrDying()) return;
        int bites = BiteEvents.Count(shell, attacker, damage);
        for (int i = 0; i < bites; ++i)
            if (shell.mBoard.Rand(25) == 12 && HypnoPlants.MindControl(attacker)) return;
    }
}
