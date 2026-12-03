using System.Numerics;
using Dalamud.Bindings.ImGui;

namespace TooFriendly.Windows;

internal sealed record GameUiTheme(
    string Name,
    Vector4 Background,
    Vector4 Surface,
    Vector4 Text,
    Vector4 Accent)
{
    public Vector4 WarningColor => Background.X > 0.5f ? Rgb(0x805000) : Rgb(0xFFD04D);
    public Vector4 SuccessColor => Background.X > 0.5f ? Rgb(0x17652C) : Rgb(0x59FF73);

    public static GameUiTheme? Get(byte theme) => theme switch
    {
        0 => new("Dark", Rgb(0x242424), Rgb(0x383838), Rgb(0xEEE8D5), Rgb(0xB9A779)),
        1 => new("Light", Rgb(0xD6D1C6), Rgb(0xEAE6DC), Rgb(0x292620), Rgb(0x6B552A)),
        2 => new("FF Classic", Rgb(0x101D64), Rgb(0x24367A), Rgb(0xF5F5FF), Rgb(0xC5CBE8)),
        3 => new("Clear Blue", Rgb(0x142C40), Rgb(0x24465C), Rgb(0xE4F3FA), Rgb(0x8ABDD6)),
        4 => new("Clear White", Rgb(0xDFE5E8), Rgb(0xF1F4F5), Rgb(0x253139), Rgb(0x476675)),
        5 => new("Clear Green", Rgb(0x172F29), Rgb(0x29493E), Rgb(0xE5F2E9), Rgb(0x9CC8AA)),
        6 => new("Clear Gray", Rgb(0x2C3036), Rgb(0x41464D), Rgb(0xEDF0F3), Rgb(0xB1BCC9)),
        _ => null,
    };

    public int PushColors()
    {
        var count = 0;
        var hover = Vector4.Lerp(Surface, Accent, 0.15f);
        var active = Vector4.Lerp(Surface, Accent, 0.3f);
        Push(ImGuiCol.Text, Text);
        Push(ImGuiCol.TextDisabled, Vector4.Lerp(Text, Background, 0.35f));
        Push(ImGuiCol.WindowBg, Background);
        Push(ImGuiCol.ChildBg, Background);
        Push(ImGuiCol.PopupBg, Background);
        Push(ImGuiCol.Border, Vector4.Lerp(Surface, Accent, 0.5f));
        Push(ImGuiCol.FrameBg, Surface);
        Push(ImGuiCol.FrameBgHovered, hover);
        Push(ImGuiCol.FrameBgActive, active);
        Push(ImGuiCol.TitleBg, Surface);
        Push(ImGuiCol.TitleBgActive, Surface);
        Push(ImGuiCol.TitleBgCollapsed, Background);
        Push(ImGuiCol.MenuBarBg, Surface);
        Push(ImGuiCol.ScrollbarBg, Background);
        Push(ImGuiCol.ScrollbarGrab, Surface);
        Push(ImGuiCol.ScrollbarGrabHovered, hover);
        Push(ImGuiCol.ScrollbarGrabActive, active);
        Push(ImGuiCol.CheckMark, Accent);
        Push(ImGuiCol.SliderGrab, Accent);
        Push(ImGuiCol.SliderGrabActive, Text);
        Push(ImGuiCol.Button, Surface);
        Push(ImGuiCol.ButtonHovered, hover);
        Push(ImGuiCol.ButtonActive, active);
        Push(ImGuiCol.Header, Surface);
        Push(ImGuiCol.HeaderHovered, hover);
        Push(ImGuiCol.HeaderActive, active);
        Push(ImGuiCol.Separator, Accent);
        Push(ImGuiCol.SeparatorHovered, Accent);
        Push(ImGuiCol.SeparatorActive, Text);
        Push(ImGuiCol.ResizeGrip, Surface);
        Push(ImGuiCol.ResizeGripHovered, hover);
        Push(ImGuiCol.ResizeGripActive, active);
        Push(ImGuiCol.TableHeaderBg, Surface);
        Push(ImGuiCol.TableBorderStrong, Accent);
        Push(ImGuiCol.TableBorderLight, Surface);
        Push(ImGuiCol.TextSelectedBg, active);
        Push(ImGuiCol.NavHighlight, Accent);
        return count;

        void Push(ImGuiCol target, Vector4 color)
        {
            ImGui.PushStyleColor(target, color);
            count++;
        }
    }

    private static Vector4 Rgb(uint rgb) =>
        new((rgb >> 16 & 0xFF) / 255f, (rgb >> 8 & 0xFF) / 255f, (rgb & 0xFF) / 255f, 1f);
}
