using Content.Client._Starlight.Character.Info.UI;
using Content.Shared._Starlight.Character.Info;
using Robust.Client.UserInterface;

namespace Content.Client._Starlight.Character.Info;

public sealed partial class SLCharacterInfoSystem : SLSharedCharacterInfoSystem
{
    [Dependency] private IUserInterfaceManager _ui = default!;

    private CharacterUIController _controller => _ui.GetUIController<CharacterUIController>();

    public override void Initialize()
    {
        base.Initialize();
        SubscribeNetworkEvent<CharacterBackgroundEvent>(OnBackground);
    }

    public void RequestBackground(EntityUid target)
        => RaiseNetworkEvent(new RequestCharacterBackgroundEvent(GetNetEntity(target)));

    private void OnBackground(CharacterBackgroundEvent msg)
    {
        if (TryGetEntity(msg.Target, out var target))
            _controller.SetBackground(target.Value, msg.Name, msg.Description);
    }

    protected override void OpenCharacterWindow(EntityUid target, EntityUid requester)
        => _controller.OpenInspectCharacterWindow(target, requester);
}
