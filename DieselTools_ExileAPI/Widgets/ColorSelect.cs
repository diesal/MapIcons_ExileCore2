using ImGuiNET;
using SVector2 = System.Numerics.Vector2;
using SVector4 = System.Numerics.Vector4;
using SColor = System.Drawing.Color;
using ExileCore2.Shared.Helpers;


namespace DieselTools.ExileCore2;

public static partial class DT {
    public static class ColorSelect {

        public class Options
        {
            public SVector2? ColorPickerWindowOffset;
            public SVector2? Size;
            public SColor BorderColor = SColor.Black;
        }

        private static void InternalDraw(string uniqueID, string label, ref SColor color, Options options = null) {
            if (options == null) options = new Options();

            var size = options.Size ?? new SVector2(ImGui.GetFrameHeight(), ImGui.GetFrameHeight());
            var pos = ImGui.GetCursorScreenPos();
            var buttonClicked = ImGui.InvisibleButton($"##{uniqueID}InvisibleButton", size);
            var drawList = ImGui.GetWindowDrawList();
            DT.Draw.Checkerboard(pos, size.X, size.Y);
            drawList.AddRectFilled(pos, pos + size, color.ToImGui() );
            drawList.AddRect(pos, pos + size, options.BorderColor.ToImGui() );
            // tooltip 
            if (ImGui.IsItemHovered()) {
                Tooltip.Draw(new Tooltip.Options {
                    Lines = new List<Tooltip.Line> {
                new Tooltip.Title { Text = label },
                new Tooltip.Separator(),
                new Tooltip.DoubleLine { LeftText = "RGBA:", RightText = $"{color.R},{color.G},{color.B},{color.A}" },
                new Tooltip.DoubleLine { LeftText = "HEX:", RightText = $"#{color.ToHex()}" },
            }
                });
            }
            if (buttonClicked) ColorPicker.Open(uniqueID, color, options.ColorPickerWindowOffset);
            ColorPicker.Draw(uniqueID, ref color, new ColorPicker.Options { Title = label });
        }

        /// <summary>
        /// Draws a color swatch widget for the specified color.
        /// When the swatch is clicked, a color picker popup appears. 
        /// </summary>
        public static void Draw(string uniqueID, string label, ref SColor color, Options options = null) {
            InternalDraw(uniqueID, label, ref color, options);
        }

    }
}
