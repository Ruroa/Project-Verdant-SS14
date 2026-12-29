using Content.Server.Administration.Managers;
using Content.Shared._Starlight.Character.Info;
using Content.Shared.Preferences;
using Content.Shared.Ghost;
using Robust.Shared.Player;

namespace Content.Server._Starlight.Character;

public sealed partial class SLCharacterInfoSystem : SLSharedCharacterInfoSystem
{
    [Dependency] private IAdminManager _admins = default!;

    public override void Initialize()
    {
        base.Initialize();
        SubscribeNetworkEvent<RequestCharacterBackgroundEvent>(OnBackgroundRequested);
    }

    public override void ApplyCharacterInfo(EntityUid Mob, HumanoidCharacterProfile Profile)
    {
        base.ApplyCharacterInfo(Mob, Profile);
        var background = EnsureComp<CharacterBackgroundComponent>(Mob);
        background.Name = Profile.BackgroundName;
        background.Description = Profile.BackgroundDescription;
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
