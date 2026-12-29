using Content.Server.Administration.Managers;
using Content.Shared._Starlight.Character.Info;
using Content.Shared.GameTicking;
using Content.Shared.Ghost;
using Robust.Shared.Player;

namespace Content.Server._Starlight.Character;

public sealed partial class SLCharacterInfoSystem : SLSharedCharacterInfoSystem
{
    [Dependency] private IAdminManager _admins = default!;

    public override void Initialize()
    {
        base.Initialize();
        SubscribeLocalEvent<PlayerSpawnCompleteEvent>(OnCharacterSpawned);
        SubscribeNetworkEvent<RequestCharacterBackgroundEvent>(OnBackgroundRequested);
    }

    private void OnCharacterSpawned(PlayerSpawnCompleteEvent ev)
    {
        var background = EnsureComp<CharacterBackgroundComponent>(ev.Mob);
        background.Name = ev.Profile.BackgroundName;
        background.Description = ev.Profile.BackgroundDescription;
    }

    private void OnBackgroundRequested(RequestCharacterBackgroundEvent msg, EntitySessionEventArgs args)
    {
        var session = args.SenderSession;
        if (session.AttachedEntity is not { } viewer
            || (!_admins.IsAdmin(session) && !HasComp<GhostComponent>(viewer)))
            return;

        if (!TryGetEntity(msg.Target, out var target) || !TryComp(target.Value, out CharacterBackgroundComponent? background))
            return;

        RaiseNetworkEvent(new CharacterBackgroundEvent(msg.Target, background.Name, background.Description), session);
    }
}
