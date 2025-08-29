using ImGuiNET;
using SColor = System.Drawing.Color;
using SVector2 = System.Numerics.Vector2;
using SVector4 = System.Numerics.Vector4;


namespace DieselTools.ExileCore2;

public static partial class DT {
    public static class Panel {
        private static readonly Dictionary<string, Options> panelOptions = new();

        public class Options
        {
            /// <summary> X=Top, Y=Right, Z=Bottom, W=Left, right padding has to be manually implemented by you </summary>
            public SVector4 Padding { get; set; } = new SVector4(4, 4, 4, 4); // top, right, bottom, left
            /// <summary> null = auto-size to content, &lt;0 = fill space - value, &gt;0 = fixed pixel width </summary>
            public int? Width { get; set; }
            /// <summary> null = auto-size to content, &lt;0 = fill space - value, &gt;0 = fixed pixel width </summary>
            public int? Height { get; set; }
            public SColor Color { get; set; } = Colors.Panel;
            public SColor InnerGlowColor { get; set; } = Colors.PanelInnerGlow;

            public bool Debug { get; set; } = false;
        }

        public static bool Begin(string uniqueID, Options options) {
            if (string.IsNullOrEmpty(uniqueID)) throw new ArgumentException("uniqueID cannot be null or empty", nameof(uniqueID));
            if (options == null) throw new ArgumentNullException(nameof(options), "Options cannot be null");

            panelOptions[uniqueID] = options;

            var avail = ImGui.GetContentRegionAvail();
            var flags = ImGuiChildFlags.None;

            // get panel size
            SVector2 panelSize = new(0, 0);
            if (options.Width.HasValue) {
                if (options.Width.Value <= 0) { // fill space - value
                    panelSize.X = avail.X + options.Width.Value;
                }
                else panelSize.X = options.Width.Value;
            }
            else flags |= ImGuiChildFlags.AutoResizeX; // auto-size

            if (options.Height.HasValue) {
                if (options.Height.Value <= 0) { // fill space - value 
                    panelSize.Y = avail.Y + options.Height.Value;
                }
                else panelSize.Y = options.Height.Value;
            }
            else flags |= ImGuiChildFlags.AutoResizeY; // auto-size

            // draw child
            ImGui.PushStyleColor(ImGuiCol.ChildBg, 0);
            ImGui.PushStyleVar(ImGuiStyleVar.WindowPadding, 10);
            ImGui.BeginChild(uniqueID, panelSize, flags, ImGuiWindowFlags.NoScrollbar | ImGuiWindowFlags.NoScrollWithMouse);

            // Draw custom background
            var childPos = ImGui.GetWindowPos();
            var childSize = ImGui.GetWindowSize();
            var bgMin = childPos;
            var bgMax = new SVector2(childPos.X + childSize.X, childPos.Y + childSize.Y);

            var drawList = ImGui.GetWindowDrawList();
            drawList.AddRectFilled(bgMin, bgMax, options.Color.ToImGui() );
            drawList.AddRect(bgMin, bgMax, options.InnerGlowColor.ToImGui() );

            // Padding top
            if (options.Padding.X > 0) ImGui.Dummy(new SVector2(0, options.Padding.X));
            // Indent for left padding
            if (options.Padding.W > 0) ImGui.Indent(options.Padding.W);

            return true;
        }
        public static void End(string uniqueID) {
            var options = panelOptions.ContainsKey(uniqueID) ? panelOptions[uniqueID] : null;
            if (options == null) throw new ArgumentException($"No options found for panel with uniqueID '{uniqueID}'. Did you forget to call Panel.Begin()?", nameof(uniqueID));

            // Padding bottom
            if (options.Padding.Z > 0) ImGui.Dummy(new SVector2(0, options.Padding.Z));
            // Unindent left padding
            if (options.Padding.W > 0) ImGui.Unindent(options.Padding.W);
            ImGui.EndChild();
            ImGui.PopStyleColor();
        }



    }
}
