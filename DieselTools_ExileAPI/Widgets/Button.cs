using ImGuiNET;
using SColor = System.Drawing.Color;
using SVector2 = System.Numerics.Vector2;

namespace DieselTools.ExileCore2;

public static partial class DT {
    public static class Button {
        private enum ClickType
        {
            None,
            Left,
            Other
        }

        public class Options {
            public Tooltip.Options? Tooltip { get; set; }
            public SVector2 PositionOffset { get; set; } = new SVector2(0, 0);
            public int? Width { get; set; }
            public int? Height { get; set; }
            public SColor? BorderColor { get; set; } = SColor.Black;
            public SColor? OuterGlowColor { get; set; } = Colors.ControlOuterGlow;
            public SColor? InnerGlowColor { get; set; } = Colors.ControlInnerGlow;
            public SColor Color { get; set; } = Colors.Button;
            public SColor CheckedColor { get; set; } = Colors.ButtonChecked;
            public SColor HoveredColor { get; set; } = Colors.ButtonHovered;


            public string? Label { get; set; }

        }


        // Normal button
        public static bool Draw(string uniqueId, Options? options = null) {
            var clickType = InternalDraw(uniqueId, options, null);
            return clickType != ClickType.None;
        }
        // Toggleable button
        public static bool Draw(string uniqueId, ref bool checkedState, Options? options = null) {
            var clickType = InternalDraw(uniqueId, options, checkedState);
            if (clickType == ClickType.None) return false;
            if (clickType == ClickType.Left) {
                checkedState = !checkedState;
            }
            return true;
        }

        private static ClickType InternalDraw(string uniqueId, Options? options, bool? checkedState) {
            if (string.IsNullOrEmpty(uniqueId)) throw new ArgumentException("uniqueId cannot be null or empty", nameof(uniqueId));
            if (options == null) throw new ArgumentNullException(nameof(options), "Options cannot be null");

            // calc 
            var pos = ImGui.GetCursorScreenPos() + options.PositionOffset;
            var width = options.Width ?? ImGui.GetContentRegionAvail().X;
            var height = options.Height ?? ImGui.GetFrameHeight();
            var textSize = new SVector2(0, 0);
            var textPos = new SVector2(0, 0);
            if (!string.IsNullOrEmpty(options.Label)) {
                textSize = ImGui.CalcTextSize(options.Label);
                textPos = pos + new SVector2(
                    (float)Math.Round((width - textSize.X) / 2),
                    (float)Math.Ceiling((height - textSize.Y) / 2) - 2
                );
            }
            uint fillColor = (checkedState.HasValue && checkedState.Value) ? options.CheckedColor.ToImGui() : options.Color.ToImGui();

            // draw
            var drawList = ImGui.GetWindowDrawList();
            drawList.AddRectFilled(pos, pos + new SVector2(width, height), fillColor);
            if (options.BorderColor != null) drawList.AddRect(pos, pos + new SVector2(width, height), options.BorderColor.Value.ToImGui() );
            if (options.OuterGlowColor != null) drawList.AddRect(pos, pos + new SVector2(width, height), options.OuterGlowColor.Value.ToImGui() );

            ImGui.SetCursorScreenPos(pos);
            ImGui.InvisibleButton($"##{uniqueId}", new SVector2(width, height));
            if (ImGui.IsItemHovered()) { 
                drawList.AddRectFilled(pos + new SVector2(1, 1), pos + new SVector2(width - 1, height - 1), options.HoveredColor.ToImGui());
                if (textSize.X > 0) drawList.AddText(textPos, SColor.White.ToImGui(), options.Label);
                if (options.Tooltip != null)
                    Tooltip.Draw(options.Tooltip);
            }
            else if (textSize.X > 0) {
                drawList.AddText(textPos, Colors.ControlText.ToImGui(), options.Label);
            }

            if (options.InnerGlowColor != null) drawList.AddRect(pos + new SVector2(1, 1), pos + new SVector2(width - 1, height - 1), options.InnerGlowColor.Value.ToImGui());

            if (ImGui.IsItemClicked(ImGuiMouseButton.Right)) {
                return ClickType.Other; // Right click
            }
            if (ImGui.IsItemClicked(ImGuiMouseButton.Left)) {
                return ClickType.Left; // Left click
            }
            return ClickType.None;
        }




    }

}
