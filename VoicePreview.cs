using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace CustomSoundtrack
{
    public sealed partial class Plugin
    {
        private sealed class VoiceRow
        {
            public string Trigger, Name, Key;
            public AudioClip Clip;
        }
        private readonly List<VoiceRow> voiceRows=new List<VoiceRow>();
        private AudioSource voicePreviewSource;
        private object voiceBrowserOwner;
        private bool voiceBrowserVisible, voiceBlockedOnly;
        private string voiceSearch="", voiceBrowserMessage="", previewVoice="";
        private Vector2 voiceScroll;
        private Rect voiceWindow=new Rect(30,30,680,470);
        private void CloseVoiceBrowser()
        {
            voiceBrowserVisible=false;
            if(voicePreviewSource!=null) { voicePreviewSource.Stop(); voicePreviewSource.clip=null; }
            voiceRows.Clear(); voiceBrowserOwner=null;
        }
        private void RefreshVoiceBrowser()
        {
            voiceRows.Clear(); voiceScroll=Vector2.zero;
            try
            {
                var speaker=Read(localPlayer,"Speaker");
                previewVoice=Read(speaker,"PlayerVoice") as string;
                var banks=Read(speaker,"PhrasesBanks") as IDictionary;
                if(string.IsNullOrEmpty(previewVoice) || banks==null) throw new InvalidOperationException("Selected voice is not ready. Enter a raid, then refresh.");
                var seen=new HashSet<string>(StringComparer.Ordinal);
                foreach(DictionaryEntry item in banks)
                {
                    var clips=Read(item.Value,"Clips") as IEnumerable;
                    if(clips==null) continue;
                    string trigger=Read(item.Value,"Trigger")?.ToString()??item.Key.ToString();
                    foreach(var clip in clips)
                    {
                        if(clip==null) continue;
                        string name=ClipIdentity(clip), key=VoiceBlockRules.Key(previewVoice,trigger,name);
                        if(seen.Add(key)) voiceRows.Add(new VoiceRow{Trigger=trigger,Name=name,Key=key,Clip=Read(clip,"Clip") as AudioClip});
                    }
                }
                voiceRows.Sort((a,b)=>StringComparer.OrdinalIgnoreCase.Compare(a.Trigger+"/"+a.Name,b.Trigger+"/"+b.Name));
                voiceBrowserOwner=localPlayer;
                voiceBrowserMessage=voiceRows.Count+" clips in "+previewVoice+". Preview is local only; block applies to automatic announcements.";
                if(!voiceHooksReady) voiceBrowserMessage="Blacklist hook unavailable; see LogOutput.log. Preview only.";
            }
            catch(Exception ex) { voiceBrowserMessage=ex.Message; Logger.LogWarning("Voice preview: "+ex.Message); }
        }
        private void UpdateVoicePreview()
        {
            if(!debug.Value || !playerUiVisible || !PlayerUiAvailable ||
                (voiceBrowserOwner!=null && !ReferenceEquals(voiceBrowserOwner,localPlayer))) CloseVoiceBrowser();
            if(voicePreviewSource!=null) voicePreviewSource.volume=master.Value;
        }
        private void DrawVoiceBrowserLauncher()
        {
            if(!debug.Value) return;
            float x=Mathf.Clamp(playerWindow.xMax+5,0,Mathf.Max(0,Screen.width-180));
            if(GUI.Button(new Rect(x,Mathf.Clamp(playerWindow.y,0,Mathf.Max(0,Screen.height-30)),180,28),"Voice preview / block ***"))
            {
                voiceBrowserVisible=!voiceBrowserVisible;
                if(voiceBrowserVisible) RefreshVoiceBrowser(); else CloseVoiceBrowser();
            }
            if(!voiceBrowserVisible) return;
            voiceWindow.width=Mathf.Min(680,Screen.width-20); voiceWindow.height=Mathf.Min(470,Screen.height-20);
            voiceWindow.x=Mathf.Clamp(voiceWindow.x,0,Screen.width-voiceWindow.width);
            voiceWindow.y=Mathf.Clamp(voiceWindow.y,0,Screen.height-voiceWindow.height);
            voiceWindow=GUI.Window(GetInstanceID()+71,voiceWindow,DrawVoiceBrowser,"Voice preview and automatic announcement blacklist ***");
        }
        private void DrawVoiceBrowser(int id)
        {
            if(GUI.Button(new Rect(voiceWindow.width-35,3,30,22),"X")) { CloseVoiceBrowser(); return; }
            float width=voiceWindow.width;
            GUI.Label(new Rect(12,28,width-24,40),voiceBrowserMessage);
            GUI.Label(new Rect(12,70,50,24),"Search");
            voiceSearch=GUI.TextField(new Rect(65,70,Mathf.Max(90,width-390),24),voiceSearch,100);
            voiceBlockedOnly=GUI.Toggle(new Rect(width-310,70,120,24),voiceBlockedOnly,"Blocked only");
            if(GUI.Button(new Rect(width-185,70,80,24),"Refresh")) RefreshVoiceBrowser();
            if(GUI.Button(new Rect(width-100,70,88,24),"Stop preview")) voicePreviewSource?.Stop();
            var visible=voiceRows.Where(r=>(!voiceBlockedOnly || blockedVoices.Contains(r.Key)) &&
                (r.Trigger+" "+r.Name).IndexOf(voiceSearch,StringComparison.OrdinalIgnoreCase)>=0).ToArray();
            float height=voiceWindow.height-135;
            voiceScroll=GUI.BeginScrollView(new Rect(12,104,width-24,height),voiceScroll,new Rect(0,0,width-45,visible.Length*44));
            // Draw visible rows only; large voice packs do not create thousands of controls each frame.
            int first=Mathf.Max(0,(int)(voiceScroll.y/44)-1), last=Mathf.Min(visible.Length,first+(int)(height/44)+3);
            for(int i=first;i<last;i++)
            {
                var row=visible[i]; float y=i*44;
                GUI.Label(new Rect(0,y,width-225,42),row.Trigger+"\n"+row.Name);
                GUI.enabled=row.Clip!=null;
                if(GUI.Button(new Rect(width-218,y+6,78,28),"Preview"))
                {
                    if(voicePreviewSource==null) { voicePreviewSource=gameObject.AddComponent<AudioSource>(); voicePreviewSource.playOnAwake=false; voicePreviewSource.spatialBlend=0; voicePreviewSource.ignoreListenerPause=true; }
                    voicePreviewSource.Stop(); voicePreviewSource.clip=row.Clip; voicePreviewSource.volume=master.Value; voicePreviewSource.Play();
                }
                GUI.enabled=voiceHooksReady;
                bool blocked=blockedVoices.Contains(row.Key);
                if(GUI.Button(new Rect(width-135,y+6,87,28),blocked?"Unblock":"Block")) SaveVoiceBlock(row.Key,!blocked);
                GUI.enabled=true;
            }
            GUI.EndScrollView();
            GUI.Label(new Rect(12,voiceWindow.height-27,width-24,24),"Saved automatically. Ordinary speech is unchanged. No subtitles available: identify lines by preview.");
            GUI.DragWindow(new Rect(0,0,width-40,25));
        }
    }
}
