using System;
using System.Collections.Generic;
using UnityEngine;
namespace CustomSoundtrack
{
    public sealed partial class Plugin
    {
        private enum TextArea { Screen, Body, Volume }
        // Original preserves native title/volume boldness; for outlines it follows the text.
        private enum PlayerTextFontStyle { Original, Normal, Bold, Italic, BoldItalic }
        // EDIT THE GROUPS BELOW. Leave the drawing code underneath unchanged.
        // null = inherit the previous matching group's value, or the shared default.
        // A skin may be in several groups: later non-null settings win.
        // Your original group order, memberships and colour choices are preserved.
        // For example, Autumn/Yellow/YellowNew ultimately use yellow Volume below.
        //
        // Colour formats:
        //   Color.white
        //   new Color(.12f, .15f, .10f)                 // RGB values from 0 to 1
        //   new Color(167f / 255f, 152f / 255f, 127f / 255f) // Photoshop R, G, B
        // Always include "new Color" before a parenthesised RGB value.
        // Separate settings with commas. Each group ends with }, and the list with };
        // These settings affect drawn text, not lettering baked into a skin PNG.
        private sealed class SkinTextGroup
        {
            public PlayerSkin[] Skins;
            public Color? Screen=null, Dim=null, Title=null, Playlist=null, Selected=null, Body=null, Volume=null, Search=null;
            // Playlist rows: colours and independent opacity (0 transparent, 1 opaque).
            public Color? Hover=null, NormalBackground=null, HoverBackground=null, SelectedBackground=null;
            public float? NormalBackgroundOpacity=null, HoverBackgroundOpacity=null, SelectedBackgroundOpacity=null;
            public bool? Outline=null;
            public Color? OutlineColor=null;
            // Non-text controls; null retains the default or prior matching group.
            public Color? SliderTrack=null, SliderThumb=null, ProgressFill=null, ProgressTrack=null;
            public Color? ScrollArrow=null, ScrollbarTrack=null, ScrollbarThumb=null;
            // Skin Studio 1.1 fields. null inherits a prior group/default.
            public PlayerTextFontStyle? CasingFontStyle=null, ScreenFontStyle=null;
            public PlayerTextFontStyle? CasingOutlineFontStyle=null, ScreenOutlineFontStyle=null;
            public bool? CasingOutline=null, ScreenOutline=null;
            public Color? CasingOutlineColor=null, ScreenOutlineColor=null;
            // Base-pixel radius, clamped to 0..4 and scaled with the player.
            public float? CasingOutlineWidth=null, ScreenOutlineWidth=null;
        }
        private static readonly SkinTextGroup[] SkinTextGroups = {
            new SkinTextGroup {
                Skins = new[] {
                    PlayerSkin.Adik, PlayerSkin.AdikNew, PlayerSkin.Black,
                    PlayerSkin.BlackNew
                },
                // Casing: mode button and category label.
                Body = new Color(255f / 255f, 255f / 255f, 255f / 255f),
                // Casing: volume percentage.
                Volume = new Color(255f / 255f, 255f / 255f, 255f / 255f),
                // Screens: time readout and general messages.
                Screen = new Color(255f / 255f, 255f / 255f, 255f / 255f),
                // Screens: status, counter and search placeholder.
                Dim = new Color(255f / 255f, 255f / 255f, 255f / 255f),
                // Screens: current song title.
                Title = new Color(255f / 255f, 255f / 255f, 255f / 255f),
                // Screens: unselected tracks.
                Playlist = new Color(214f / 255f, 214f / 255f, 214f / 255f),
                // Screens: selected track.
                Selected = new Color(166f / 255f, 166f / 255f, 166f / 255f),
                // Screens: typed search text (no outline).
                Search = new Color(255f / 255f, 255f / 255f, 255f / 255f),
                Hover = new Color(166f / 255f, 166f / 255f, 166f / 255f),
                NormalBackground = new Color(0f / 255f, 0f / 255f, 0f / 255f),
                HoverBackground = new Color(0f / 255f, 0f / 255f, 0f / 255f),
                SelectedBackground = new Color(0f / 255f, 0f / 255f, 0f / 255f),
                NormalBackgroundOpacity = 0.00f,
                HoverBackgroundOpacity = 0.00f,
                SelectedBackgroundOpacity = 0.00f,
                // Volume and seek sliders.
                SliderTrack = new Color(0f / 255f, 0f / 255f, 0f / 255f),
                // Volume and seek sliders.
                SliderThumb = new Color(214f / 255f, 214f / 255f, 214f / 255f),
                // Played portion.
                ProgressFill = new Color(214f / 255f, 214f / 255f, 214f / 255f),
                // Unplayed portion.
                ProgressTrack = new Color(69f / 255f, 69f / 255f, 69f / 255f),
                // Up/down chevrons.
                ScrollArrow = new Color(214f / 255f, 214f / 255f, 214f / 255f),
                // Playlist scroll gutter.
                ScrollbarTrack = new Color(41f / 255f, 41f / 255f, 41f / 255f),
                // Playlist scroll thumb.
                ScrollbarThumb = new Color(214f / 255f, 214f / 255f, 214f / 255f),
            
                // Casing text and independent outline.
                CasingFontStyle = PlayerTextFontStyle.Normal,
                CasingOutline = true,
                CasingOutlineColor = new Color(0f / 255f, 0f / 255f, 0f / 255f),
                CasingOutlineWidth = 0.75f,
                CasingOutlineFontStyle = PlayerTextFontStyle.Normal,
            
                // Screen text and independent outline.
                ScreenFontStyle = PlayerTextFontStyle.Original,
                ScreenOutline = false,
                ScreenOutlineColor = new Color(0f / 255f, 0f / 255f, 0f / 255f),
                ScreenOutlineWidth = 1.00f,
                ScreenOutlineFontStyle = PlayerTextFontStyle.Original,
            },
        
            new SkinTextGroup {
                Skins = new[] {
                    PlayerSkin.Autumn
                },
                // Casing: mode button and category label.
                Body = new Color(250f / 255f, 254f / 255f, 11f / 255f),
                // Casing: volume percentage.
                Volume = new Color(250f / 255f, 254f / 255f, 11f / 255f),
                // Screens: time readout and general messages.
                Screen = new Color(250f / 255f, 254f / 255f, 11f / 255f),
                // Screens: status, counter and search placeholder.
                Dim = new Color(250f / 255f, 254f / 255f, 11f / 255f),
                // Screens: current song title.
                Title = new Color(250f / 255f, 254f / 255f, 11f / 255f),
                // Screens: unselected tracks.
                Playlist = new Color(250f / 255f, 254f / 255f, 11f / 255f),
                // Screens: selected track.
                Selected = new Color(250f / 255f, 254f / 255f, 11f / 255f),
                // Screens: typed search text (no outline).
                Search = new Color(250f / 255f, 254f / 255f, 11f / 255f),
                Hover = new Color(0f / 255f, 0f / 255f, 0f / 255f),
                NormalBackground = new Color(0f / 255f, 0f / 255f, 0f / 255f),
                HoverBackground = new Color(56f / 255f, 56f / 255f, 56f / 255f),
                SelectedBackground = new Color(0f / 255f, 0f / 255f, 0f / 255f),
                NormalBackgroundOpacity = 0.00f,
                HoverBackgroundOpacity = 0.00f,
                SelectedBackgroundOpacity = 0.00f,
                // Volume and seek sliders.
                SliderTrack = new Color(51f / 255f, 51f / 255f, 51f / 255f),
                // Volume and seek sliders.
                SliderThumb = new Color(250f / 255f, 254f / 255f, 11f / 255f),
                // Played portion.
                ProgressFill = new Color(250f / 255f, 254f / 255f, 11f / 255f),
                // Unplayed portion.
                ProgressTrack = new Color(71f / 255f, 92f / 255f, 56f / 255f),
                // Up/down chevrons.
                ScrollArrow = new Color(250f / 255f, 254f / 255f, 11f / 255f),
                // Playlist scroll gutter.
                ScrollbarTrack = new Color(51f / 255f, 51f / 255f, 51f / 255f),
                // Playlist scroll thumb.
                ScrollbarThumb = new Color(250f / 255f, 254f / 255f, 11f / 255f),
            
                // Casing text and independent outline.
                CasingFontStyle = PlayerTextFontStyle.Normal,
                CasingOutline = true,
                CasingOutlineColor = new Color(0f / 255f, 0f / 255f, 0f / 255f),
                CasingOutlineWidth = 0.75f,
                CasingOutlineFontStyle = PlayerTextFontStyle.Normal,
            
                // Screen text and independent outline.
                ScreenFontStyle = PlayerTextFontStyle.Original,
                ScreenOutline = false,
                ScreenOutlineColor = new Color(13f / 255f, 13f / 255f, 13f / 255f),
                ScreenOutlineWidth = 1.00f,
                ScreenOutlineFontStyle = PlayerTextFontStyle.Original,
            },
        
            new SkinTextGroup {
                Skins = new[] {
                    PlayerSkin.BlackPat
                },
                // Casing: mode button and category label.
                Body = new Color(255f / 255f, 255f / 255f, 255f / 255f),
                // Casing: volume percentage.
                Volume = new Color(255f / 255f, 255f / 255f, 255f / 255f),
                // Screens: time readout and general messages.
                Screen = new Color(255f / 255f, 255f / 255f, 255f / 255f),
                // Screens: status, counter and search placeholder.
                Dim = new Color(255f / 255f, 255f / 255f, 255f / 255f),
                // Screens: current song title.
                Title = new Color(255f / 255f, 255f / 255f, 255f / 255f),
                // Screens: unselected tracks.
                Playlist = new Color(214f / 255f, 214f / 255f, 214f / 255f),
                // Screens: selected track.
                Selected = new Color(166f / 255f, 166f / 255f, 166f / 255f),
                // Screens: typed search text (no outline).
                Search = new Color(255f / 255f, 255f / 255f, 255f / 255f),
                Hover = new Color(166f / 255f, 166f / 255f, 166f / 255f),
                NormalBackground = new Color(0f / 255f, 0f / 255f, 0f / 255f),
                HoverBackground = new Color(0f / 255f, 0f / 255f, 0f / 255f),
                SelectedBackground = new Color(0f / 255f, 0f / 255f, 0f / 255f),
                NormalBackgroundOpacity = 0.00f,
                HoverBackgroundOpacity = 0.00f,
                SelectedBackgroundOpacity = 0.00f,
                // Volume and seek sliders.
                SliderTrack = new Color(0f / 255f, 0f / 255f, 0f / 255f),
                // Volume and seek sliders.
                SliderThumb = new Color(214f / 255f, 214f / 255f, 214f / 255f),
                // Played portion.
                ProgressFill = new Color(214f / 255f, 214f / 255f, 214f / 255f),
                // Unplayed portion.
                ProgressTrack = new Color(69f / 255f, 69f / 255f, 69f / 255f),
                // Up/down chevrons.
                ScrollArrow = new Color(214f / 255f, 214f / 255f, 214f / 255f),
                // Playlist scroll gutter.
                ScrollbarTrack = new Color(41f / 255f, 41f / 255f, 41f / 255f),
                // Playlist scroll thumb.
                ScrollbarThumb = new Color(214f / 255f, 214f / 255f, 214f / 255f),
            
                // Casing text and independent outline.
                CasingFontStyle = PlayerTextFontStyle.Normal,
                CasingOutline = true,
                CasingOutlineColor = new Color(0f / 255f, 0f / 255f, 0f / 255f),
                CasingOutlineWidth = 0.75f,
                CasingOutlineFontStyle = PlayerTextFontStyle.Original,
            
                // Screen text and independent outline.
                ScreenFontStyle = PlayerTextFontStyle.Original,
                ScreenOutline = false,
                ScreenOutlineColor = new Color(0f / 255f, 0f / 255f, 0f / 255f),
                ScreenOutlineWidth = 1.00f,
                ScreenOutlineFontStyle = PlayerTextFontStyle.Original,
            },
        
            new SkinTextGroup {
                Skins = new[] {
                    PlayerSkin.Blue, PlayerSkin.BlueNew
                },
                // Casing: mode button and category label.
                Body = new Color(255f / 255f, 255f / 255f, 255f / 255f),
                // Casing: volume percentage.
                Volume = new Color(255f / 255f, 255f / 255f, 255f / 255f),
                // Screens: time readout and general messages.
                Screen = new Color(255f / 255f, 255f / 255f, 255f / 255f),
                // Screens: status, counter and search placeholder.
                Dim = new Color(255f / 255f, 255f / 255f, 255f / 255f),
                // Screens: current song title.
                Title = new Color(255f / 255f, 255f / 255f, 255f / 255f),
                // Screens: unselected tracks.
                Playlist = new Color(255f / 255f, 255f / 255f, 255f / 255f),
                // Screens: selected track.
                Selected = new Color(138f / 255f, 151f / 255f, 255f / 255f),
                // Screens: typed search text (no outline).
                Search = new Color(255f / 255f, 255f / 255f, 255f / 255f),
                Hover = new Color(138f / 255f, 151f / 255f, 255f / 255f),
                NormalBackground = new Color(0f / 255f, 0f / 255f, 0f / 255f),
                HoverBackground = new Color(191f / 255f, 217f / 255f, 135f / 255f),
                SelectedBackground = new Color(128f / 255f, 179f / 255f, 79f / 255f),
                NormalBackgroundOpacity = 0.00f,
                HoverBackgroundOpacity = 0.00f,
                SelectedBackgroundOpacity = 0.00f,
                // Volume and seek sliders.
                SliderTrack = new Color(255f / 255f, 255f / 255f, 255f / 255f),
                // Volume and seek sliders.
                SliderThumb = new Color(100f / 255f, 110f / 255f, 185f / 255f),
                // Played portion.
                ProgressFill = new Color(100f / 255f, 110f / 255f, 185f / 255f),
                // Unplayed portion.
                ProgressTrack = new Color(255f / 255f, 255f / 255f, 255f / 255f),
                // Up/down chevrons.
                ScrollArrow = new Color(255f / 255f, 255f / 255f, 255f / 255f),
                // Playlist scroll gutter.
                ScrollbarTrack = new Color(38f / 255f, 38f / 255f, 38f / 255f),
                // Playlist scroll thumb.
                ScrollbarThumb = new Color(255f / 255f, 255f / 255f, 255f / 255f),
            
                // Casing text and independent outline.
                CasingFontStyle = PlayerTextFontStyle.Normal,
                CasingOutline = true,
                CasingOutlineColor = new Color(0f / 255f, 0f / 255f, 0f / 255f),
                CasingOutlineWidth = 0.75f,
                CasingOutlineFontStyle = PlayerTextFontStyle.Normal,
            
                // Screen text and independent outline.
                ScreenFontStyle = PlayerTextFontStyle.Original,
                ScreenOutline = false,
                ScreenOutlineColor = new Color(0f / 255f, 0f / 255f, 0f / 255f),
                ScreenOutlineWidth = 1.00f,
                ScreenOutlineFontStyle = PlayerTextFontStyle.Original,
            },
        
            new SkinTextGroup {
                Skins = new[] {
                    PlayerSkin.DPM
                },
                // Casing: mode button and category label.
                Body = new Color(124f / 255f, 124f / 255f, 121f / 255f),
                // Casing: volume percentage.
                Volume = new Color(124f / 255f, 124f / 255f, 121f / 255f),
                // Screens: time readout and general messages.
                Screen = new Color(124f / 255f, 124f / 255f, 121f / 255f),
                // Screens: status, counter and search placeholder.
                Dim = new Color(124f / 255f, 124f / 255f, 121f / 255f),
                // Screens: current song title.
                Title = new Color(124f / 255f, 124f / 255f, 121f / 255f),
                // Screens: unselected tracks.
                Playlist = new Color(124f / 255f, 124f / 255f, 121f / 255f),
                // Screens: selected track.
                Selected = new Color(71f / 255f, 92f / 255f, 56f / 255f),
                // Screens: typed search text (no outline).
                Search = new Color(124f / 255f, 124f / 255f, 121f / 255f),
                Hover = new Color(71f / 255f, 92f / 255f, 56f / 255f),
                NormalBackground = new Color(0f / 255f, 0f / 255f, 0f / 255f),
                HoverBackground = new Color(191f / 255f, 217f / 255f, 135f / 255f),
                SelectedBackground = new Color(128f / 255f, 179f / 255f, 79f / 255f),
                NormalBackgroundOpacity = 0.00f,
                HoverBackgroundOpacity = 0.00f,
                SelectedBackgroundOpacity = 0.00f,
                // Volume and seek sliders.
                SliderTrack = new Color(71f / 255f, 92f / 255f, 56f / 255f),
                // Volume and seek sliders.
                SliderThumb = new Color(71f / 255f, 92f / 255f, 56f / 255f),
                // Played portion.
                ProgressFill = new Color(71f / 255f, 92f / 255f, 56f / 255f),
                // Unplayed portion.
                ProgressTrack = new Color(23f / 255f, 23f / 255f, 23f / 255f),
                // Up/down chevrons.
                ScrollArrow = new Color(71f / 255f, 92f / 255f, 56f / 255f),
                // Playlist scroll gutter.
                ScrollbarTrack = new Color(23f / 255f, 23f / 255f, 23f / 255f),
                // Playlist scroll thumb.
                ScrollbarThumb = new Color(71f / 255f, 92f / 255f, 56f / 255f),
            
                // Casing text and independent outline.
                CasingFontStyle = PlayerTextFontStyle.Normal,
                CasingOutline = true,
                CasingOutlineColor = new Color(0f / 255f, 0f / 255f, 0f / 255f),
                CasingOutlineWidth = 0.75f,
                CasingOutlineFontStyle = PlayerTextFontStyle.Normal,
            
                // Screen text and independent outline.
                ScreenFontStyle = PlayerTextFontStyle.Original,
                ScreenOutline = false,
                ScreenOutlineColor = new Color(0f / 255f, 0f / 255f, 0f / 255f),
                ScreenOutlineWidth = 1.00f,
                ScreenOutlineFontStyle = PlayerTextFontStyle.Original,
            },
        
            new SkinTextGroup {
                Skins = new[] {
                    PlayerSkin.EMR
                },
                // Casing: mode button and category label.
                Body = new Color(196f / 255f, 196f / 255f, 196f / 255f),
                // Casing: volume percentage.
                Volume = new Color(196f / 255f, 196f / 255f, 196f / 255f),
                // Screens: time readout and general messages.
                Screen = new Color(196f / 255f, 196f / 255f, 196f / 255f),
                // Screens: status, counter and search placeholder.
                Dim = new Color(196f / 255f, 196f / 255f, 196f / 255f),
                // Screens: current song title.
                Title = new Color(196f / 255f, 196f / 255f, 196f / 255f),
                // Screens: unselected tracks.
                Playlist = new Color(196f / 255f, 196f / 255f, 196f / 255f),
                // Screens: selected track.
                Selected = new Color(71f / 255f, 92f / 255f, 56f / 255f),
                // Screens: typed search text (no outline).
                Search = new Color(196f / 255f, 196f / 255f, 196f / 255f),
                Hover = new Color(71f / 255f, 92f / 255f, 56f / 255f),
                NormalBackground = new Color(0f / 255f, 0f / 255f, 0f / 255f),
                HoverBackground = new Color(191f / 255f, 217f / 255f, 135f / 255f),
                SelectedBackground = new Color(128f / 255f, 179f / 255f, 79f / 255f),
                NormalBackgroundOpacity = 0.00f,
                HoverBackgroundOpacity = 0.00f,
                SelectedBackgroundOpacity = 0.00f,
                // Volume and seek sliders.
                SliderTrack = new Color(23f / 255f, 23f / 255f, 23f / 255f),
                // Volume and seek sliders.
                SliderThumb = new Color(196f / 255f, 196f / 255f, 196f / 255f),
                // Played portion.
                ProgressFill = new Color(196f / 255f, 196f / 255f, 196f / 255f),
                // Unplayed portion.
                ProgressTrack = new Color(23f / 255f, 23f / 255f, 23f / 255f),
                // Up/down chevrons.
                ScrollArrow = new Color(196f / 255f, 196f / 255f, 196f / 255f),
                // Playlist scroll gutter.
                ScrollbarTrack = new Color(23f / 255f, 23f / 255f, 23f / 255f),
                // Playlist scroll thumb.
                ScrollbarThumb = new Color(196f / 255f, 196f / 255f, 196f / 255f),
            
                // Casing text and independent outline.
                CasingFontStyle = PlayerTextFontStyle.Normal,
                CasingOutline = true,
                CasingOutlineColor = new Color(0f / 255f, 0f / 255f, 0f / 255f),
                CasingOutlineWidth = 0.75f,
                CasingOutlineFontStyle = PlayerTextFontStyle.Normal,
            
                // Screen text and independent outline.
                ScreenFontStyle = PlayerTextFontStyle.Original,
                ScreenOutline = false,
                ScreenOutlineColor = new Color(0f / 255f, 0f / 255f, 0f / 255f),
                ScreenOutlineWidth = 1.00f,
                ScreenOutlineFontStyle = PlayerTextFontStyle.Original,
            },
        
            new SkinTextGroup {
                Skins = new[] {
                    PlayerSkin.Green
                },
                // Casing: mode button and category label.
                Body = new Color(71f / 255f, 92f / 255f, 56f / 255f),
                // Casing: volume percentage.
                Volume = new Color(71f / 255f, 92f / 255f, 56f / 255f),
                // Screens: time readout and general messages.
                Screen = new Color(124f / 255f, 124f / 255f, 121f / 255f),
                // Screens: status, counter and search placeholder.
                Dim = new Color(124f / 255f, 124f / 255f, 121f / 255f),
                // Screens: current song title.
                Title = new Color(124f / 255f, 124f / 255f, 121f / 255f),
                // Screens: unselected tracks.
                Playlist = new Color(124f / 255f, 124f / 255f, 121f / 255f),
                // Screens: selected track.
                Selected = new Color(71f / 255f, 92f / 255f, 56f / 255f),
                // Screens: typed search text (no outline).
                Search = new Color(124f / 255f, 124f / 255f, 121f / 255f),
                Hover = new Color(71f / 255f, 92f / 255f, 56f / 255f),
                NormalBackground = new Color(0f / 255f, 0f / 255f, 0f / 255f),
                HoverBackground = new Color(191f / 255f, 217f / 255f, 135f / 255f),
                SelectedBackground = new Color(128f / 255f, 179f / 255f, 79f / 255f),
                NormalBackgroundOpacity = 0.00f,
                HoverBackgroundOpacity = 0.00f,
                SelectedBackgroundOpacity = 0.00f,
                // Volume and seek sliders.
                SliderTrack = new Color(71f / 255f, 92f / 255f, 56f / 255f),
                // Volume and seek sliders.
                SliderThumb = new Color(71f / 255f, 92f / 255f, 56f / 255f),
                // Played portion.
                ProgressFill = new Color(71f / 255f, 92f / 255f, 56f / 255f),
                // Unplayed portion.
                ProgressTrack = new Color(23f / 255f, 23f / 255f, 23f / 255f),
                // Up/down chevrons.
                ScrollArrow = new Color(71f / 255f, 92f / 255f, 56f / 255f),
                // Playlist scroll gutter.
                ScrollbarTrack = new Color(23f / 255f, 23f / 255f, 23f / 255f),
                // Playlist scroll thumb.
                ScrollbarThumb = new Color(71f / 255f, 92f / 255f, 56f / 255f),
            
                // Casing text and independent outline.
                CasingFontStyle = PlayerTextFontStyle.Normal,
                CasingOutline = true,
                CasingOutlineColor = new Color(0f / 255f, 0f / 255f, 0f / 255f),
                CasingOutlineWidth = 0.75f,
                CasingOutlineFontStyle = PlayerTextFontStyle.Normal,
            
                // Screen text and independent outline.
                ScreenFontStyle = PlayerTextFontStyle.Original,
                ScreenOutline = false,
                ScreenOutlineColor = new Color(0f / 255f, 0f / 255f, 0f / 255f),
                ScreenOutlineWidth = 1.00f,
                ScreenOutlineFontStyle = PlayerTextFontStyle.Original,
            },
        
            new SkinTextGroup {
                Skins = new[] {
                    PlayerSkin.GreenNew
                },
                // Casing: mode button and category label.
                Body = new Color(71f / 255f, 92f / 255f, 56f / 255f),
                // Casing: volume percentage.
                Volume = new Color(71f / 255f, 92f / 255f, 56f / 255f),
                // Screens: time readout and general messages.
                Screen = new Color(124f / 255f, 124f / 255f, 121f / 255f),
                // Screens: status, counter and search placeholder.
                Dim = new Color(124f / 255f, 124f / 255f, 121f / 255f),
                // Screens: current song title.
                Title = new Color(124f / 255f, 124f / 255f, 121f / 255f),
                // Screens: unselected tracks.
                Playlist = new Color(124f / 255f, 124f / 255f, 121f / 255f),
                // Screens: selected track.
                Selected = new Color(71f / 255f, 92f / 255f, 56f / 255f),
                // Screens: typed search text (no outline).
                Search = new Color(124f / 255f, 124f / 255f, 121f / 255f),
                Hover = new Color(71f / 255f, 92f / 255f, 56f / 255f),
                NormalBackground = new Color(0f / 255f, 0f / 255f, 0f / 255f),
                HoverBackground = new Color(191f / 255f, 217f / 255f, 135f / 255f),
                SelectedBackground = new Color(128f / 255f, 179f / 255f, 79f / 255f),
                NormalBackgroundOpacity = 0.00f,
                HoverBackgroundOpacity = 0.00f,
                SelectedBackgroundOpacity = 0.00f,
                // Volume and seek sliders.
                SliderTrack = new Color(71f / 255f, 92f / 255f, 56f / 255f),
                // Volume and seek sliders.
                SliderThumb = new Color(71f / 255f, 92f / 255f, 56f / 255f),
                // Played portion.
                ProgressFill = new Color(71f / 255f, 92f / 255f, 56f / 255f),
                // Unplayed portion.
                ProgressTrack = new Color(23f / 255f, 23f / 255f, 23f / 255f),
                // Up/down chevrons.
                ScrollArrow = new Color(71f / 255f, 92f / 255f, 56f / 255f),
                // Playlist scroll gutter.
                ScrollbarTrack = new Color(23f / 255f, 23f / 255f, 23f / 255f),
                // Playlist scroll thumb.
                ScrollbarThumb = new Color(71f / 255f, 92f / 255f, 56f / 255f),
            
                // Casing text and independent outline.
                CasingFontStyle = PlayerTextFontStyle.Normal,
                CasingOutline = true,
                CasingOutlineColor = new Color(0f / 255f, 0f / 255f, 0f / 255f),
                CasingOutlineWidth = 0.75f,
                CasingOutlineFontStyle = PlayerTextFontStyle.Normal,
            
                // Screen text and independent outline.
                ScreenFontStyle = PlayerTextFontStyle.Original,
                ScreenOutline = true,
                ScreenOutlineColor = new Color(0f / 255f, 0f / 255f, 0f / 255f),
                ScreenOutlineWidth = 1.00f,
                ScreenOutlineFontStyle = PlayerTextFontStyle.Original,
            },
        
            new SkinTextGroup {
                Skins = new[] {
                    PlayerSkin.Leather
                },
                // Casing: mode button and category label.
                Body = new Color(195f / 255f, 166f / 255f, 85f / 255f),
                // Casing: volume percentage.
                Volume = new Color(195f / 255f, 166f / 255f, 85f / 255f),
                // Screens: time readout and general messages.
                Screen = new Color(195f / 255f, 166f / 255f, 85f / 255f),
                // Screens: status, counter and search placeholder.
                Dim = new Color(195f / 255f, 166f / 255f, 85f / 255f),
                // Screens: current song title.
                Title = new Color(195f / 255f, 166f / 255f, 85f / 255f),
                // Screens: unselected tracks.
                Playlist = new Color(195f / 255f, 166f / 255f, 85f / 255f),
                // Screens: selected track.
                Selected = new Color(255f / 255f, 247f / 255f, 224f / 255f),
                // Screens: typed search text (no outline).
                Search = new Color(195f / 255f, 166f / 255f, 85f / 255f),
                Hover = new Color(255f / 255f, 247f / 255f, 224f / 255f),
                NormalBackground = new Color(0f / 255f, 0f / 255f, 0f / 255f),
                HoverBackground = new Color(191f / 255f, 217f / 255f, 135f / 255f),
                SelectedBackground = new Color(128f / 255f, 179f / 255f, 79f / 255f),
                NormalBackgroundOpacity = 0.00f,
                HoverBackgroundOpacity = 0.00f,
                SelectedBackgroundOpacity = 0.00f,
                // Volume and seek sliders.
                SliderTrack = new Color(33f / 255f, 29f / 255f, 18f / 255f),
                // Volume and seek sliders.
                SliderThumb = new Color(150f / 255f, 130f / 255f, 74f / 255f),
                // Played portion.
                ProgressFill = new Color(195f / 255f, 166f / 255f, 85f / 255f),
                // Unplayed portion.
                ProgressTrack = new Color(33f / 255f, 29f / 255f, 18f / 255f),
                // Up/down chevrons.
                ScrollArrow = new Color(195f / 255f, 166f / 255f, 85f / 255f),
                // Playlist scroll gutter.
                ScrollbarTrack = new Color(33f / 255f, 29f / 255f, 18f / 255f),
                // Playlist scroll thumb.
                ScrollbarThumb = new Color(195f / 255f, 166f / 255f, 85f / 255f),
            
                // Casing text and independent outline.
                CasingFontStyle = PlayerTextFontStyle.Normal,
                CasingOutline = true,
                CasingOutlineColor = new Color(0f / 255f, 0f / 255f, 0f / 255f),
                CasingOutlineWidth = 0.75f,
                CasingOutlineFontStyle = PlayerTextFontStyle.Normal,
            
                // Screen text and independent outline.
                ScreenFontStyle = PlayerTextFontStyle.Original,
                ScreenOutline = false,
                ScreenOutlineColor = new Color(0f / 255f, 0f / 255f, 0f / 255f),
                ScreenOutlineWidth = 1.00f,
                ScreenOutlineFontStyle = PlayerTextFontStyle.Original,
            },
        
            new SkinTextGroup {
                Skins = new[] {
                    PlayerSkin.M81
                },
                // Casing: mode button and category label.
                Body = new Color(124f / 255f, 124f / 255f, 121f / 255f),
                // Casing: volume percentage.
                Volume = new Color(71f / 255f, 92f / 255f, 56f / 255f),
                // Screens: time readout and general messages.
                Screen = new Color(124f / 255f, 124f / 255f, 121f / 255f),
                // Screens: status, counter and search placeholder.
                Dim = new Color(124f / 255f, 124f / 255f, 121f / 255f),
                // Screens: current song title.
                Title = new Color(124f / 255f, 124f / 255f, 121f / 255f),
                // Screens: unselected tracks.
                Playlist = new Color(124f / 255f, 124f / 255f, 121f / 255f),
                // Screens: selected track.
                Selected = new Color(71f / 255f, 92f / 255f, 56f / 255f),
                // Screens: typed search text (no outline).
                Search = new Color(124f / 255f, 124f / 255f, 121f / 255f),
                Hover = new Color(71f / 255f, 92f / 255f, 56f / 255f),
                NormalBackground = new Color(0f / 255f, 0f / 255f, 0f / 255f),
                HoverBackground = new Color(191f / 255f, 217f / 255f, 135f / 255f),
                SelectedBackground = new Color(128f / 255f, 179f / 255f, 79f / 255f),
                NormalBackgroundOpacity = 0.00f,
                HoverBackgroundOpacity = 0.00f,
                SelectedBackgroundOpacity = 0.00f,
                // Volume and seek sliders.
                SliderTrack = new Color(71f / 255f, 92f / 255f, 56f / 255f),
                // Volume and seek sliders.
                SliderThumb = new Color(71f / 255f, 92f / 255f, 56f / 255f),
                // Played portion.
                ProgressFill = new Color(71f / 255f, 92f / 255f, 56f / 255f),
                // Unplayed portion.
                ProgressTrack = new Color(23f / 255f, 23f / 255f, 23f / 255f),
                // Up/down chevrons.
                ScrollArrow = new Color(71f / 255f, 92f / 255f, 56f / 255f),
                // Playlist scroll gutter.
                ScrollbarTrack = new Color(23f / 255f, 23f / 255f, 23f / 255f),
                // Playlist scroll thumb.
                ScrollbarThumb = new Color(71f / 255f, 92f / 255f, 56f / 255f),
            
                // Casing text and independent outline.
                CasingFontStyle = PlayerTextFontStyle.Normal,
                CasingOutline = true,
                CasingOutlineColor = new Color(0f / 255f, 0f / 255f, 0f / 255f),
                CasingOutlineWidth = 0.75f,
                CasingOutlineFontStyle = PlayerTextFontStyle.Normal,
            
                // Screen text and independent outline.
                ScreenFontStyle = PlayerTextFontStyle.Original,
                ScreenOutline = false,
                ScreenOutlineColor = new Color(0f / 255f, 0f / 255f, 0f / 255f),
                ScreenOutlineWidth = 1.00f,
                ScreenOutlineFontStyle = PlayerTextFontStyle.Original,
            },
        
            new SkinTextGroup {
                Skins = new[] {
                    PlayerSkin.Red, PlayerSkin.RedNew
                },
                // Casing: mode button and category label.
                Body = new Color(255f / 255f, 255f / 255f, 255f / 255f),
                // Casing: volume percentage.
                Volume = new Color(255f / 255f, 255f / 255f, 255f / 255f),
                // Screens: time readout and general messages.
                Screen = new Color(255f / 255f, 255f / 255f, 255f / 255f),
                // Screens: status, counter and search placeholder.
                Dim = new Color(255f / 255f, 255f / 255f, 255f / 255f),
                // Screens: current song title.
                Title = new Color(255f / 255f, 255f / 255f, 255f / 255f),
                // Screens: unselected tracks.
                Playlist = new Color(255f / 255f, 255f / 255f, 255f / 255f),
                // Screens: selected track.
                Selected = new Color(236f / 255f, 141f / 255f, 131f / 255f),
                // Screens: typed search text (no outline).
                Search = new Color(255f / 255f, 255f / 255f, 255f / 255f),
                Hover = new Color(236f / 255f, 141f / 255f, 131f / 255f),
                NormalBackground = new Color(0f / 255f, 0f / 255f, 0f / 255f),
                HoverBackground = new Color(0f / 255f, 0f / 255f, 0f / 255f),
                SelectedBackground = new Color(0f / 255f, 0f / 255f, 0f / 255f),
                NormalBackgroundOpacity = 0.00f,
                HoverBackgroundOpacity = 0.00f,
                SelectedBackgroundOpacity = 0.00f,
                // Volume and seek sliders.
                SliderTrack = new Color(57f / 255f, 23f / 255f, 20f / 255f),
                // Volume and seek sliders.
                SliderThumb = new Color(255f / 255f, 255f / 255f, 255f / 255f),
                // Played portion.
                ProgressFill = new Color(255f / 255f, 255f / 255f, 255f / 255f),
                // Unplayed portion.
                ProgressTrack = new Color(55f / 255f, 54f / 255f, 53f / 255f),
                // Up/down chevrons.
                ScrollArrow = new Color(255f / 255f, 255f / 255f, 255f / 255f),
                // Playlist scroll gutter.
                ScrollbarTrack = new Color(28f / 255f, 28f / 255f, 28f / 255f),
                // Playlist scroll thumb.
                ScrollbarThumb = new Color(255f / 255f, 255f / 255f, 255f / 255f),
            
                // Casing text and independent outline.
                CasingFontStyle = PlayerTextFontStyle.Normal,
                CasingOutline = true,
                CasingOutlineColor = new Color(0f / 255f, 0f / 255f, 0f / 255f),
                CasingOutlineWidth = 0.75f,
                CasingOutlineFontStyle = PlayerTextFontStyle.Normal,
            
                // Screen text and independent outline.
                ScreenFontStyle = PlayerTextFontStyle.Original,
                ScreenOutline = false,
                ScreenOutlineColor = new Color(0f / 255f, 0f / 255f, 0f / 255f),
                ScreenOutlineWidth = 1.00f,
                ScreenOutlineFontStyle = PlayerTextFontStyle.Original,
            },
        
            new SkinTextGroup {
                Skins = new[] {
                    PlayerSkin.Skull, PlayerSkin.White
                },
                // Casing: mode button and category label.
                Body = new Color(214f / 255f, 232f / 255f, 176f / 255f),
                // Casing: volume percentage.
                Volume = new Color(214f / 255f, 232f / 255f, 176f / 255f),
                // Screens: time readout and general messages.
                Screen = new Color(214f / 255f, 232f / 255f, 176f / 255f),
                // Screens: status, counter and search placeholder.
                Dim = new Color(176f / 255f, 199f / 255f, 148f / 255f),
                // Screens: current song title.
                Title = new Color(219f / 255f, 245f / 255f, 168f / 255f),
                // Screens: unselected tracks.
                Playlist = new Color(214f / 255f, 232f / 255f, 176f / 255f),
                // Screens: selected track.
                Selected = new Color(255f / 255f, 255f / 255f, 255f / 255f),
                // Screens: typed search text (no outline).
                Search = new Color(214f / 255f, 232f / 255f, 176f / 255f),
                Hover = new Color(255f / 255f, 255f / 255f, 255f / 255f),
                NormalBackground = new Color(0f / 255f, 0f / 255f, 0f / 255f),
                HoverBackground = new Color(191f / 255f, 217f / 255f, 135f / 255f),
                SelectedBackground = new Color(128f / 255f, 179f / 255f, 79f / 255f),
                NormalBackgroundOpacity = 0.00f,
                HoverBackgroundOpacity = 0.00f,
                SelectedBackgroundOpacity = 0.00f,
                // Volume and seek sliders.
                SliderTrack = new Color(71f / 255f, 92f / 255f, 56f / 255f),
                // Volume and seek sliders.
                SliderThumb = new Color(196f / 255f, 224f / 255f, 130f / 255f),
                // Played portion.
                ProgressFill = new Color(196f / 255f, 224f / 255f, 130f / 255f),
                // Unplayed portion.
                ProgressTrack = new Color(71f / 255f, 92f / 255f, 56f / 255f),
                // Up/down chevrons.
                ScrollArrow = new Color(204f / 255f, 224f / 255f, 158f / 255f),
                // Playlist scroll gutter.
                ScrollbarTrack = new Color(23f / 255f, 32f / 255f, 22f / 255f),
                // Playlist scroll thumb.
                ScrollbarThumb = new Color(125f / 255f, 136f / 255f, 109f / 255f),
            
                // Casing text and independent outline.
                CasingFontStyle = PlayerTextFontStyle.Normal,
                CasingOutline = true,
                CasingOutlineColor = new Color(0f / 255f, 0f / 255f, 0f / 255f),
                CasingOutlineWidth = 0.75f,
                CasingOutlineFontStyle = PlayerTextFontStyle.Normal,
            
                // Screen text and independent outline.
                ScreenFontStyle = PlayerTextFontStyle.Original,
                ScreenOutline = false,
                ScreenOutlineColor = new Color(0f / 255f, 0f / 255f, 0f / 255f),
                ScreenOutlineWidth = 1.00f,
                ScreenOutlineFontStyle = PlayerTextFontStyle.Original,
            },
        
            new SkinTextGroup {
                Skins = new[] {
                    PlayerSkin.WhiteNew
                },
                // Casing: mode button and category label.
                Body = new Color(214f / 255f, 232f / 255f, 176f / 255f),
                // Casing: volume percentage.
                Volume = new Color(214f / 255f, 232f / 255f, 176f / 255f),
                // Screens: time readout and general messages.
                Screen = new Color(214f / 255f, 232f / 255f, 176f / 255f),
                // Screens: status, counter and search placeholder.
                Dim = new Color(176f / 255f, 199f / 255f, 148f / 255f),
                // Screens: current song title.
                Title = new Color(219f / 255f, 245f / 255f, 168f / 255f),
                // Screens: unselected tracks.
                Playlist = new Color(214f / 255f, 232f / 255f, 176f / 255f),
                // Screens: selected track.
                Selected = new Color(255f / 255f, 255f / 255f, 255f / 255f),
                // Screens: typed search text (no outline).
                Search = new Color(214f / 255f, 232f / 255f, 176f / 255f),
                Hover = new Color(255f / 255f, 255f / 255f, 255f / 255f),
                NormalBackground = new Color(0f / 255f, 0f / 255f, 0f / 255f),
                HoverBackground = new Color(191f / 255f, 217f / 255f, 135f / 255f),
                SelectedBackground = new Color(128f / 255f, 179f / 255f, 79f / 255f),
                NormalBackgroundOpacity = 0.00f,
                HoverBackgroundOpacity = 0.00f,
                SelectedBackgroundOpacity = 0.00f,
                // Volume and seek sliders.
                SliderTrack = new Color(71f / 255f, 92f / 255f, 56f / 255f),
                // Volume and seek sliders.
                SliderThumb = new Color(196f / 255f, 224f / 255f, 130f / 255f),
                // Played portion.
                ProgressFill = new Color(196f / 255f, 224f / 255f, 130f / 255f),
                // Unplayed portion.
                ProgressTrack = new Color(71f / 255f, 92f / 255f, 56f / 255f),
                // Up/down chevrons.
                ScrollArrow = new Color(204f / 255f, 224f / 255f, 158f / 255f),
                // Playlist scroll gutter.
                ScrollbarTrack = new Color(23f / 255f, 32f / 255f, 22f / 255f),
                // Playlist scroll thumb.
                ScrollbarThumb = new Color(125f / 255f, 136f / 255f, 109f / 255f),
            
                // Casing text and independent outline.
                CasingFontStyle = PlayerTextFontStyle.Normal,
                CasingOutline = true,
                CasingOutlineColor = new Color(0f / 255f, 0f / 255f, 0f / 255f),
                CasingOutlineWidth = 0.75f,
                CasingOutlineFontStyle = PlayerTextFontStyle.Normal,
            
                // Screen text and independent outline.
                ScreenFontStyle = PlayerTextFontStyle.Original,
                ScreenOutline = false,
                ScreenOutlineColor = new Color(0f / 255f, 0f / 255f, 0f / 255f),
                ScreenOutlineWidth = 1.00f,
                ScreenOutlineFontStyle = PlayerTextFontStyle.Normal,
            },
        
            new SkinTextGroup {
                Skins = new[] {
                    PlayerSkin.Yellow, PlayerSkin.YellowNew
                },
                // Casing: mode button and category label.
                Body = new Color(176f / 255f, 199f / 255f, 148f / 255f),
                // Casing: volume percentage.
                Volume = new Color(176f / 255f, 199f / 255f, 148f / 255f),
                // Screens: time readout and general messages.
                Screen = new Color(214f / 255f, 232f / 255f, 176f / 255f),
                // Screens: status, counter and search placeholder.
                Dim = new Color(176f / 255f, 199f / 255f, 148f / 255f),
                // Screens: current song title.
                Title = new Color(219f / 255f, 245f / 255f, 168f / 255f),
                // Screens: unselected tracks.
                Playlist = new Color(214f / 255f, 232f / 255f, 176f / 255f),
                // Screens: selected track.
                Selected = new Color(212f / 255f, 170f / 255f, 50f / 255f),
                // Screens: typed search text (no outline).
                Search = new Color(214f / 255f, 232f / 255f, 176f / 255f),
                Hover = new Color(212f / 255f, 170f / 255f, 50f / 255f),
                NormalBackground = new Color(0f / 255f, 0f / 255f, 0f / 255f),
                HoverBackground = new Color(191f / 255f, 217f / 255f, 135f / 255f),
                SelectedBackground = new Color(128f / 255f, 179f / 255f, 79f / 255f),
                NormalBackgroundOpacity = 0.00f,
                HoverBackgroundOpacity = 0.00f,
                SelectedBackgroundOpacity = 0.00f,
                // Volume and seek sliders.
                SliderTrack = new Color(71f / 255f, 92f / 255f, 56f / 255f),
                // Volume and seek sliders.
                SliderThumb = new Color(196f / 255f, 224f / 255f, 130f / 255f),
                // Played portion.
                ProgressFill = new Color(196f / 255f, 224f / 255f, 130f / 255f),
                // Unplayed portion.
                ProgressTrack = new Color(71f / 255f, 92f / 255f, 56f / 255f),
                // Up/down chevrons.
                ScrollArrow = new Color(204f / 255f, 224f / 255f, 158f / 255f),
                // Playlist scroll gutter.
                ScrollbarTrack = new Color(23f / 255f, 32f / 255f, 22f / 255f),
                // Playlist scroll thumb.
                ScrollbarThumb = new Color(125f / 255f, 136f / 255f, 109f / 255f),
            
                // Casing text and independent outline.
                CasingFontStyle = PlayerTextFontStyle.Normal,
                CasingOutline = true,
                CasingOutlineColor = new Color(0f / 255f, 0f / 255f, 0f / 255f),
                CasingOutlineWidth = 0.75f,
                CasingOutlineFontStyle = PlayerTextFontStyle.Normal,
            
                // Screen text and independent outline.
                ScreenFontStyle = PlayerTextFontStyle.Original,
                ScreenOutline = false,
                ScreenOutlineColor = new Color(0f / 255f, 0f / 255f, 0f / 255f),
                ScreenOutlineWidth = 1.00f,
                ScreenOutlineFontStyle = PlayerTextFontStyle.Normal,
            },
        
            new SkinTextGroup {
                Skins = new[] {
                    PlayerSkin.Dragon
                },
                // Casing: mode button and category label.
                Body = new Color(250f / 255f, 255f / 255f, 240f / 255f),
                // Casing: volume percentage.
                Volume = new Color(255f / 255f, 255f / 255f, 255f / 255f),
                // Screens: time readout and general messages.
                Screen = new Color(255f / 255f, 255f / 255f, 255f / 255f),
                // Screens: status, counter and search placeholder.
                Dim = new Color(255f / 255f, 255f / 255f, 255f / 255f),
                // Screens: current song title.
                Title = new Color(255f / 255f, 255f / 255f, 255f / 255f),
                // Screens: unselected tracks.
                Playlist = new Color(255f / 255f, 255f / 255f, 255f / 255f),
                // Screens: selected track.
                Selected = new Color(224f / 255f, 41f / 255f, 41f / 255f),
                // Screens: typed search text (no outline).
                Search = new Color(224f / 255f, 41f / 255f, 41f / 255f),
                Hover = new Color(224f / 255f, 41f / 255f, 41f / 255f),
                NormalBackground = new Color(0f / 255f, 0f / 255f, 0f / 255f),
                HoverBackground = new Color(191f / 255f, 217f / 255f, 135f / 255f),
                SelectedBackground = new Color(128f / 255f, 179f / 255f, 79f / 255f),
                NormalBackgroundOpacity = 0.00f,
                HoverBackgroundOpacity = 0.00f,
                SelectedBackgroundOpacity = 0.00f,
                // Volume and seek sliders.
                SliderTrack = new Color(71f / 255f, 62f / 255f, 62f / 255f),
                // Volume and seek sliders.
                SliderThumb = new Color(224f / 255f, 41f / 255f, 41f / 255f),
                // Played portion.
                ProgressFill = new Color(224f / 255f, 41f / 255f, 41f / 255f),
                // Unplayed portion.
                ProgressTrack = new Color(71f / 255f, 62f / 255f, 62f / 255f),
                // Up/down chevrons.
                ScrollArrow = new Color(224f / 255f, 41f / 255f, 41f / 255f),
                // Playlist scroll gutter.
                ScrollbarTrack = new Color(21f / 255f, 20f / 255f, 20f / 255f),
                // Playlist scroll thumb.
                ScrollbarThumb = new Color(224f / 255f, 41f / 255f, 41f / 255f),
            
                // Casing text and independent outline.
                CasingFontStyle = PlayerTextFontStyle.Normal,
                CasingOutline = true,
                CasingOutlineColor = new Color(0f / 255f, 0f / 255f, 0f / 255f),
                CasingOutlineWidth = 0.75f,
                CasingOutlineFontStyle = PlayerTextFontStyle.Normal,
            
                // Screen text and independent outline.
                ScreenFontStyle = PlayerTextFontStyle.Original,
                ScreenOutline = false,
                ScreenOutlineColor = new Color(0f / 255f, 0f / 255f, 0f / 255f),
                ScreenOutlineWidth = 0.00f,
                ScreenOutlineFontStyle = PlayerTextFontStyle.Original,
            },
        
            new SkinTextGroup {
                Skins = new[] {
                    PlayerSkin.WhitePat
                },
                // Casing: mode button and category label.
                Body = new Color(0f / 255f, 0f / 255f, 0f / 255f),
                // Casing: volume percentage.
                Volume = new Color(0f / 255f, 0f / 255f, 0f / 255f),
                // Screens: time readout and general messages.
                Screen = new Color(255f / 255f, 255f / 255f, 255f / 255f),
                // Screens: status, counter and search placeholder.
                Dim = new Color(255f / 255f, 255f / 255f, 255f / 255f),
                // Screens: current song title.
                Title = new Color(255f / 255f, 255f / 255f, 255f / 255f),
                // Screens: unselected tracks.
                Playlist = new Color(255f / 255f, 255f / 255f, 255f / 255f),
                // Screens: selected track.
                Selected = new Color(132f / 255f, 157f / 255f, 123f / 255f),
                // Screens: typed search text (no outline).
                Search = new Color(132f / 255f, 157f / 255f, 123f / 255f),
                Hover = new Color(132f / 255f, 157f / 255f, 123f / 255f),
                NormalBackground = new Color(0f / 255f, 0f / 255f, 0f / 255f),
                HoverBackground = new Color(191f / 255f, 217f / 255f, 135f / 255f),
                SelectedBackground = new Color(128f / 255f, 179f / 255f, 79f / 255f),
                NormalBackgroundOpacity = 0.00f,
                HoverBackgroundOpacity = 0.00f,
                SelectedBackgroundOpacity = 0.00f,
                // Volume and seek sliders.
                SliderTrack = new Color(42f / 255f, 46f / 255f, 41f / 255f),
                // Volume and seek sliders.
                SliderThumb = new Color(255f / 255f, 255f / 255f, 255f / 255f),
                // Played portion.
                ProgressFill = new Color(255f / 255f, 255f / 255f, 255f / 255f),
                // Unplayed portion.
                ProgressTrack = new Color(66f / 255f, 67f / 255f, 66f / 255f),
                // Up/down chevrons.
                ScrollArrow = new Color(255f / 255f, 255f / 255f, 255f / 255f),
                // Playlist scroll gutter.
                ScrollbarTrack = new Color(41f / 255f, 41f / 255f, 41f / 255f),
                // Playlist scroll thumb.
                ScrollbarThumb = new Color(255f / 255f, 255f / 255f, 255f / 255f),
            
                // Casing text and independent outline.
                CasingFontStyle = PlayerTextFontStyle.Normal,
                CasingOutline = true,
                CasingOutlineColor = new Color(255f / 255f, 255f / 255f, 255f / 255f),
                CasingOutlineWidth = 0.75f,
                CasingOutlineFontStyle = PlayerTextFontStyle.Normal,
            
                // Screen text and independent outline.
                ScreenFontStyle = PlayerTextFontStyle.Original,
                ScreenOutline = false,
                ScreenOutlineColor = new Color(0f / 255f, 0f / 255f, 0f / 255f),
                ScreenOutlineWidth = 1.00f,
                ScreenOutlineFontStyle = PlayerTextFontStyle.Original,
            },
        };
        private Color? themeBody, themeVolume;
        private const string PlayerTextRendererVersion = "HoverStates-v2";
        private bool themeRendererLogged;
        private Color themeSliderTrack, themeSliderThumb, themeProgressFill, themeProgressTrack;
        private Color themeScrollArrow, themeScrollbarTrack, themeScrollbarThumb;
        private Color themeHover, themeNormalBackground, themeHoverBackground, themeSelectedBackground;
        private float themeNormalOpacity, themeHoverOpacity, themeSelectedOpacity;
        private GUIStyle normalPlaylistRow, selectedPlaylistRow;
        private GUISkin playerControlSkin;
        private readonly Texture2D[] controlTextures=new Texture2D[7];
        private readonly Color[] controlTextureColours=new Color[7];
        private sealed class TextRegionTheme
        {
            public bool Outline;
            public Color OutlineColor=Color.black;
            public float OutlineWidth=1;
            public PlayerTextFontStyle FontStyle=PlayerTextFontStyle.Original;
            public PlayerTextFontStyle OutlineFontStyle=PlayerTextFontStyle.Original;
            public void Reset()
            {
                Outline=false; OutlineColor=Color.black; OutlineWidth=1;
                FontStyle=OutlineFontStyle=PlayerTextFontStyle.Original;
            }
        }
        private readonly TextRegionTheme casingTheme=new TextRegionTheme(), screenTheme=new TextRegionTheme();
        private readonly Dictionary<GUIStyle,GUIStyle> labelTextStyles=new Dictionary<GUIStyle,GUIStyle>();
        private readonly Dictionary<GUIStyle,GUIStyle> outlineStyles=new Dictionary<GUIStyle,GUIStyle>();
        private readonly Dictionary<GUIStyle,GUIStyle> buttonTextStyles=new Dictionary<GUIStyle,GUIStyle>();
        private readonly Dictionary<GUIStyle,GUIStyle> bodyStyles=new Dictionary<GUIStyle,GUIStyle>();
        private readonly Dictionary<GUIStyle,GUIStyle> volumeStyles=new Dictionary<GUIStyle,GUIStyle>();
        private readonly Dictionary<GUIStyle,GUIStyle> screenStyles=new Dictionary<GUIStyle,GUIStyle>();
        private readonly Dictionary<float,Vector2[]> outlineOffsets=new Dictionary<float,Vector2[]>();
        // Labels are drawn separately from interactive row backgrounds. Unity may
        // choose any GUIStyle state; keep each text layer's colour identical in all states.
        private static void SetLabelStates(GUIStyle style, Color colour)
        {
            SetLabelState(style.normal, colour); SetLabelState(style.hover, colour);
            SetLabelState(style.active, colour); SetLabelState(style.focused, colour);
            SetLabelState(style.onNormal, colour); SetLabelState(style.onHover, colour);
            SetLabelState(style.onActive, colour); SetLabelState(style.onFocused, colour);
        }
        private static void SetLabelState(GUIStyleState state, Color colour)
        {
            state.textColor=colour;
            state.background=null;
        }
        private static GUIStyle TextCopy(Dictionary<GUIStyle,GUIStyle> cache,GUIStyle style)
        {
            if(!cache.TryGetValue(style,out var copy)) cache[style]=copy=new GUIStyle(style);
            copy.font=style.font; copy.fontSize=style.fontSize; copy.fontStyle=style.fontStyle;
            copy.alignment=style.alignment; copy.clipping=style.clipping; copy.wordWrap=style.wordWrap;
            copy.padding=style.padding; copy.normal.textColor=style.normal.textColor;
            SetLabelStates(copy, copy.normal.textColor);
            return copy;
        }
        private static FontStyle ResolvePlayerFont(PlayerTextFontStyle chosen,FontStyle original)
        {
            switch(chosen)
            {
                case PlayerTextFontStyle.Normal:return FontStyle.Normal;
                case PlayerTextFontStyle.Bold:return FontStyle.Bold;
                case PlayerTextFontStyle.Italic:return FontStyle.Italic;
                case PlayerTextFontStyle.BoldItalic:return FontStyle.BoldAndItalic;
                default:return original;
            }
        }
        private static float SafeOutlineWidth(float value)
            => float.IsNaN(value) || float.IsInfinity(value) ? 1 : Mathf.Clamp(value,0,4);
        private void ApplyPlayerTextTheme()
        {
            if(!themeRendererLogged) { Logger.LogInfo("Skin renderer: " + PlayerTextRendererVersion); themeRendererLogged=true; }
            Color screen=new Color(.84f,.91f,.69f), dim=new Color(.69f,.78f,.58f),
                title=new Color(.86f,.96f,.66f), playlist=screen, selected=new Color(.93f,1f,.75f), search=screen;
            themeBody=null; themeVolume=null; casingTheme.Reset(); screenTheme.Reset();
            themeSliderTrack=new Color(.28f,.36f,.22f); themeSliderThumb=new Color(.77f,.88f,.51f);
            themeProgressFill=new Color(.77f,.88f,.51f); themeProgressTrack=new Color(.28f,.36f,.22f,.7f);
            themeScrollArrow=new Color(.80f,.88f,.62f); themeScrollbarTrack=new Color(.09f,.125f,.086f);
            themeScrollbarThumb=new Color(.49f,.53f,.43f);
            themeHover=Color.white; themeNormalBackground=Color.black; themeHoverBackground=new Color(.75f,.85f,.53f);
            themeSelectedBackground=new Color(.5f,.7f,.31f); themeNormalOpacity=0; themeHoverOpacity=.13f; themeSelectedOpacity=.24f;
            bool customSearch=false;
            foreach(var group in SkinTextGroups)
            {
                if(Array.IndexOf(group.Skins,playerSkin.Value)<0) continue;
                screen=group.Screen??screen; dim=group.Dim??dim; title=group.Title??title;
                playlist=group.Playlist??playlist; selected=group.Selected??selected; search=group.Search??search; customSearch |= group.Search.HasValue;
                themeHover=group.Hover??themeHover;
                themeNormalBackground=group.NormalBackground??themeNormalBackground;
                themeHoverBackground=group.HoverBackground??themeHoverBackground;
                themeSelectedBackground=group.SelectedBackground??themeSelectedBackground;
                themeNormalOpacity=group.NormalBackgroundOpacity??themeNormalOpacity;
                themeHoverOpacity=group.HoverBackgroundOpacity??themeHoverOpacity;
                themeSelectedOpacity=group.SelectedBackgroundOpacity??themeSelectedOpacity;
                themeBody=group.Body??themeBody; themeVolume=group.Volume??themeVolume;
                themeSliderTrack=group.SliderTrack??themeSliderTrack; themeSliderThumb=group.SliderThumb??themeSliderThumb;
                themeProgressFill=group.ProgressFill??themeProgressFill; themeProgressTrack=group.ProgressTrack??themeProgressTrack;
                themeScrollArrow=group.ScrollArrow??themeScrollArrow;
                themeScrollbarTrack=group.ScrollbarTrack??themeScrollbarTrack; themeScrollbarThumb=group.ScrollbarThumb??themeScrollbarThumb;
                // Legacy shared values still work. Separate fields in this group override them.
                if(group.Outline.HasValue) casingTheme.Outline=screenTheme.Outline=group.Outline.Value;
                if(group.OutlineColor.HasValue) casingTheme.OutlineColor=screenTheme.OutlineColor=group.OutlineColor.Value;
                casingTheme.FontStyle=group.CasingFontStyle??casingTheme.FontStyle;
                screenTheme.FontStyle=group.ScreenFontStyle??screenTheme.FontStyle;
                casingTheme.Outline=group.CasingOutline??casingTheme.Outline;
                screenTheme.Outline=group.ScreenOutline??screenTheme.Outline;
                casingTheme.OutlineColor=group.CasingOutlineColor??casingTheme.OutlineColor;
                screenTheme.OutlineColor=group.ScreenOutlineColor??screenTheme.OutlineColor;
                casingTheme.OutlineWidth=SafeOutlineWidth(group.CasingOutlineWidth??casingTheme.OutlineWidth);
                screenTheme.OutlineWidth=SafeOutlineWidth(group.ScreenOutlineWidth??screenTheme.OutlineWidth);
                casingTheme.OutlineFontStyle=group.CasingOutlineFontStyle??casingTheme.OutlineFontStyle;
                screenTheme.OutlineFontStyle=group.ScreenOutlineFontStyle??screenTheme.OutlineFontStyle;
            }
            uiText.normal.textColor=screen; uiDim.normal.textColor=dim; uiDisplay.normal.textColor=title;
            uiTrack.normal.textColor=playlist; uiTrack.hover.textColor=themeHover;
            uiSelectedTrack.normal.textColor=uiSelectedTrack.hover.textColor=selected;
            uiSearch.normal.textColor=search;
            uiSearch.focused.textColor=customSearch ? search : Color.white; uiSearch.hover.textColor=customSearch ? search : Color.white;
            uiSearch.fontStyle=ResolvePlayerFont(screenTheme.FontStyle,FontStyle.Normal);
        }
        private Texture2D ControlTexture(int index,Color colour)
        {
            var texture=controlTextures[index];
            if(texture==null)
            {
                controlTextures[index]=texture=new Texture2D(1,1,TextureFormat.RGBA32,false);
                texture.hideFlags=HideFlags.HideAndDontSave;
            }
            else if(controlTextureColours[index]==colour) return texture;
            texture.SetPixel(0,0,colour); texture.Apply(false,false);
            controlTextureColours[index]=colour;
            return texture;
        }
        private static void TintControlStyle(GUIStyle style,Texture2D texture)
        {
            style.normal.background=style.hover.background=style.active.background=style.focused.background=texture;
            style.onNormal.background=style.onHover.background=style.onActive.background=style.onFocused.background=texture;
            style.border=new RectOffset(0,0,0,0);
        }
        private void ApplyPlayerControlTheme()
        {
            // A private clone is used only while drawing our overlay. Native GUI.skin is restored.
            if(playerControlSkin==null)
            {
                playerControlSkin=Instantiate(GUI.skin);
                playerControlSkin.hideFlags=HideFlags.HideAndDontSave;
                playerControlSkin.horizontalSlider=new GUIStyle(GUI.skin.horizontalSlider);
                playerControlSkin.horizontalSliderThumb=new GUIStyle(GUI.skin.horizontalSliderThumb);
                playerControlSkin.verticalScrollbar=new GUIStyle(GUI.skin.verticalScrollbar);
                playerControlSkin.verticalScrollbarThumb=new GUIStyle(GUI.skin.verticalScrollbarThumb);
            }
            TintControlStyle(playerControlSkin.horizontalSlider,ControlTexture(0,themeSliderTrack));
            TintControlStyle(playerControlSkin.horizontalSliderThumb,ControlTexture(1,themeSliderThumb));
            TintControlStyle(playerControlSkin.verticalScrollbar,ControlTexture(2,themeScrollbarTrack));
            TintControlStyle(playerControlSkin.verticalScrollbarThumb,ControlTexture(3,themeScrollbarThumb));
            GUI.skin=playerControlSkin;
        }
        private void DestroyPlayerControlTheme()
        {
            if(playerControlSkin!=null) Destroy(playerControlSkin);
            foreach(var texture in controlTextures) if(texture!=null) Destroy(texture);
        }
        private GUIStyle ThemeStyle(GUIStyle style, TextArea area)
        {
            Color? colour=area==TextArea.Volume ? themeVolume : area==TextArea.Body ? themeBody : null;
            var region=area==TextArea.Screen ? screenTheme : casingTheme;
            if(!colour.HasValue && region.FontStyle==PlayerTextFontStyle.Original) return style;
            var cache=area==TextArea.Volume ? volumeStyles : area==TextArea.Body ? bodyStyles : screenStyles;
            var copy=TextCopy(cache,style);
            if(colour.HasValue) copy.normal.textColor=colour.Value;
            copy.fontStyle=ResolvePlayerFont(region.FontStyle,style.fontStyle);
            return copy;
        }
        private void PlayerTextLabel(Rect rect,string text,GUIStyle style,TextArea area=TextArea.Screen)
        {
            var draw=TextCopy(labelTextStyles,ThemeStyle(style,area));
            SetLabelStates(draw, draw.normal.textColor);
            DrawTextOutline(rect,text,draw,area);
            GUI.Label(rect,text,draw);
        }
        private bool PlayerTextButton(Rect rect,string text,GUIStyle style,TextArea area=TextArea.Screen)
        {
            // Only playlist rows receive these backgrounds; casing buttons stay unchanged.
            if(area==TextArea.Screen && (style==uiTrack || style==uiSelectedTrack))
            {
                bool selected=style==uiSelectedTrack;
                if(normalPlaylistRow==null) { normalPlaylistRow=new GUIStyle(uiTrack); selectedPlaylistRow=new GUIStyle(uiSelectedTrack); }
                var row=selected ? selectedPlaylistRow : normalPlaylistRow;
                row.font=style.font; row.fontSize=style.fontSize; row.padding=style.padding;
                row.normal.textColor=style.normal.textColor;
                row.hover.textColor=selected ? style.normal.textColor : themeHover;
                var normal=themeNormalBackground; normal.a=Mathf.Clamp01(themeNormalOpacity);
                var hover=themeHoverBackground; hover.a=Mathf.Clamp01(themeHoverOpacity);
                var selection=themeSelectedBackground; selection.a=Mathf.Clamp01(themeSelectedOpacity);
                row.normal.background=ControlTexture(selected ? 6 : 4,selected ? selection : normal);
                row.hover.background=ControlTexture(selected ? 6 : 5,selected ? selection : hover);
                row.active.background=row.hover.background; row.focused.background=row.normal.background;
                style=row;
            }
            bool clicked=GUI.Button(rect,"",style);
            if(Event.current.type==EventType.Repaint)
            {
                var draw=TextCopy(buttonTextStyles,ThemeStyle(style,area));
                draw.normal.background=null;
                if(area==TextArea.Screen && rect.Contains(Event.current.mousePosition)) draw.normal.textColor=style.hover.textColor;
                SetLabelStates(draw, draw.normal.textColor);
                DrawTextOutline(rect,text,draw,area);
                GUI.Label(rect,text,draw);
            }
            return clicked;
        }
        private Vector2[] OutlinePoints(float radius)
        {
            if(outlineOffsets.TryGetValue(radius,out var points)) return points;
            var offsets=new List<Vector2>{Vector2.zero};
            // Filled rings avoid gaps in thick outlines; at most 65 draws per outlined label.
            for(int ring=1;ring<=Mathf.CeilToInt(radius);ring++)
            {
                float r=Mathf.Min(ring,radius);
                for(int i=0;i<16;i++)
                {
                    float angle=i*Mathf.PI/8;
                    offsets.Add(new Vector2(Mathf.Cos(angle)*r,Mathf.Sin(angle)*r));
                }
            }
            points=offsets.ToArray(); outlineOffsets[radius]=points; return points;
        }
        private void DrawTextOutline(Rect rect,string text,GUIStyle style,TextArea area)
        {
            var region=area==TextArea.Screen ? screenTheme : casingTheme;
            if(!region.Outline || region.OutlineWidth<=0 || Event.current.type!=EventType.Repaint || string.IsNullOrEmpty(text)) return;
            var outlineStyle=TextCopy(outlineStyles,style);
            SetLabelStates(outlineStyle, region.OutlineColor);
            outlineStyle.fontStyle=ResolvePlayerFont(region.OutlineFontStyle,style.fontStyle);
            float scale=playerWindow.height/768f;
            foreach(var offset in OutlinePoints(region.OutlineWidth))
                GUI.Label(new Rect(rect.x+offset.x*scale,rect.y+offset.y*scale,rect.width,rect.height),text,outlineStyle);
        }
    }
}
