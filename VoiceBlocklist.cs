using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using UnityEngine;
namespace CustomSoundtrack
{
    public sealed partial class Plugin
    {
        // Developer-only extension point. No menu setting. false preserves ALL ordinary speech.
        private static readonly bool AllPlayerSpeechBlacklist = false;
        [ThreadStatic] private static int automaticSpeechDepth;
        [ThreadStatic] private static string filteringVoice;
        private FieldInfo voiceClipsField;
        private HashSet<string> blockedVoices=new HashSet<string>(StringComparer.Ordinal);
        private bool voiceHooksReady, voiceFilterWarning;
        private string VoiceBlockPath => Path.Combine(BepInEx.Paths.ConfigPath,"CustomSoundtrack.VoiceBlacklist.txt");
        private struct BankRestore { public object Bank; public Array Clips; }
        private void InstallVoiceBlocklist()
        {
            try
            {
                if(File.Exists(VoiceBlockPath)) blockedVoices=VoiceBlockRules.Parse(File.ReadAllLines(VoiceBlockPath));
                var bank=AccessTools.TypeByName("TagBank");
                voiceClipsField=AccessTools.Field(bank,"Clips");
                var match=AccessTools.Method(bank,"Match",new[]{typeof(int)});
                var speaker=AccessTools.TypeByName("EFT.BaseSpeaker");
                var play=AccessTools.GetDeclaredMethods(speaker).Single(m=>m.Name=="Play" && m.GetParameters().Length==4);
                if(voiceClipsField==null || !voiceClipsField.FieldType.IsArray || match==null) throw new MissingMemberException("TagBank.Match/Clips");
                harmony.Patch(play,prefix:new HarmonyMethod(typeof(Plugin),nameof(BeginVoiceSelection)),finalizer:new HarmonyMethod(typeof(Plugin),nameof(EndVoiceSelection)));
                harmony.Patch(match,prefix:new HarmonyMethod(typeof(Plugin),nameof(FilterVoiceCandidates)),finalizer:new HarmonyMethod(typeof(Plugin),nameof(RestoreVoiceCandidates)));
                voiceHooksReady=true;
                Logger.LogInfo("Voice blacklist ready: automatic announcements only; "+blockedVoices.Count+" blocked entries. *** Awaiting in-game/Fika testing.");
            }
            catch(Exception ex) { Logger.LogWarning("Voice blacklist unavailable; native speech retained: "+ex.Message); }
        }
        private void SayAutomatic(MethodInfo method,object[] args)
        {
            automaticSpeechDepth++;
            try { method.Invoke(localPlayer,args); }
            finally { automaticSpeechDepth--; }
        }
        private static void BeginVoiceSelection(object __instance,out string __state)
        {
            __state=filteringVoice; filteringVoice=null;
            var p=instance;
            if(p==null || !p.enabledSetting.Value || !p.voiceHooksReady || p.blockedVoices.Count==0) return;
            try
            {
                bool own=ReferenceEquals(__instance,Read(p.localPlayer,"Speaker"));
                if(VoiceBlockRules.ShouldFilter(own,automaticSpeechDepth>0,AllPlayerSpeechBlacklist))
                    filteringVoice=Read(__instance,"PlayerVoice") as string;
            }
            catch(Exception ex) { p.VoiceFilterError(ex); }
        }
        private static void EndVoiceSelection(string __state) { filteringVoice=__state; }
        private static string ClipIdentity(object clip)
        {
            var audio=Read(clip,"Clip") as AudioClip;
            return audio!=null && !string.IsNullOrEmpty(audio.name) ? audio.name : "NetId:"+Read(clip,"NetId");
        }
        private static void FilterVoiceCandidates(object __instance,out BankRestore __state)
        {
            __state=default;
            var p=instance;
            if(p==null || string.IsNullOrEmpty(filteringVoice)) return;
            try
            {
                var original=p.voiceClipsField.GetValue(__instance) as Array;
                if(original==null) return;
                string trigger=Read(__instance,"Trigger")?.ToString()??"";
                var permitted=new List<object>();
                foreach(var clip in original)
                    if(clip!=null && !p.blockedVoices.Contains(VoiceBlockRules.Key(filteringVoice,trigger,ClipIdentity(clip)))) permitted.Add(clip);
                if(permitted.Count==original.Length) return;
                var replacement=Array.CreateInstance(p.voiceClipsField.FieldType.GetElementType(),permitted.Count);
                for(int i=0;i<permitted.Count;i++) replacement.SetValue(permitted[i],i);
                __state=new BankRestore{Bank=__instance,Clips=original};
                p.voiceClipsField.SetValue(__instance,replacement);
                if(p.debug.Value) p.Logger.LogInfo("Automatic voice candidates: "+filteringVoice+" / "+trigger+"; allowed="+permitted.Count+"/"+original.Length);
            }
            catch(Exception ex) { p.VoiceFilterError(ex); }
        }
        private static void RestoreVoiceCandidates(BankRestore __state)
        {
            if(__state.Bank!=null) instance?.voiceClipsField.SetValue(__state.Bank,__state.Clips);
        }
        private void VoiceFilterError(Exception ex)
        {
            if(voiceFilterWarning) return;
            voiceFilterWarning=true; Logger.LogWarning("Voice blacklist error; retain native speech: "+ex.Message);
        }
        private bool SaveVoiceBlock(string key,bool block)
        {
            var updated=new HashSet<string>(blockedVoices,StringComparer.Ordinal);
            if(block) updated.Add(key); else updated.Remove(key);
            string temp=VoiceBlockPath+".tmp";
            try
            {
                File.WriteAllLines(temp,new[]{"# CustomSoundtrack voice blacklist: voice|trigger|clip (base64). Use the debug preview to edit."}.Concat(updated.OrderBy(x=>x,StringComparer.Ordinal)));
                if(File.Exists(VoiceBlockPath)) File.Replace(temp,VoiceBlockPath,null); else File.Move(temp,VoiceBlockPath);
                blockedVoices=updated; return true;
            }
            catch(Exception ex) { voiceBrowserMessage="Could not save: "+ex.Message; Logger.LogWarning(voiceBrowserMessage); return false; }
        }
    }
}
