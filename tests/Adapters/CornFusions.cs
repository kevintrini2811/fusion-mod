using Il2CppReloaded.Gameplay;

namespace FusionMod;

// These linked-source suites exercise existing hosts without the corn fixtures.
internal static class CornFusions
{
    internal const int HotKernel = 18, HotButter = 19, EmberKernel = 20, EmberButter = 21;
    internal static bool Owns(FusionPlant identity) => false;
    internal static void Shoot(Plant plant, Zombie? target, bool butter) { }
    internal static void Impact(Projectile shot, Zombie? target, int family) { }
    internal static void EmberDeath(Board board, int row) { }
}

internal static class CornCopy
{
    internal static Plant? Current => null;
}
