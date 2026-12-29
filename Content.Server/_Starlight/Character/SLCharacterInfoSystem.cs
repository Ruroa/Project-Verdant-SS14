using Content.Server.Administration.Managers;
using Content.Shared._Starlight.Character.Info;
using Content.Shared.Preferences;
using Content.Shared.Ghost;
using Content.Shared.Examine;
using Content.Shared.Verbs;
using Robust.Server.Player;
using Robust.Shared.Utility;
using Robust.Shared.Player;

namespace Content.Server._Starlight.Character;

public sealed partial class SLCharacterInfoSystem : SLSharedCharacterInfoSystem
{
    [Dependency] private IAdminManager _admins = default!;
    [Dependency] private IPlayerManager _players = default!;
    [Dependency] private ExamineSystemShared _examine = default!;

    public override void Initialize()
    {
        base.Initialize();
        SubscribeNetworkEvent<RequestCharacterBackgroundEvent>(OnBackgroundRequested);
        SubscribeLocalEvent<CharacterBackgroundComponent, GetVerbsEvent<ExamineVerb>>(OnExamineBackground);
    }

    public override void ApplyCharacterInfo(EntityUid Mob, HumanoidCharacterProfile Profile)
    {
        base.ApplyCharacterInfo(Mob, Profile);
        var background = EnsureComp<CharacterBackgroundComponent>(Mob);
        background.Name = Profile.BackgroundName;
        background.Description = Profile.BackgroundDescription;
    }

    private bool CanViewBackground(EntityUid viewer)
    {
        return _players.TryGetSessionByEntity(viewer, out var session)
            && (_admins.IsAdmin(session) || HasComp<GhostComponent>(viewer));
    }

    private void OnExamineBackground(Entity<CharacterBackgroundComponent> target, ref GetVerbsEvent<ExamineVerb> args)
    {
        var viewer = args.User;
        if (!CanViewBackground(viewer))
            return;

        var uid = target.Owner;
        args.Verbs.Add(new ExamineVerb
        {
            Text = Loc.GetString("character-info-background"),
            Category = VerbCategory.Examine,
            Act = () =>
            {
                // Check again when the verb is used, in case privileges changed.
                if (!CanViewBackground(viewer) || !TryComp(uid, out CharacterBackgroundComponent? background))
                    return;

                var message = new FormattedMessage();
                message.AddText(string.IsNullOrWhiteSpace(background.Name)
                    && string.IsNullOrWhiteSpace(background.Description)
                    ? Loc.GetString("character-info-no-background")
                    : (background.Name + "\n" + background.Description).Trim());
                _examine.SendExamineTooltip(viewer, uid, message, false, false);
            }
        });
    }

    private void OnBackgroundRequested(RequestCharacterBackgroundEvent msg, EntitySessionEventArgs args)
    {
        var session = args.SenderSession;
        if (session.AttachedEntity is not { } viewer || !CanViewBackground(viewer))
            return;

        if (!TryGetEntity(msg.Target, out var target) || !TryComp(target.Value, out CharacterBackgroundComponent? background))
            return;

        RaiseNetworkEvent(new CharacterBackgroundEvent(msg.Target, background.Name, background.Description), session);
    }
}
