// SPDX-License-Identifier: AGPL-3.0-or-later

using Robust.Shared.GameStates;

namespace Content.Shared._Arcane.Implants;

/// <summary>
/// Absorbs other explosive implants of its host into its own explosion and timer.
/// </summary>
[RegisterComponent, NetworkedComponent]
public sealed partial class TacticalDeniabilityImplantComponent : Component
{
    [DataField]
    public TimeSpan MaxDelay = TimeSpan.FromSeconds(30);
}
