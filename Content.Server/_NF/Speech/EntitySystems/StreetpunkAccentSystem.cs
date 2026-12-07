using Content.Server._NF.Speech.Components;
using Content.Shared.Speech.EntitySystems; // Harmony change, update to Shared
using System.Text.RegularExpressions;
using Content.Shared.Speech.EntitySystems;

namespace Content.Server._NF.Speech.EntitySystems;

public sealed partial class StreetpunkAccentSystem : RelayAccentSystem<StreetpunkAccentComponent> // Harmony Fix: EntitySystem -> RelayAccentSystem<StreetpunkAccentComponent>
{
    [Dependency] private ReplacementAccentSystem _replacement = default!;
    private static readonly Regex RegexIng = new(@"ing\b");
    private static readonly Regex RegexAnd = new(@"\band\b");
    private static readonly Regex RegexDve = new("d've");

    // converts left word when typed into the right word. For example typing you becomes ye.
    public override string Accentuate(string message, Entity<StreetpunkAccentComponent>? ent = null)
    {
        var msg = message;

        //They shoulda started runnin' an' hidin' from me! <- bit from SouthernDrawl Accent
        msg = RegexIng.Replace(msg, "in'");
        msg = RegexAnd.Replace(msg, "an'");
        msg = RegexDve.Replace(msg, "da");

        msg = _replacement.ApplyReplacements(msg, "streetpunk");

        return msg;
    }
}
