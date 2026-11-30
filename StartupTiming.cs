using System;
using System.Globalization;
using System.IO;
namespace CustomSoundtrack
{
    public sealed partial class Plugin
    {
        private bool menuWarmAttempted, menuWarmSelection, menuDelayLogged, startupPlaybackLogged;
        private double menuTrackReadyAt = -1;
        private bool MenuDelayPending => menuShownAt < 0 || Now < menuShownAt + startupDelay.Value;
        private void StartupTiming(string message)
        {
            if (!debug.Value) return;
            string elapsed = menuShownAt < 0 ? "before-menu" : (Now-menuShownAt).ToString("F3", CultureInfo.InvariantCulture)+"s";
            Logger.LogInfo("[StartupTiming] UTC="+DateTime.UtcNow.ToString("O")+" menu+"+elapsed+" | "+message);
        }
        private void LogMenuDelay()
        {
            if (menuDelayLogged || MenuDelayPending) return;
            menuDelayLogged=true;
            StartupTiming("Delay expired; selectedTrackReady="+(menuTrackReadyAt>=0));
        }
        private void PrepareMenuStartup()
        {
            bool hideout=Read(gui,"HideoutSoundActive") is bool h && h;
            if (state.InRaid || hideout || !menuAllowed) { menuWarmSelection=false; return; }
            if (menuWarmAttempted || !startupApplied || state.Outcome!=MusicKind.None) return;
            menuWarmAttempted=true;
            if (state.Select(Now,menuAllowed,false)!=MusicKind.MainMenu)
            { StartupTiming("Startup skipped: menu music disabled or Silence selected"); return; }
            var c=channels[MusicKind.MainMenu];
            if (c.Tracks.Count==0) { StartupTiming("Startup skipped: empty MainMenu playlist"); return; }
            menuWarmSelection=true;
            if (!startupTemporary && c.PendingIndex<0 && c.Index<0)
                QueueTrackIndex(MusicKind.MainMenu,random.Next(c.Tracks.Count));
            int index=c.PendingIndex>=0 ? c.PendingIndex : c.Index;
            if(index>=0)
            {
                StartupTiming("Preparing first menu track during delay: "+Path.GetFileName(c.Tracks[index].File)+"; playlistCount="+c.Tracks.Count);
                if(Valid(c.Tracks[index].Clip)) RecordMenuReady(c.Tracks[index]);
            }
        }
        private void RecordMenuReady(Asset asset)
        {
            if(startupPlaybackLogged || !channels.TryGetValue(MusicKind.MainMenu,out var c)) return;
            int index=c.PendingIndex>=0 ? c.PendingIndex : c.Index;
            if(index<0 || index>=c.Tracks.Count || !ReferenceEquals(c.Tracks[index],asset)) return;
            menuTrackReadyAt=Now;
            StartupTiming("First menu track ready; withinDelay="+(Now<=menuShownAt+startupDelay.Value));
        }
        private void LogStartupPlayback(MusicKind kind)
        {
            if(kind!=MusicKind.MainMenu || startupPlaybackLogged) return;
            startupPlaybackLogged=true;
            double extra=Math.Max(0,Now-menuShownAt-startupDelay.Value);
            StartupTiming("Playback started; readyWithinDelay="+(menuTrackReadyAt>=0 && menuTrackReadyAt<=menuShownAt+startupDelay.Value)+
                "; extraWaitSeconds="+extra.ToString("F3",CultureInfo.InvariantCulture)+
                "; fadeSeconds="+channels[kind].FadeInSeconds+" (playback start is before fade becomes audible)");
        }
    }
}
