using System;
using System.IO;
using UnityEngine;
namespace CustomSoundtrack
{
    public sealed partial class Plugin
    {
        public enum PlayerSkin { AdikNew, Adik, BlackNew, Black, BlueNew, Blue, Dragon, GreenNew, Green, RedNew, Red, WhiteNew, White, WhitePat, YellowNew, Yellow, Autumn, BlackPat, DPM, EMR, Leather, M81, Skull }
        private const float PlayerSkinHeight = 1008f;
        private const float PlayerSkinWidth = 450f / 768f * PlayerSkinHeight;
        private PlayerSkin loadedSkin;
        private Texture2D playerShell, playerHover, playerPressed, playerSelection, playerSearchBack;
        private void PreparePlayerArtwork()
        {
            if (playerShell != null && loadedSkin == playerSkin.Value) return;
            if (playerShell != null) Destroy(playerShell);
            playerShell = null;
            using (var stream = typeof(Plugin).Assembly.GetManifestResourceStream("CustomSoundtrack.FieldPlayer" + playerSkin.Value + ".png"))
            {
                if (stream == null) throw new InvalidDataException("Embedded FieldPlayer.png is missing.");
                using (var memory = new MemoryStream())
                {
                    stream.CopyTo(memory);
                    var texture = new Texture2D(2, 2, TextureFormat.RGBA32, false);
                    try
                    {
                        if (!ImageConversion.LoadImage(texture, memory.ToArray(), true))
                            throw new InvalidDataException("Cannot decode embedded FieldPlayer.png.");
                        float aspectRatio = (float)texture.width / texture.height;
			if (aspectRatio < 440f / 768f || aspectRatio > 460f / 768f)
    			throw new InvalidDataException("Player artwork proportions do not match its control map.");
                        texture.hideFlags = HideFlags.HideAndDontSave;
                        texture.wrapMode = TextureWrapMode.Clamp;
                        texture.filterMode = FilterMode.Bilinear;
                        playerShell = texture; loadedSkin = playerSkin.Value;
                    }
                    catch { Destroy(texture); throw; }
                }
            }
            if (playerHover != null) return;
            playerHover = PlayerTint(new Color(0.75f, 0.85f, 0.53f, 0.13f));
            playerPressed = PlayerTint(new Color(0, 0, 0, 0.25f));
            playerSelection = PlayerTint(new Color(0.5f, 0.7f, 0.31f, 0.24f));
            playerSearchBack = PlayerTint(new Color(0.02f, 0.04f, 0.02f, 0.60f));
        }
        private static Texture2D PlayerTint(Color color)
        {
            var texture = new Texture2D(1, 1, TextureFormat.RGBA32, false);
            texture.hideFlags = HideFlags.HideAndDontSave;
            texture.SetPixel(0, 0, color); texture.Apply(false, true);
            return texture;
        }
        private void DestroyPlayerArtwork()
        {
            DestroyPlayerControlTheme();
            foreach (var texture in new[] { playerShell, playerHover, playerPressed, playerSelection, playerSearchBack })
                if (texture != null) Destroy(texture);
        }
    }
}
