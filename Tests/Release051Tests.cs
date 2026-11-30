using System;
using CustomSoundtrack;
static class Release051Tests
{
    static void Check(bool condition,string reason) { if(!condition) throw new Exception(reason); }
    public static void Run()
    {
        foreach(bool reload in new[]{false,true}) foreach(bool empty in new[]{false,true})
        {
            Check(PlayerAudioRules.AllowPhrase(true,"OnWeaponReload",reload,empty)==reload,"local reload toggle");
            Check(PlayerAudioRules.AllowPhrase(true,"OnOutOfAmmo",reload,empty)==empty,"local empty toggle");
            Check(PlayerAudioRules.AllowPhrase(false,"OnWeaponReload",reload,empty),"other players/bots reload unchanged");
            Check(PlayerAudioRules.AllowPhrase(false,"OnOutOfAmmo",reload,empty),"other players/bots empty unchanged");
            Check(PlayerAudioRules.AllowPhrase(true,"Bleeding",reload,empty),"injury speech unchanged");
            Check(PlayerAudioRules.AllowPhrase(true,null,reload,empty),"unknown phrase unchanged");
        }
        Check(PlayerUiRules.ShouldPause(0,true,true,3,3),"existing play/pause still pauses current song");
        Check(!PlayerUiRules.ShouldPause(3,true,true,3,3),"double click never pauses");
        Check(!PlayerUiRules.ShouldPause(0,true,true,2,3),"choosing another song plays");
        Check(!PlayerUiRules.ShouldPause(3,true,false,3,3),"double click resumes paused song");
        Check(PlayerUiRules.TargetIndex(14,0,4,3)==4,"double click plays selected song");
        foreach(var file in new[]{"track.mp3","track.MP3","track.wav","track.ogg"}) Check(UiPackRules.AudioFile(file),"format: "+file);
        Check(!UiPackRules.AudioFile("track.mp3.txt"),"do not treat disguised extension as MP3");
        Console.WriteLine("PASS: 0.5.1 callout isolation/toggles, explicit double-click playback, WAV/OGG/MP3 recognition.");
    }
}
