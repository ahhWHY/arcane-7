using Content.Arcane.Shared.Medical.Respiration;
using Content.Server.Body.Components;
using Content.Shared.Bed.Components;
using Content.Shared.Damage.Systems;
using Content.Shared.Mobs;
using Content.Shared.Mobs.Systems;

namespace Content.Arcane.Server.Medical.Respiration;

/// <summary>
/// Coordinates postmortem oxygen damage when the body's condition changes.
/// </summary>
public sealed partial class OxygenKnockoutSystem : EntitySystem
{
    [Dependency] private DamageableSystem _damage = default!;
    [Dependency] private OxygenThresholdSystem _threshold = default!;

    public override void Initialize()
    {
        SubscribeLocalEvent<RespiratorComponent, MobThresholdChecked>(OnThresholds);
        SubscribeLocalEvent<RespiratorComponent, MobStateChangedEvent>(OnStateChanged);
        SubscribeLocalEvent<CPRRespirationComponent, ComponentStartup>(OnRespirationStartup);
        SubscribeLocalEvent<CPRRespirationComponent, ComponentShutdown>(OnRespirationShutdown);
        SubscribeLocalEvent<CPRRespirationComponent, RespirationStateChangedEvent>(OnRespirationChanged);
        SubscribeLocalEvent<StasisBedBuckledComponent, ComponentStartup>(OnStasisStarted);
        SubscribeLocalEvent<StasisBedBuckledComponent, ComponentShutdown>(OnStasisStopped);
    }

    private void OnThresholds(Entity<RespiratorComponent> ent, ref MobThresholdChecked args) => RefreshPostmortem(ent);
    private void OnStateChanged(Entity<RespiratorComponent> ent, ref MobStateChangedEvent args) => RefreshPostmortem(ent);
    private void OnRespirationStartup(Entity<CPRRespirationComponent> ent, ref ComponentStartup args) => RefreshPostmortem(ent);
    private void OnRespirationShutdown(Entity<CPRRespirationComponent> ent, ref ComponentShutdown args) => RefreshPostmortem(ent);
    private void OnRespirationChanged(Entity<CPRRespirationComponent> ent, ref RespirationStateChangedEvent args) => RefreshPostmortem(ent);

    private bool Active<T>(EntityUid patient) where T : Component
        => TryComp<T>(patient, out var component) && component.LifeStage < ComponentLifeStage.Stopping;
}
