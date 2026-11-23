using Il2CppReloaded.Gameplay;

namespace FusionMod;

internal static class CornCopy
{
    [ThreadStatic] internal static Plant? Current;

    internal static void Shoot(Plant corn, uint cornId, Projectile butter, int offset)
    {
        var board = corn.mBoard;
        if (corn.DataID != cornId || !ChomperFusions.Active(corn) || corn.mTargetY <= 0
            || butter.mDead || butter.mBoard?.Pointer != board.Pointer) return;
        int col = corn.mPlantCol + offset;
        if (col is < 0 or >= 9) return;
        var donor = board.GetPlantsOnLawn(col, corn.mRow).NormalPlant;
        if (donor == null || !ChomperFusions.Active(donor)) return;
        var identity = FusionPlant.From(donor);
        if (!MelonShell.Lobber(identity) || donor.mBoard?.Pointer != board.Pointer) return;

        uint donorId = donor.DataID, butterId = butter.DataID;
        var previous = Current;
        var previousShots = PumpkinSupport.CopiedShots;
        var shots = new List<Projectile>();
        int selection = donor.mShootingCounter;
        var state = donor.mState;
        int charge = donor.mTargetX, rest = donor.mTargetY;
        Current = donor;
        PumpkinSupport.CopiedShots = shots;
        try
        {
            donor.mShootingCounter = 0;
            if (state == PlantState.KernelpultButter) donor.mState = PlantState.Notready;
            FirePrimary(donor, identity);
        }
        finally
        {
            if (donor.DataID == donorId && donor.mBoard?.Pointer == board.Pointer && !donor.mDead)
            {
                donor.mShootingCounter = selection;
                donor.mState = state;
                if (identity == FusionPlant.SpringMelon) { donor.mTargetX = charge; donor.mTargetY = rest; }
            }
            Current = previous;
            PumpkinSupport.CopiedShots = previousShots;
        }
        if (shots.FirstOrDefault() is not { mDead: false } shot || shot.mBoard?.Pointer != board.Pointer) return;
        if (corn.DataID != cornId || butter.DataID != butterId || butter.mDead || !ChomperFusions.Active(corn))
        { shot.Die(); return; }

        shot.mPosX = butter.mPosX + offset * .2f * ScaredyFusions.SourceUnit;
        shot.mPosY = butter.mPosY;
        shot.mPosZ = butter.mPosZ;
        shot.mShadowY = butter.mShadowY;
        bool canonical = FusionProjectileDomains.CustomMotion(shot);
        if (canonical)
        {
            double factor = FusionTime.SourceTickSeconds / FusionTime.StepSeconds(board);
            shot.mVelX = (float)(butter.mVelX * factor);
            shot.mVelY = (float)(butter.mVelY * factor);
            shot.mVelZ = (float)(butter.mVelZ * factor);
            shot.mAccZ = (float)(butter.mAccZ * factor * factor);
        }
        else
        {
            shot.mVelX = butter.mVelX;
            shot.mVelY = butter.mVelY;
            shot.mVelZ = butter.mVelZ;
            shot.mAccZ = butter.mAccZ;
        }
        --corn.mTargetY;
        previousShots?.Add(shot);
    }

    private static void FirePrimary(Plant donor, FusionPlant identity)
    {
        var target = PuffLobbers.Target(donor);
        if (FusionPlant.IsPuffLobber(identity)) PuffLobbers.Fire(donor, target);
        else if (FusionPlant.IsSilverLobber(identity)) SilverLobbers.Fire(donor, target);
        else if (FusionPlant.IsTriLobber(identity)) TriLobbers.CopyPrimary(donor, target);
        else if (SquashLobbers.Owns(identity)) SquashLobbers.Fire(donor);
        else if (ElementalLobbers.Owns(identity)) ElementalLobbers.Fire(donor);
        else if (FusionPlant.IsMixedLobber(identity)) LobberProjectiles.Fire(donor, donor.mRow, target, false, 0);
        else donor.Fire(target!, donor.mRow, PlantWeapon.Primary);
    }
}
