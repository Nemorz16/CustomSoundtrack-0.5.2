using System;
using System.Linq;
using System.Reflection;
using BepInEx.Configuration;
using HarmonyLib;
namespace CustomSoundtrack
{
    public sealed partial class Plugin
    {
        private ConfigEntry<float> lootingVolume;
	private ConfigEntry<float> breathingVolume;
        private ConfigEntry<bool> reloadSpeech, emptySpeech;
        private static FieldInfo searchCoroutinePlayer;
        private bool searchAudioFaulted, calloutControlFaulted;
        [ThreadStatic] private static int localSearchDepth;
        [ThreadStatic] private static int localItemSoundDepth;
        private float LootGain => enabledSetting.Value ? master.Value * lootingVolume.Value : 1f;
      private void ConfigurePlayerAudio()
{
    ownFootsteps = FloatSetting("Player Audio", "OwnFootsteps", 1, 0, 2,
        "Your footstep volume. 1 = normal. 0 = silent.");

    otherFootsteps = FloatSetting("Player Audio", "OtherFootsteps", 1, 0, 2,
        "Footstep volume for other players, scavs and bosses. 1 = normal. 0 = silent.");

    actionCooldown = FloatSetting("Player Audio", "ActionCooldownSeconds", 8, 1, 60,
        "Minimum gap between reload and out-of-ammo announcements. Independent of injury cooldown.");

    lootingVolume = FloatSetting("Player Audio", "LootingVolume", 1, 0, 2,
        "Your searching, rummaging and in-raid inventory item sounds. 1 = normal. 0 = silent.");

    breathingVolume = FloatSetting("Player Audio", "BreathingVolume", 1, 0, 2,
        "Your character's audible breathing. 1 = normal. 0 = silent.");

    reloadSpeech = Config.Bind("Player Audio", "ReloadSpeech", true,
        "Announce normal and quick reloads using your selected voice.");

    emptySpeech = Config.Bind("Player Audio", "OutOfAmmoSpeech", true,
        "Announce an empty-weapon trigger pull using your selected voice.");
}
        private void InstallPlayerAudio()
        {
            InstallAutomaticSpeech();
            InstallFootstepAudio();
	    InstallBreathingVolume();
            var player=AccessTools.TypeByName("EFT.Player");
            if(player==null) { Logger.LogWarning("Player audio hooks unavailable: EFT.Player missing."); return; }
            try
            {
                // Scope the game's original search loop, rather than changing shared settings or scanning audio sources.
                var loop=Types(player.Assembly).Single(t=>t.Name=="CG_SupportAudioSourceCoroutine");
                searchCoroutinePlayer=AccessTools.Field(loop,"player_0") ?? throw new MissingFieldException("search coroutine player");
                harmony.Patch(AccessTools.Method(loop,"MoveNext"),
                    prefix:new HarmonyMethod(typeof(Plugin),nameof(BeginLocalSearch)),
                    finalizer:new HarmonyMethod(typeof(Plugin),nameof(EndLocalSearch)));
                Patch(AccessTools.Method(AccessTools.TypeByName("PointOfViewSoundVolumeData"),"GetVolume"),nameof(ScaleSearchVolume));
                var ui=AccessTools.TypeByName("EFT.UI.GUISounds");
                foreach(var method in AccessTools.GetDeclaredMethods(ui).Where(m=>m.Name=="PlayItemSound"))
                    harmony.Patch(method,prefix:new HarmonyMethod(typeof(Plugin),nameof(BeginLocalItemSound)),finalizer:new HarmonyMethod(typeof(Plugin),nameof(EndLocalItemSound)));
                Patch(AccessTools.Method(ui,"GetCommonSoundsVolume"),nameof(ScaleItemVolume));
                Logger.LogInfo("Player looting-volume hooks installed.");
            }
            catch(Exception ex) { Logger.LogWarning("Looting volume hook unavailable; native audio retained: "+ex.Message); }
            try
            {
                // Include Fika overrides to suppress the phrase before its replication path as well as native playback.
                int count=0;
                foreach(var t in AppDomain.CurrentDomain.GetAssemblies().SelectMany(Types).Where(t=>!t.ContainsGenericParameters && player.IsAssignableFrom(t)))
                    foreach(var m in AccessTools.GetDeclaredMethods(t).Where(m=>m.Name=="Say" && !m.IsAbstract && m.GetParameters().Length==6 && m.GetParameters()[0].ParameterType.Name=="EPhraseTrigger"))
                    { Patch(m,nameof(FilterPlayerCallout),true); count++; }
                if(count==0) throw new MissingMethodException("Player.Say");
                Logger.LogInfo("Player callout controls installed: "+count+" native/Fika methods.");
            }
            catch(Exception ex) { Logger.LogWarning("Player callout controls unavailable; native speech retained: "+ex.Message); }
        }
        private struct BreathVolumeState
{
    public object Clip;
    public FieldInfo Field;
    public float Original;
}

private void InstallBreathingVolume()
{
    try
    {
        var playerType = AccessTools.TypeByName("Fika.Core.Main.Players.FikaPlayer")
                         ?? AccessTools.TypeByName("EFT.Player");
        var method = AccessTools.Method(playerType, "OnPhraseTold");
        if (method == null)
            throw new MissingMethodException("Player.OnPhraseTold");

        harmony.Patch(method,
            prefix: new HarmonyMethod(typeof(Plugin), nameof(BeginBreathVolume)),
            finalizer: new HarmonyMethod(typeof(Plugin), nameof(EndBreathVolume)));

        Logger.LogInfo("Breathing volume hook: " + method.DeclaringType.FullName
                       + "." + method.Name);
    }
    catch (Exception ex)
    {
        Logger.LogWarning("Breathing volume hook unavailable: " + ex.Message);
    }
}

private static void BeginBreathVolume(
    object __instance, object __0, object __1, out BreathVolumeState __state)
{
    __state = default;
    var p = instance;
    if (p == null || !p.enabledSetting.Value || __1 == null) return;
    if (!ReferenceEquals(__instance, p.localPlayer)) return;

