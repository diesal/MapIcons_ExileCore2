using SColor = System.Drawing.Color;

namespace DieselTools.ExileCore2;

public static partial class DT {
    public static class Colors {

        public static readonly SColor WindowBackground = SColor.FromArgb(0, 0, 0);
        public static readonly SColor Highlight = Color.FromRGBA(255, 255, 255, 30);

        public static readonly SColor Border = SColor.FromArgb(0, 0, 0);

        public static readonly SColor Panel = Color.FromHSLA(220, .15f, .19f);
        public static readonly SColor PanelInnerGlow = Color.FromRGBA(255, 255, 255, 10);

        public static readonly SColor SwatchInnerGlow = Color.FromRGBA(255, 255, 255, 15);

        public static readonly SColor ControlRed = SColor.FromArgb(130, 23, 23);
        public static readonly SColor ControlGreen = SColor.FromArgb(27, 152, 27);
        public static readonly SColor ControlBlue = SColor.FromArgb(25, 128, 230);
        public static readonly SColor ControlOrange = SColor.FromArgb(173, 81, 31);
        public static readonly SColor ControlYellow = SColor.FromArgb(188, 161, 21);
        public static readonly SColor ControlPurple = SColor.FromArgb(119, 31, 173);
        public static readonly SColor ControlPink = SColor.FromArgb(173, 31, 93);

        public static readonly SColor ControlOuterGlow = Color.FromRGBA(255, 255, 255, 5);
        public static readonly SColor ControlInnerGlow = Color.FromRGBA(255, 255, 255, 12);
        public static readonly SColor ControlText = Color.FromHSLA(220, .15f, .90f);
        public static readonly SColor Input = Color.FromHSLA(220, .15f, .12f);
        public static readonly SColor Button = Color.FromHSLA(220, .15f, .30f);
        public static readonly SColor ButtonChecked = ControlBlue;
        public static readonly SColor ButtonHovered = Highlight;

    }

}
