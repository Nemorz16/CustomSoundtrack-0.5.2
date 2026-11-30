using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using HarmonyLib;
namespace UnityEngine { public class AudioClip { public string name; } }
namespace BepInEx { public static class Paths { public static string ConfigPath=System.IO.Path.Combine(System.IO.Path.GetTempPath(),"CustomSoundtrack052-hook-test"); } }
public class TaggedClip { public UnityEngine.AudioClip Clip; public int NetId; public TaggedClip(string n) { Clip=new UnityEngine.AudioClip{name=n}; } }
public class TagBank
{
    public TaggedClip[] Clips;
    public string Trigger="Bleeding";
    public bool Throw;
    [MethodImpl(MethodImplOptions.NoInlining)]
    public TaggedClip Match(int mask) { if(Throw) throw new Exception("native error"); return Clips.Length==0?null:Clips[0]; }
}
namespace EFT
{
    public class BaseSpeaker
    {
        public string PlayerVoice="voice1";
        public TagBank Bank;
        public TaggedClip Last;
        public int Packets;
        [MethodImpl(MethodImplOptions.NoInlining)]
        public TagBank Play(int trigger,int tags,bool demand,int? importance)
        { Last=Bank.Match(tags); if(Last!=null) Packets++; return Last==null?null:Bank; }
    }
}
public class FakePlayer
{
    public EFT.BaseSpeaker Speaker;
    [MethodImpl(MethodImplOptions.NoInlining)]
    public void Say() { Speaker.Play(1,0,true,null); }
}
namespace CustomSoundtrack
{
    public sealed partial class Plugin
    {
        private static Plugin instance;
        private object localPlayer;
        private Harmony harmony=new Harmony("CustomSoundtrack052.tests");
        private class Setting { public bool Value=true; }
        private Setting enabledSetting=new Setting(), debug=new Setting();
        private class Log { public void LogInfo(string s){} public void LogWarning(string s){Console.WriteLine(s);} }
        private Log Logger=new Log();
        private string voiceBrowserMessage;
        private static object Read(object o,string name) => o==null?null:(AccessTools.Field(o.GetType(),name)?.GetValue(o)??AccessTools.Property(o.GetType(),name)?.GetValue(o));
        static void Check(bool ok,string reason) { if(!ok) throw new Exception(reason); }
        public static void Main()
        {
            System.IO.Directory.CreateDirectory(BepInEx.Paths.ConfigPath);
            var p=new Plugin(); instance=p;
            var bad=new TaggedClip("cold"); var good=new TaggedClip("bleed");
            var original=new[]{bad,good}; var bank=new TagBank{Clips=original};
            var owner=new FakePlayer{Speaker=new EFT.BaseSpeaker{Bank=bank}}; p.localPlayer=owner;
            p.InstallVoiceBlocklist(); Check(p.voiceHooksReady,"hooks installed");
            p.blockedVoices.Clear(); p.blockedVoices.Add(VoiceBlockRules.Key("voice1","Bleeding","cold"));
            var say=typeof(FakePlayer).GetMethod("Say");
            p.SayAutomatic(say,new object[0]);
            Check(owner.Speaker.Last==good,"automatic chooses permitted clip before packet");
            Check(ReferenceEquals(bank.Clips,original),"bank restored after automatic call");
            owner.Say(); Check(owner.Speaker.Last==bad,"ordinary speech untouched");
            p.blockedVoices.Add(VoiceBlockRules.Key("voice1","Bleeding","bleed"));
            int packets=owner.Speaker.Packets;
            p.SayAutomatic(say,new object[0]); Check(owner.Speaker.Last==null && packets==owner.Speaker.Packets,"all blocked produces silence without packet");
            Check(ReferenceEquals(bank.Clips,original),"all-blocked bank restored");
            bank.Throw=true; try { p.SayAutomatic(say,new object[0]); } catch(TargetInvocationException) { }
            Check(ReferenceEquals(bank.Clips,original),"exception restores bank");
            Check(automaticSpeechDepth==0 && filteringVoice==null,"exception restores scope"); bank.Throw=false;
            var other=new FakePlayer{Speaker=new EFT.BaseSpeaker{Bank=bank}};
            automaticSpeechDepth++; try { other.Say(); } finally { automaticSpeechDepth--; }
            Check(other.Speaker.Last==bad,"another speaker in nested automatic scope untouched");
            owner.Speaker.PlayerVoice="voice2"; p.SayAutomatic(say,new object[0]); Check(owner.Speaker.Last==bad,"different voicepack not blocked");
            p.debug.Value=false; owner.Speaker.PlayerVoice="voice1"; p.SayAutomatic(say,new object[0]); Check(owner.Speaker.Last==null,"debug off retains filtering");
            Check(p.SaveVoiceBlock(VoiceBlockRules.Key("voice1","Bleeding","cold"),false),"save unblock");
            Check(!VoiceBlockRules.Parse(System.IO.File.ReadAllLines(p.VoiceBlockPath)).Contains(VoiceBlockRules.Key("voice1","Bleeding","cold")),"unblock persisted");
            p.harmony.UnpatchSelf();
            Console.WriteLine("PASS: actual Harmony voice hook integration with simulated native bank; scope, restore, exceptions, packet suppression, persistence, debug off.");
        }
    }
}
