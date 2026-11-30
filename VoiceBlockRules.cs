using System;
using System.Collections.Generic;
using System.Text;
namespace CustomSoundtrack
{
    public static class VoiceBlockRules
    {
        public static string Key(string voice,string trigger,string clip)
            => Encode(voice)+"|"+Encode(trigger)+"|"+Encode(clip);
        private static string Encode(string text) => Convert.ToBase64String(Encoding.UTF8.GetBytes(text??""));
        public static bool ShouldFilter(bool ownSpeaker,bool automatic,bool allSpeech)
            => ownSpeaker && (automatic || allSpeech);
        public static HashSet<string> Parse(IEnumerable<string> lines)
        {
            var result=new HashSet<string>(StringComparer.Ordinal);
            foreach(var line in lines)
            {
                if(string.IsNullOrWhiteSpace(line) || line.StartsWith("#")) continue;
                var parts=line.Trim().Split('|');
                if(parts.Length!=3) continue;
                try { foreach(var part in parts) Convert.FromBase64String(part); result.Add(line.Trim()); }
                catch(FormatException) { }
            }
            return result;
        }
    }
}
