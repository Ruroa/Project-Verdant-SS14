using Content.Shared._Starlight.Computers.PodConsole;
using Content.Server.Shuttles.Components;
using Content.Shared.Shuttles.Components;

namespace Content.Server.Shuttles.Systems;

public sealed partial class EmergencyShuttleSystem
{
    public int UnlockAllEscapePods()
    {
        var unlocked = 0;
        var podConsoleQuery = EntityQueryEnumerator<PodConsoleComponent>();

        while (podConsoleQuery.MoveNext(out var uid, out var podConsole))
        {
            if (!podConsole.Locked)
                continue;

            podConsole.Locked = false;
            Dirty(uid, podConsole);
            unlocked++;
        }

        return unlocked;
    }

    public int LaunchAllEscapePods()
    {
        var pods = new List<(EntityUid Uid, ShuttleComponent Shuttle)>();
        var podLaunchQuery = EntityQueryEnumerator<EscapePodComponent, ShuttleComponent>();

        while (podLaunchQuery.MoveNext(out var uid, out var pod, out var shuttle))
        {
            pod.LaunchTime = null;
            pods.Add((uid, shuttle));
        }

        var launched = 0;
        foreach (var (uid, shuttle) in pods)
        {
            if (!LaunchEscapePod(uid, shuttle, 10f))
                continue;

            launched++;
            var podConsoleQuery = EntityQueryEnumerator<PodConsoleComponent>();
            while (podConsoleQuery.MoveNext(out var consoleUid, out var podConsole))
            {
                if (Transform(consoleUid).ParentUid != uid)
                    continue;

                podConsole.LaunchTime = null;
                RemCompDeferred<PodConsoleComponent>(consoleUid);
            }

        }

        return launched;
    }

}