    string trigger = __0?.ToString();
    if (trigger != "OnBreath" && trigger != "Exhausted" && trigger != "Dehydrated")
        return;

    var field = AccessTools.Field(__1.GetType(), "Volume");
    if (field == null || field.FieldType != typeof(float))
    {
        if (p.injuryDebug.Value)
            p.Logger.LogWarning("Breathing clip has no float Volume field: "
                                + __1.GetType().FullName);
        return;
    }

    float original = (float)field.GetValue(__1);
    float gain = p.master.Value * p.breathingVolume.Value;
    float adjusted = original * gain;

    if (p.injuryDebug.Value)
        p.Logger.LogInfo($"Breathing volume: {trigger}, slider={p.breathingVolume.Value}, "
                         + $"clip={original} -> {adjusted}");

    if (gain == 1f) return;

    __state = new BreathVolumeState { Clip = __1, Field = field, Original = original };
    field.SetValue(__1, adjusted);
}

private static void EndBreathVolume(BreathVolumeState __state)
{
    if (__state.Field != null)
        __state.Field.SetValue(__state.Clip, __state.Original);
}
private static void BeginLocalSearch(object __instance,out int __state)
        {
            __state=localSearchDepth;
            var p=instance;
            if(p==null || !p.enabledSetting.Value || p.searchAudioFaulted) return;
            try
            {
                var owner=searchCoroutinePlayer.GetValue(__instance);
                if(Read(owner,"IsYourPlayer") is bool local && local) localSearchDepth++;
            }
            catch(Exception ex) { p.searchAudioFaulted=true; p.Logger.LogWarning("Search volume reverted to native: "+ex.Message); }
        }
        private static void EndLocalSearch(int __state) { localSearchDepth=__state; }
        private static void ScaleSearchVolume(ref float __result)
        { var p=instance; if(p!=null && localSearchDepth>0) __result*=p.LootGain; }
        private static void BeginLocalItemSound(out int __state)
        {
            __state=localItemSoundDepth;
            var p=instance;
            if(p!=null && p.enabledSetting.Value && p.state.InRaid) localItemSoundDepth++;
        }
        private static void EndLocalItemSound(int __state) { localItemSoundDepth=__state; }
        private static void ScaleItemVolume(ref float __result)
        { var p=instance; if(p!=null && localItemSoundDepth>0) __result*=p.LootGain; }
        private static bool FilterPlayerCallout(object __instance,object __0)
        {
            var p=instance;
            if(p==null || !p.enabledSetting.Value || p.calloutControlFaulted) return true;
            try
            {
                bool local=Read(__instance,"IsYourPlayer") is bool own && own;
                return PlayerAudioRules.AllowPhrase(local,__0?.ToString(),p.reloadSpeech.Value,p.emptySpeech.Value);
            }
            catch(Exception ex) { p.calloutControlFaulted=true; p.Logger.LogWarning("Callout controls reverted to native: "+ex.Message); return true; }
        }
    }
}
