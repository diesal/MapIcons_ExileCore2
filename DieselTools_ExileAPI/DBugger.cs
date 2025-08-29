using ImGuiNET;
using System.Text;
using SColor = System.Drawing.Color;
using SVector2 = System.Numerics.Vector2;

namespace DieselTools.ExileCore2;

public class DBuggerSettings
{
    public bool ShowLog = false;
    public bool ShowToolbar = false;
    public bool ShowMonitor = false;
    public bool ShowPanelDebug = false;

    public int MaxLogEntries = 500; // Maximum number of log entries to keep

    public Dictionary<string, bool> CategoryPanelsCollapsed = new Dictionary<string, bool>();

    public SColor[] buttonColors = new SColor[]{
        DT.Colors.Button,
        DT.Colors.Button,
        DT.Colors.Button,
        DT.Colors.Button,
        DT.Colors.Button,
        DT.Colors.Button,
        DT.Colors.Button,
        DT.Colors.Button,
        DT.Colors.Button,
        DT.Colors.Button,
    };
}

public static class DBugger {

    private static class _Logger
    {
        private const uint BUFFER_SIZE = (uint)65536; // 64 KB buffer size
        private static readonly LinkedList<(DateTime Date, string Description, int Count)> _logEntries = new();
        private static string _logText = string.Empty;
        private static string _lastEntry = string.Empty;
        private static int _repeatCount = 1;
        public static void AddLogEntry(string entry) {
            if (_logEntries.Count > 0 && entry == _logEntries.Last.Value.Description) {
                var last = _logEntries.Last.Value;
                _logEntries.RemoveLast();
                _logEntries.AddLast((DateTime.Now, entry, last.Count + 1));
            }
            else {
                _repeatCount = 1;
                _lastEntry = entry;
                _logEntries.AddLast((DateTime.Now, entry, 1));
            }
            while (_logEntries.Count > Settings.MaxLogEntries)
                _logEntries.RemoveFirst();
        }
        public static void Clear() {
            _logEntries.Clear();
            _lastEntry = null;
            _repeatCount = 1;
        }
        public static void Render(bool newestFirst = false) {
            if (DT.Window.Begin($"{PluginName}Log", ref Settings.ShowLog, new DT.Window.Options { Title = $"{PluginName} DBugger Log", Resizable = true })) {
                var contentPos = ImGui.GetCursorScreenPos();
                ImGui.Indent(2);

                ImGui.PushStyleVar(ImGuiStyleVar.ItemSpacing, new SVector2(1, 0));
                if (DT.Button.Draw($"{PluginName}LogClear", new DT.Button.Options { Label = "Clear", Width = 80, Height = 22, Tooltip = DT.Tooltip.BasicOptions("Clear Log History") })) {
                    Clear();
                }
                ImGui.SameLine();
                LogHeader?.Invoke(80, 22);
                ImGui.PopStyleVar();

                ImGui.Dummy(new SVector2(0, 2));
                ImGui.Indent(1);

                var panelName = $"{PluginName}LogPanel";
                if (DT.Panel.Begin(panelName, new DT.Panel.Options { Width = -3, Height = -3 })) {

                    var logString = new StringBuilder((int)BUFFER_SIZE);
                    var entries = newestFirst ? _logEntries.Reverse() : _logEntries;
                    foreach (var (dateTime, message, count) in entries) {
                        var display = count > 1 ? $"[{count}] {message}" : message;
                        logString.AppendLine($"{dateTime:HH:mm:ss.fff}: {display}");
                    }
                    string logText = logString.ToString();
                    var avail = ImGui.GetContentRegionAvail();
                    ImGui.InputTextMultiline($"{PluginName}LogText", ref logText, BUFFER_SIZE, new SVector2(avail.X - 4, avail.Y - 4), ImGuiInputTextFlags.ReadOnly);

                    DT.Panel.End(panelName);
                }

                ImGui.Unindent(3);
                DT.Window.End();
            }

        }
    }

    public static string PluginName { get; set; } = "place_holder";
    public static DBuggerSettings Settings { get; set; } = new();

    public static DT.FloatingToolbar.Options ToolbarOptions = new();

    public static Action<int, int > LogHeader;

    public static void Log(string message, bool whenVisibleOnly = true) {
        if (!whenVisibleOnly || Settings.ShowLog) {
            _Logger.AddLogEntry(message);
        }
    }
    public static void ClearLog() {
        _Logger.Clear();
    }



    public static void Render() {
        if (Settings.ShowToolbar) DT.FloatingToolbar.Draw($"{PluginName}DBuggerToolbar", ToolbarOptions);

        //_Monitor.Render();
        _Logger.Render();
        //_PanelDebug.Render();
    }



}
