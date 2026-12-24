using Content.Server.DeltaV.Speech.Components;
using Content.Shared.Speech.EntitySystems; // Harmony change, update to Shared
using System.Text.RegularExpressions;
using Content.Shared.Speech;

namespace Content.Server.DeltaV.Speech.EntitySystems;

public sealed partial class ScottishAccentSystem : RelayAccentSystem<ScottishAccentComponent> // Harmony Fix: EntitySystem -> RelayAccentSystem<ScottishAccentComponent>
{
    [Dependency] private ReplacementAccentSystem _replacement = default!;

    // converts left word when typed into the right word. For example typing you becomes ye.
    public override string Accentuate(string message, Entity<ScottishAccentComponent>? ent = null)
    {
        var msg = message;

        msg = _replacement.ApplyReplacements(msg, "scottish");

        return msg;
    }
}
