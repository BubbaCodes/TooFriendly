using System;
using Dalamud.Interface;

namespace TooFriendly;

public enum FriendIconPreset
{
    Heart,
    Star,
    Circle,
    Diamond,
    Clover,
}

internal static class FriendIcons
{
    public static string GetGlyph(FriendIconPreset preset) => (preset switch
    {
        FriendIconPreset.Heart => FontAwesomeIcon.Heart,
        FriendIconPreset.Star => FontAwesomeIcon.Star,
        FriendIconPreset.Circle => FontAwesomeIcon.Circle,
        FriendIconPreset.Diamond => FontAwesomeIcon.Diamond,
        FriendIconPreset.Clover => FontAwesomeIcon.Clover,
        _ => throw new ArgumentOutOfRangeException(nameof(preset), preset, "Unknown friend icon preset."),
    }).ToIconString();
}
