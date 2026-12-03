using System;
using Content.Server.Administration;
using Content.Shared.Administration;
using Content.Shared._Starlight.Shadekin.Components;
using Robust.Server.Player;
using Robust.Shared.Console;
using Robust.Shared.Network;

namespace Content.Server._Starlight.Commands;

[AdminCommand(AdminFlags.Admin)]
public sealed partial class BrighteyeCommand : IConsoleCommand
{
    [Dependency] private IEntityManager _entities = default!;
    [Dependency] private IPlayerManager _players = default!;

    public string Command => "brighteye";
    public string Description => "Toggle Brighteye abilities for a Shadekin character.";
    public string Help => "Usage: brighteye [player name or ID]";

    public void Execute(IConsoleShell shell, string argStr, string[] args)
    {
        if (args.Length > 1)
        {
            shell.WriteError(Help);
            return;
        }

        EntityUid? target;
        if (args.Length == 0)
        {
            target = shell.Player?.AttachedEntity;
        }
        else
        {
            if (!_players.TryGetSessionByUsername(args[0], out var session) &&
                (!Guid.TryParse(args[0], out var userId) || !_players.TryGetSessionById(new NetUserId(userId), out session)))
            {
                shell.WriteError($"Could not find player '{args[0]}'.");
                return;
            }

            target = session.AttachedEntity;
        }

        if (target is not { } character || _entities.Deleted(character))
        {
            shell.WriteError("That player has no active character.");
            return;
        }

        if (!_entities.HasComponent<ShadekinComponent>(character))
        {
            shell.WriteError("Character is not a Shadekin.");
            return;
        }

        if (_entities.TryGetComponent(character, out BrighteyeComponent? existingBrighteye))
        {
            if (!existingBrighteye.AdminGranted)
            {
                shell.WriteError("This Shadekin already has Brighteye abilities from their core.");
                return;
            }

            _entities.RemoveComponent<BrighteyeComponent>(character);
            shell.WriteLine("Brighteye abilities disabled.");
            return;
        }

        _entities.AddComponent(character, new BrighteyeComponent { AdminGranted = true });
        shell.WriteLine("Brighteye abilities enabled.");
    }
}
