using System;
using System.Collections.Generic;
using Dalamud.Configuration;

namespace TooFriendly;

[Serializable]
public enum CharacterVerificationStatus
{
    NotChecked,
    Checking,
    Found,
    NotFound,
    LookupFailed,
}

[Serializable]
public sealed class Configuration : IPluginConfiguration
{
    public const uint DefaultFriendIconColor = 0xFF73FF59;

    public int Version { get; set; } = 3;
    public int FriendLimit { get; set; } = 1000;
    public uint StoredOnlyFriendColor { get; set; } = 0xFF80D0FF;
    public float NearbyRangeYalms { get; set; } = 100f;
    // Keep the original key so saved nameplate visibility survives the icon update.
    public bool ShowNameplateHearts { get; set; } = true;
    public FriendIconPreset FriendIcon { get; set; } = FriendIconPreset.Heart;
    public uint FriendIconColor { get; set; } = DefaultFriendIconColor;
    public List<FriendRecord> Friends { get; set; } = new();

    public void Save()
    {
        Plugin.PluginInterface.SavePluginConfig(this);
    }
}

[Serializable]
public sealed class FriendRecord
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public string World { get; set; } = string.Empty;
    public string DataCenter { get; set; } = string.Empty;
    public string MetWorld { get; set; } = string.Empty;
    public string MetDataCenter { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string MetNote { get; set; } = string.Empty;
    public ushort HomeWorldId { get; set; }
    public uint LodestoneRegionId { get; set; }
    public ulong ContentId { get; set; }
    public bool IsGameFriend { get; set; }
    public DateTime? AddedAtUtc { get; set; }
    public CharacterVerificationStatus VerificationStatus { get; set; }
    public DateTime? LastCheckedUtc { get; set; }
    public string VerificationMessage { get; set; } = string.Empty;
}

public sealed record MeetingLocation(string DataCenter, string World, string Place);
