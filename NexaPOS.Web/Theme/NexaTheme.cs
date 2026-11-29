using MudBlazor;

namespace NexaPOS.Web.Theme;

public static class NexaTheme
{
    public static MudTheme Theme { get; } = new()
    {
        PaletteLight = new PaletteLight
        {
            Primary = "#6C3FD4",
            PrimaryContrastText = "#FFFFFF",
            Secondary = "#1976D2",
            SecondaryContrastText = "#FFFFFF",
            Tertiary = "#F59E0B",
            TertiaryContrastText = "#FFFFFF",
            Background = "#F5F6FB",
            Surface = "#FFFFFF",
            AppbarBackground = "#FFFFFF",
            AppbarText = "#1B2132",
            DrawerBackground = "#FFFFFF",
            DrawerText = "#344054",
            DrawerIcon = "#6C3FD4",
            TextPrimary = "#1B2132",
            TextSecondary = "#667085",
            TextDisabled = "#98A2B3",
            ActionDefault = "#667085",
            ActionDisabled = "#D0D5DD",
            ActionDisabledBackground = "#F2F4F7",
            Success = "#12A150",
            Warning = "#F59E0B",
            Error = "#E5383B",
            Info = "#2563EB",
            Divider = "#E6E8F0",
            LinesDefault = "#E6E8F0",
            LinesInputs = "#CBD0DC",
            TableLines = "#ECEEF4",
            TableStriped = "#FAFAFD",
            TableHover = "#F5F2FF",
            Dark = "#111827"
        },

        PaletteDark = new PaletteDark
        {
            Primary = "#8B5CF6",
            PrimaryContrastText = "#FFFFFF",
            Secondary = "#42A5F5",
            SecondaryContrastText = "#FFFFFF",
            Tertiary = "#FBBF24",
            TertiaryContrastText = "#111827",
            Background = "#0D0F15",
            Surface = "#161923",
            AppbarBackground = "#161923",
            AppbarText = "#F5F6FA",
            DrawerBackground = "#121520",
            DrawerText = "#CDD2DE",
            DrawerIcon = "#A78BFA",
            TextPrimary = "#F5F6FA",
            TextSecondary = "#98A2B3",
            TextDisabled = "#667085",
            ActionDefault = "#98A2B3",
            ActionDisabled = "#4B5563",
            ActionDisabledBackground = "#1F2430",
            Success = "#22C55E",
            Warning = "#F59E0B",
            Error = "#F0565A",
            Info = "#3B82F6",
            Divider = "#272C3A",
            LinesDefault = "#272C3A",
            LinesInputs = "#3A4152",
            TableLines = "#272C3A",
            TableStriped = "#1A1E29",
            TableHover = "#211B33",
            Dark = "#030712"
        },

        Typography = new Typography
        {
            Default = new DefaultTypography
            {
                FontFamily = new[] { "Vazirmatn", "Noto Sans Arabic", "Noto Sans", "Arial", "sans-serif" },
                FontSize = "0.875rem",
                LineHeight = "1.65"
            }
        },

        LayoutProperties = new LayoutProperties
        {
            DefaultBorderRadius = "12px",
            DrawerWidthLeft = "260px",
            DrawerWidthRight = "260px",
            AppbarHeight = "64px"
        }
    };
}