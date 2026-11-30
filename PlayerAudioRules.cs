namespace CustomSoundtrack
{
    public static class PlayerAudioRules
    {
        public static bool AllowPhrase(bool local,string phrase,bool reload,bool empty)
            => !local || (phrase=="OnWeaponReload" ? reload : phrase=="OnOutOfAmmo" ? empty : true);
    }
}
