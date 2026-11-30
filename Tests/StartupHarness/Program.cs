using System;
using System.Collections.Generic;
using System.Linq;
namespace CustomSoundtrack {
 enum MusicKind { None,MainMenu }
 public sealed partial class Plugin {
  class Setting<T>{public T Value; public Setting(T v){Value=v;}}
  class Asset{public string File;public object Clip=null;}
  class Channel{public List<Asset> Tracks=new();public int PendingIndex=-1,Index=-1;public float FadeInSeconds=2;}
  class State{public bool InRaid;public MusicKind Outcome=MusicKind.None,Desired=MusicKind.MainMenu; public MusicKind Select(double n,bool m,bool h)=>Desired;}
  class Log{public List<string> Messages=new();public void LogInfo(string s)=>Messages.Add(s);}
  Setting<bool> debug=new(true);Setting<float> startupDelay=new(3);
  static double Now;double menuShownAt=0;bool menuAllowed=true,startupApplied=true,startupTemporary;
  State state=new();object gui=new();bool hideout;Log Logger=new();Random random=new(123);
  Dictionary<MusicKind,Channel> channels=new(){{MusicKind.MainMenu,new()}};int queued;
  object Read(object o,string key)=>hideout;
  bool Valid(object c)=>c!=null;
  void QueueTrackIndex(MusicKind k,int i){queued++;channels[k].PendingIndex=i;}
  static void Check(bool ok,string m){if(!ok)throw new Exception(m);}
  static Plugin Make(int n){Now=.1;var p=new Plugin();for(int i=0;i<n;i++)p.channels[MusicKind.MainMenu].Tracks.Add(new Asset{File=i+".mp3"});return p;}
  public static void Main(){
   foreach(int n in new[]{1,70,1000}){var p=Make(n);p.PrepareMenuStartup();p.PrepareMenuStartup();Check(p.queued==1,"one selected file only at playlist size "+n);Check(p.menuWarmSelection,"preserve initial selection");Check(p.MenuDelayPending,"delay still gates playback");var c=p.channels[MusicKind.MainMenu];Now=2.9;p.RecordMenuReady(c.Tracks[c.PendingIndex]);Now=3;p.LogMenuDelay();p.LogStartupPlayback(MusicKind.MainMenu);Check(p.Logger.Messages.Any(x=>x.Contains("readyWithinDelay=True")&&x.Contains("extraWaitSeconds=0.000")),"ready before timer");}
   var late=Make(70);late.PrepareMenuStartup();Now=3;late.LogMenuDelay();Check(late.Logger.Messages.Last().Contains("selectedTrackReady=False"),"late decode at deadline");Now=3.5;late.RecordMenuReady(late.channels[MusicKind.MainMenu].Tracks[late.channels[MusicKind.MainMenu].PendingIndex]);late.LogStartupPlayback(MusicKind.MainMenu);Check(late.Logger.Messages.Last().Contains("readyWithinDelay=False")&&late.Logger.Messages.Last().Contains("extraWaitSeconds=0.500"),"late result measured");
   var chosen=Make(70);chosen.startupTemporary=true;chosen.channels[MusicKind.MainMenu].PendingIndex=0;chosen.PrepareMenuStartup();Check(chosen.queued==0&&chosen.channels[MusicKind.MainMenu].PendingIndex==0,"explicit startup choice preserved");
   var silent=Make(70);silent.state.Desired=MusicKind.None;silent.PrepareMenuStartup();Check(silent.queued==0,"silence respected");var empty=Make(0);empty.PrepareMenuStartup();Check(empty.queued==0,"empty playlist");
   var raid=Make(70);raid.state.InRaid=true;raid.PrepareMenuStartup();Check(raid.queued==0,"raid respected");var h=Make(70);h.hideout=true;h.PrepareMenuStartup();Check(h.queued==0,"hideout respected");var noMenu=Make(70);noMenu.menuAllowed=false;noMenu.PrepareMenuStartup();Check(noMenu.queued==0,"inactive menu");
   var zero=Make(1);zero.startupDelay.Value=0;Check(!zero.MenuDelayPending,"zero delay");
   var quiet=Make(1);quiet.debug.Value=false;quiet.PrepareMenuStartup();quiet.LogMenuDelay();Check(quiet.Logger.Messages.Count==0,"master debug switch controls all timing logs");
   Console.WriteLine("PASS: actual StartupTiming controller with simulated clock/channels: 1/70/1000 filenames, one selection, early/late/zero delay, explicit track, silence, empty, raid/hideout/menu guards and debug-off. No real audio decode or disk performance simulated.");
  }
 }
}
