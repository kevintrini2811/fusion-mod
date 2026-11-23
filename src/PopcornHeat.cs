using HarmonyLib;
using Il2CppReloaded.Gameplay;

namespace FusionMod;

// The modifier belongs to the recipient. The native item retains the complete
// plant handle and the remaining duration in source centiseconds.
internal static class PopcornHeat
{
    private const int Marker = -613251;

    internal static bool Owns(GridItem item) => item.mGridItemType == GridItemType.ZenTool
        && item.mGridItemState == GridItemState.Normal && item.mSunCount == Marker;

    private static int Duration(FusionPlant identity) => identity == FusionPlant.PhoenixThreepeater ? 300
        : identity == FusionPlant.PopcornPult || FusionPlant.IsBlazeShooter(identity)
            || identity == FusionPlant.KimchiPult || identity == FusionPlant.SummerMelon
            || identity == FusionPlant.SpicyStarfruit || identity == FusionPlant.FlameCattail
            || identity == FusionPlant.FlameShroom || identity == FusionPlant.FlameGloomShroom
            || identity == FusionPlant.ScorchedThreepeater || identity == FusionPlant.CharredThreepeater
            || identity == FusionPlant.RoastedKelp || identity == FusionPlant.SpicyKelp
            || identity == FusionPlant.RoastedSpikeweed || identity == FusionPlant.Hearthrock
            || identity == FusionPlant.PyroPumpkin || identity == FusionPlant.SolarFlare ? 600 : 0;

    private static GridItem? Find(Plant plant)
    {
        var items = plant.mBoard.m_gridItems;
        for (int i = 0; i < items.Count; ++i)
            if (items[i] is { mDead: false } item && Owns(item)
                && unchecked((uint)item.mGridX) == plant.DataID) return item;
        return null;
    }

    internal static bool Active(Plant plant) => Duration(FusionPlant.From(plant)) > 0
        && Find(plant) is { mGridItemCounter: > 0 };

    internal static int Damage(Plant plant, int damage) => Active(plant) ? Boost(damage) : damage;

    internal static int Boost(int damage) => damage <= 0 ? damage : (int)Math.Min(int.MaxValue, damage * 3L / 2);

    internal static void ApplyRow(Board board, int row)
    {
        for (int i = 0; i < board.m_plants.Count; ++i)
            if (board.m_plants[i] is { } plant && plant.mRow == row && ChomperFusions.Active(plant))
            {
                int duration = Duration(FusionPlant.From(plant));
                if (duration > 0) Apply(plant, duration);
            }
    }

    private static void Apply(Plant plant, int duration)
    {
        var item = Find(plant);
        if (item == null)
        {
            item = plant.mBoard.m_gridItems.DataArrayAlloc();
            if (item == null) return;
            try
            {
                item.Init(plant.mApp, GridItemType.ZenTool);
                item.mGridItemState = GridItemState.Normal;
                item.mSunCount = Marker;
                item.mGridX = unchecked((int)plant.DataID);
                item.mX = item.mY = item.mPosX = item.mPosY = -1000;
            }
            catch { item.GridItemDie(); throw; }
        }
        item.mGridItemCounter = duration;
    }

    internal static void Tick(GridItem item)
    {
        var board = item.mBoard;
        if (!ScaredContent.Playing(board) || board.mPaused
            || !FusionTime.SourceStep(board, typeof(PopcornHeat), item.Pointer, item.DataID)) return;
        var plant = board.m_plants.DataArrayTryToGet(unchecked((uint)item.mGridX));
        if (plant == null || plant.mDead || --item.mGridItemCounter <= 0) item.GridItemDie();
    }
}

[HarmonyPatch(typeof(GridItem), nameof(GridItem.Update))]
internal static class PopcornHeatTickPatch
{
    private static bool Prefix(GridItem __instance)
    {
        if (!PopcornHeat.Owns(__instance)) return true;
        PopcornHeat.Tick(__instance);
        return false;
    }
}

[HarmonyPatch(typeof(GridItem), nameof(GridItem.DrawGridItem))]
internal static class PopcornHeatDrawPatch
{
    private static bool Prefix(GridItem __instance) => !PopcornHeat.Owns(__instance);
}
