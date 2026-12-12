using Content.Server.StationEvents.Components;
using Content.Shared.GameTicking.Components;
// Harmony Change Start - Moffstation Dead Drop Port
using Content.Server.Radio.EntitySystems;
using Content.Server.Pinpointer;
using Robust.Shared.Utility;
// Harmony Change End

namespace Content.Server.StationEvents.Events;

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
            var ent = Spawn(ent.Comp1.Prototype, coords);

            if (comp.RadioMessage is {} radioMessage)
            {
                var message = Loc.GetString(radioMessage.Message, ("location", FormattedMessage.RemoveMarkupOrThrow(_navMap.GetNearestBeaconString(ent))));
                _radio.SendRadioMessage(ent, message, radioMessage.Channel, ent);
            }
            // Harmony Change End
        }
    }
}
