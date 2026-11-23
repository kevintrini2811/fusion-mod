using Il2CppReloaded.Gameplay;

namespace FusionMod;

// Isolate existing attack-family tests from the Popcorn-pult board fixture.
internal static class PopcornHeat
{
    internal static bool Active(Plant plant) => false;
    internal static int Damage(Plant plant, int damage) => damage;
    internal static int Boost(int damage) => damage;
}
