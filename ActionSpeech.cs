using System;
using System.Linq;
using System.Reflection;
using System.Collections.Generic;
using BepInEx.Configuration;
using HarmonyLib;
namespace CustomSoundtrack
{
    public sealed partial class Plugin
    {
        private ConfigEntry<float> actionCooldown;
        private string pendingAction;
        private object actionOwner;
        private double pendingActionUntil, nextActionSpeech;
        private readonly Dictionary<Type,MethodInfo> actionSayMethods=new Dictionary<Type,MethodInfo>();
        private static readonly Dictionary<Type,MethodInfo> reloadChecks=new Dictionary<Type,MethodInfo>();
        private void InstallAutomaticSpeech()
        {
            try
            {
                var firearm=AccessTools.TypeByName("EFT.Player+FirearmController");
                if(firearm==null) throw new MissingMemberException("EFT.Player.FirearmController");
                int count=0;
                var reloads=new[]{"ReloadMag","QuickReloadMag","ReloadWithAmmo","ReloadBarrels","ReloadCylinderMagazine","ReloadGrenadeLauncher"};
                foreach(var type in AppDomain.CurrentDomain.GetAssemblies().SelectMany(Types).Where(t=>firearm.IsAssignableFrom(t) && !t.ContainsGenericParameters))
                    foreach(var method in AccessTools.GetDeclaredMethods(type).Where(m=>!m.IsAbstract && !m.ContainsGenericParameters))
                    {
                        if(reloads.Contains(method.Name)) { Patch(method,nameof(AutomaticReload)); count++; }
                        else if(method.Name=="DryShot" && method.GetParameters().Length==2) { Patch(method,nameof(AutomaticEmpty)); count++; }
                    }
                Logger.LogInfo("Automatic action speech hooks: "+count+" (reload operations and dry shots).");
            }
            catch(Exception ex) { Logger.LogWarning("Automatic action speech hooks unavailable: "+ex.Message); }
        }
       private object pendingMagazineCheck;

private static void AutomaticReload(object __instance, MethodBase __originalMethod)
{
    if (!OwnedController(__instance)) return;

    var p = instance;
    if (!p.reloadSpeech.Value || Now < p.nextActionSpeech) return;

    try
    {
        var type = __instance.GetType();
        if (!reloadChecks.TryGetValue(type, out var check))
        {
            check = AccessTools.Method(type, "IsInReloadOperation", Type.EmptyTypes);
            reloadChecks[type] = check;
        }

        if (check == null) return;

        if (check.Invoke(__instance, null) is bool active && active)
        {
            p.pendingMagazineCheck = null;
            p.QueueActionSpeech("OnWeaponReload");
            return;
        }

        if (__originalMethod.Name == "ReloadMag" &&
            !ReferenceEquals(p.pendingMagazineCheck, __instance))
        {
            p.pendingMagazineCheck = __instance;
            p.StartCoroutine(p.WaitForMagazineReload(__instance, check));
        }
    }
    catch (Exception ex)
    {
        if (p.injuryDebug.Value)
            p.Logger.LogWarning("Reload speech trigger: " + ex.Message);
    }
}

private System.Collections.IEnumerator WaitForMagazineReload(
    object controller, MethodInfo check)
{
    double deadline = Now + 1.0;

    while (Now < deadline)
    {
        yield return null;

        if (!ReferenceEquals(pendingMagazineCheck, controller)) yield break;
        if (!enabledSetting.Value || !state.InRaid || !OwnedController(controller))
            break;

        bool active;
        try
        {
            active = check.Invoke(controller, null) is bool value && value;
        }
        catch (Exception ex)
        {
            if (injuryDebug.Value)
                Logger.LogWarning("Normal reload state check failed: " + ex.Message);
            break;
        }

        if (!active) continue;

        pendingMagazineCheck = null;
        if (injuryDebug.Value)
            Logger.LogInfo("Normal magazine reload confirmed after method return.");
        QueueActionSpeech("OnWeaponReload");
        yield break;
    }

    if (ReferenceEquals(pendingMagazineCheck, controller))
    {
        pendingMagazineCheck = null;
        if (injuryDebug.Value)
            Logger.LogInfo("Normal magazine reload never entered reload state within 1 second.");
    }
}
        private static void AutomaticEmpty(object __instance)
        { if(OwnedController(__instance)) instance.QueueActionSpeech("OnOutOfAmmo"); }
        private void QueueActionSpeech(string phrase)
        {
            if(!PlayerAudioRules.AllowPhrase(true,phrase,reloadSpeech.Value,emptySpeech.Value) || Now<nextActionSpeech) return;
            // Native override/base chains can report the same action more than once.
            if(pendingAction==phrase && ReferenceEquals(actionOwner,localPlayer)) return;
            pendingAction=phrase; actionOwner=localPlayer; pendingActionUntil=Now+3;
            if(injuryDebug.Value) Logger.LogInfo("Action speech queued: "+phrase);
        }
        private void UpdateActionSpeech()
        {
            if(!enabledSetting.Value || !state.InRaid || !ReferenceEquals(actionOwner,localPlayer) || Now>pendingActionUntil)
            { pendingAction=null; actionOwner=null; return; }
            if(pendingAction==null || Now<nextActionSpeech) return;
            if(!PlayerAudioRules.AllowPhrase(true,pendingAction,reloadSpeech.Value,emptySpeech.Value)) { pendingAction=null; return; }
            try
            {
                if(!(Read(Read(localPlayer,"HealthController"),"IsAlive") is bool alive) || !alive) { pendingAction=null; return; }
                if(Read(Read(localPlayer,"Speaker"),"Speaking") is bool speaking && speaking) return;
                var type=localPlayer.GetType();
                if(!actionSayMethods.TryGetValue(type,out var say))
                    actionSayMethods[type]=say=type.GetMethods().FirstOrDefault(m=>m.Name=="Say" && m.GetParameters().Length==6 && m.GetParameters()[0].ParameterType.Name=="EPhraseTrigger");
                if(say==null) throw new MissingMethodException("Native Say");
                string phrase=pendingAction; pendingAction=null;
                var pars=say.GetParameters();
                SayAutomatic(say,new object[]{Enum.Parse(pars[0].ParameterType,phrase),true,0f,Enum.ToObject(pars[3].ParameterType,0),100,false});
                nextActionSpeech=Now+actionCooldown.Value;
                if(injuryDebug.Value) Logger.LogInfo("Action speech requested: "+phrase+" using selected native voice.");
            }
            catch(Exception ex) { pendingAction=null; nextActionSpeech=Now+5; Logger.LogWarning("Action speech request failed: "+ex.Message); }
        }
    }
}
