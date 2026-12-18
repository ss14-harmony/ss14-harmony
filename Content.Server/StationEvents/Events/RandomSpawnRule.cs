using Content.Server.StationEvents.Components;
using Content.Shared.GameTicking.Components;
// Harmony Change Start - Moffstation Dead Drop Port
using Content.Server.Radio.EntitySystems;
using Content.Shared.Pinpointer;
using Robust.Shared.Utility;
// Harmony Change End

namespace Content.Server.StationEvents.Events;

/// <summary>
/// Handler for events that spawn a given entity at a random tile on the affected station.
/// </summary>
/// <seealso cref="RandomSpawnRuleComponent"/>
public sealed partial class RandomSpawnRule : StationEventSystem<RandomSpawnRuleComponent>
{
    // Harmony Change Start - Moffstation Dead Drop Port
    [Dependency] private NavMapSystem _navMap = default!;
    [Dependency] private RadioSystem _radio = default!;
    // Harmony Change End

    protected override void Started(Entity<RandomSpawnRuleComponent, GameRuleComponent> ent, ref GameRuleStartedEvent args)
    {
        base.Started(ent, ref args);

        if (Station.TryFindRandomTile(out _, out _, out _, out var coords))
        {
            Sawmill.Info($"Spawning {ent.Comp1.Prototype} at {coords}");
            // Harmony Change Start - Moffstation Dead Drop Port
            // Spawn(ent.Comp1.Prototype, coords);
            var spawn = Spawn(ent.Comp1.Prototype, coords);

            if (ent.Comp1.RadioMessage is {} radioMessage)
            {
                var message = Loc.GetString(radioMessage.Message, ("location", FormattedMessage.RemoveMarkupOrThrow(_navMap.GetNearestBeaconString(spawn))));
                _radio.SendRadioMessage(spawn, message, radioMessage.Channel, spawn);
            }
            // Harmony Change End
        }
    }
}
