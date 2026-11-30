using System;
using BepInEx.Configuration;

namespace CustomSoundtrack
{
    public sealed partial class Plugin
    {
        private ConfigEntry<float> ownFootsteps, otherFootsteps;

        private float StepGain(object owner)
        {
            if (!enabledSetting.Value || owner == null) return 1f;

            bool isOwnPlayer = Read(owner, "IsYourPlayer") is bool own && own;
            float volume = isOwnPlayer ? ownFootsteps.Value : otherFootsteps.Value;
            return master.Value * volume;
        }

        private void InstallFootstepAudio()
        {
            OptionalHook(
                "EFT.Player",
                "CalculateMovementVolumeDefaultMultiplier",
                nameof(ScalePlayerMovement));

            OptionalHook(
                "EFT.NextObservedPlayer.ObservedPlayerAudioController",
                "CalculateMovementVolumeDefaultMultiplier",
                nameof(ScaleObservedMovement));
        }

        private static bool IsFootfall(object movementState)
        {
            int state = Convert.ToInt32(movementState);
            return state == 1 || state == 2 || state == 6;
        }

        private static void ScalePlayerMovement(
            object __instance, object __0, ref float __result)
        {
            var p = instance;
            if (p == null || !IsFootfall(__0)) return;

            __result *= p.StepGain(__instance);
        }

        private static void ScaleObservedMovement(object __0, ref float __result)
        {
            var p = instance;
            if (p == null || !p.enabledSetting.Value || !IsFootfall(__0)) return;

            __result *= p.master.Value * p.otherFootsteps.Value;
        }
    }
}