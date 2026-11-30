using System;
using CustomSoundtrack;
static class Revision052Tests
{
    static void Check(bool ok,string why) { if(!ok) throw new Exception(why); }
    public static void Run()
    {
        Check(PlayerUiRules.ControlKind(false,false)==MusicKind.Personal,"Personal display");
        Check(PlayerUiRules.ControlKind(true,false)==MusicKind.RaidAmbient,"BGM displays ambient independently of personal intent");
        Check(PlayerUiRules.ControlKind(true,true)==MusicKind.Combat,"BGM displays combat during combat");
        Check(PlayerUiRules.ControlKind(false,true)==MusicKind.Personal,"Personal selection stays personal during combat");
        Check(!PlayerUiRules.ShouldPause(3,true,true,2,2),"double click is explicit play, never pause");
        var state=new MusicState(); state.BeginRaid(); state.StartPersonal(0,false);
        state.UseAmbient(); Check(state.Select(1,false,false)==MusicKind.RaidAmbient,"BGM play can leave Personal");
        state.CombatEvent(2,20); Check(state.Select(3,false,false)==MusicKind.Combat,"BGM remains subject to combat priority");
        Check(!state.StartPersonal(3,false),"blocked personal cannot bypass combat");
        string key=VoiceBlockRules.Key("USEC 1","Bleeding","cold|clip.wav");
        var saved=VoiceBlockRules.Parse(new[]{"# header",key,key,"invalid","a|bad|x"});
        Check(saved.Count==1 && saved.Contains(key),"persisted blacklist validates and deduplicates");
        Check(key!=VoiceBlockRules.Key("USEC 2","Bleeding","cold|clip.wav"),"voicepacks isolated");
        Check(key!=VoiceBlockRules.Key("USEC 1","HurtHeavy","cold|clip.wav"),"triggers isolated");
        Check(VoiceBlockRules.ShouldFilter(true,true,false),"automatic speech filtered");
        Check(!VoiceBlockRules.ShouldFilter(true,false,false),"manual/native speech preserved");
        Check(!VoiceBlockRules.ShouldFilter(false,true,true),"other players never filtered");
        Check(VoiceBlockRules.ShouldFilter(true,false,true),"developer-only broader extension works");
        Console.WriteLine("PASS: 0.5.2 BGM routing, explicit play and voice blacklist scope/persistence rules.");
    }
}
