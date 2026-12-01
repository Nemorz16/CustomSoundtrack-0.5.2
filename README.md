Changes:

Fixed: Upon starting SPT for the first time, the Main Menu folder will now load one randomly selected track, and play this whilst it is still caching the rest of the folder, preventing a delay in playing.
This was tested with 8 tracks, then with 67 tracks at nearly 4gb with the first track being loaded prior to the DelayStartup time of 3 seconds, and played the Main Menu music as soon as DelayStartup time had passed with no further delay.
For larger collections of music, I recommend using .mp3 as this fix is not a guarantee that there will be no delays if this folder is large enough.

Added SkinStudio for anyone wishing to customize, and to make my life easier for future customization.

Added: 2 more Skins; Dragon and WhitePat.

Fixed: SkinStudio edits such as Hover and Selected only migrating the changes for your last selected skin. All skins are now separated and working independently of one another.

Fixed: A few skins still had a background, matched transparency.

Edit: Went through each of the skins to make the themes match better.

Fixed: Field Player Overlay, double clicking when BGM tracks are selected now work as intended. Wait for the fade. If BGM is disabled in the F12 BepInEx menu, this will have to be enabled first.

Fixed: Red and RedNew overlays on 01/12/2026 at 03:06. Both still had backgrounds, fixed and uploaded the new install as well as replaced these in the assets folder.

Added: Preview voicelines, visible when you open the Field Player and the Debug menu is enabled. You can now block certain voicelines for automatic voicelines when injured or reloading. Saved list is available at 'BepInEx/config/CustomSoundtrack.VoiceBlacklist.txt'. Preview voicelines will only show the voicelines available for the voice you selected when you started your character.

Added: Readme 0.5.2.txt. Less confusing guide to creating a custom skin and installing this mod.



Installation:

Close your game, SPT Launcher and SPT Server.

Simply extract the BepInEx folder from the .zip file into your SPT folder (e.g. E:\SPT) containing SPT Launcher and SPT Server. Merge the folders and replace CustomSoundtrack.dll.
If you already have a previous install, this will not remove any music/sound files you already have, but will replace the .dll to version 0.5.2.
Existing keybinds, volumes and other configuration values should remain. Confirm installation by pressing F12 in-game, the version should read 0.5.2.


Skin Configuration:

Press F12 when loaded into the game. You can do this from Main Menu, Hideout or Raid. Scroll down to "Custom Soundtrack", check the version matches 0.5.2.
Make any necessary changes you require, there are brief descriptions on each setting. Use Debug only if something is not working and you require a log or wish to have an announcement on screen for menu sounds, loading times etc.


Skin Editing: (Do not recopy PlayerArtwork.cs or PlayerUI.cs each time you only make a style change.)

Visit the GitHub at: 
Download all the source files, extract to a folder of your choosing.
Open SkinStudio folder.
Open index.html. This will open an editor in your default browser. It will only list currently selected skins.
Backup your old Source folder somewhere outside the new Source folder.
Copy your newer 'FieldPlayer*.png' files from the old 'Source\Assets" into the new 'Source\Assets"
You can edit the behaviour of each skin in this browser editor.
Click 'Save presets'. This will download a .json file for backup.
Click 'Download PlayerTextThemes.cs'.
Rename your old 'PlayerTextThemes.cs' to 'PlayerTextThemes.cs.bak' and copy your new one over to replace.


Skin Customization:

In SkinStudio folder, open the included template .psd files (also included in .png format for any other photo editor, but keep the sizes consistent with existing skins; 960x1639). If you use a completely different skin size, the text overlays will not match. This requires an overhaul of code and I will not help people with this. Included are the Screen cuts and dimensions, as well as a White template Case cut.

Make your edits however your editor allows and make the changes you require, export as .png retaining the size and dimensions. Copy this .png file to your 'Source\Assets' folder.

Open 'PlayerArtwork.cs', find 'public enum PlayerSkin'. You will see all the default skins are separated e.g. Adiknew, Adik and the final being Skull which is not closed with a comma. The last skin must not have a comma after it, as it will be expecting another name.

It should look something like this "public enum PlayerSkin { AdikNew, Adik, BlackNew, Black, BlueNew, Blue, Dragon, GreenNew, Green, RedNew, Red, WhiteNew, White, WhitePat, YellowNew, Yellow, Autumn, BlackPat, DPM, EMR, Leather, M81, Skull, MySkin }" (Always add your custom skins to the END of this field, do not attempt to alphabetize as this will ruin its order)

Open 'CustomSoundtrack.csproj', find '<EmbeddedResource>'. Copy any one line e.g. "<EmbeddedResource Include="Assets/FieldPlayerSkull.png" LogicalName="CustomSoundtrack.FieldPlayerSkull.png" />" and paste it at the bottom. Rename "FieldPlayerSkull.png" in both sections to "FieldPlayerMySkin.png". Save and close.

Now open SkinStudio index.html. Load your custom PNG into the editor for previewing. Select "Load presets" using your saved .json file. Create your edits and follow the instructions for "Editing Skins" in this guide.


Publishing your changes:

Close SPT.
Open your new 'Source' folder.
Click in the address bar, type 'powershell' and press enter.
Copy- powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\Build.ps1 -SptRoot "E:\SPT" -Install
Paste into the terminal, press enter. If it states "Build succeeded", it will have overridden your previous .dll. Change "E:\SPT" to your main directory which includes SPT.Launcher and SPT.Server files.
This will automatically create a backup of your previous file.

A compatible .NET SDK is necessary for compiling.








