using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Text;
using System.Windows.Forms;

[assembly: AssemblyTitle("Play Nacho Launcher")]
[assembly: AssemblyDescription("Play Nacho Launcher - starts the engine with the RDNA 1 / Series S profile already applied")]
[assembly: AssemblyProduct("nacho")]

static class Program
{
    const string Title = "Play Nacho Launcher";
    const string GameExe = "game_scarlett_master.exe";

    static readonly string[] ControlOptions =
    {
        "profile", "enabled", "sensitivity", "invert_y", "wheel_invert",
        "vehicle_auto_center", "keyboard_driving", "walk_scale", "ads_sensitivity",
        "lmb_melee", "stick_drag_range", "flight_mouse"
    };

    [STAThread]
    static void Main()
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        try
        {
            string root = AppDomain.CurrentDomain.BaseDirectory.TrimEnd(Path.DirectorySeparatorChar);
            string iniPath = Path.Combine(root, "launcher.ini");
            string larpExe = Path.Combine(root, @"bin\larp.exe");
            if (!File.Exists(larpExe))
            {
                MessageBox.Show(
                    "bin\\larp.exe is missing.\n\nExtract the whole nacho package again.",
                    Title, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!File.Exists(Path.Combine(root, @"bin\fsr\amd_fidelityfx_loader_dx12.dll")) ||
                !File.Exists(Path.Combine(root, @"bin\D3D12\D3D12Core.dll")))
            {
                MessageBox.Show(
                    "The Agility SDK or FSR files are missing.\n\nExtract the whole nacho package again.",
                    Title, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Dictionary<string, string> existing = ReadIni(iniPath);
            string gameDir = Get(existing, "game_dir", "").Trim();
            if (!IsGame(gameDir))
            {
                using (var dlg = new FolderBrowserDialog())
                {
                    dlg.Description = "Select the folder that contains game_scarlett_master.exe";
                    dlg.ShowNewFolderButton = false;
                    if (dlg.ShowDialog() != DialogResult.OK) return;
                    gameDir = dlg.SelectedPath;
                }
                if (!IsGame(gameDir))
                {
                    MessageBox.Show(
                        "That folder does not contain game_scarlett_master.exe.\n\nPick the folder that holds the game, not the nacho folder.",
                        Title, MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            gameDir = gameDir.TrimEnd('\\');

            // First run writes the profile defaults; later launches keep what F10/launcher saved.
            // Only frame generation stays forced off.
            string uiLanguage = Get(existing, "ui_language", "");
            if (!File.Exists(iniPath)) WriteLauncherIni(iniPath, gameDir, uiLanguage);
            else UpdateLauncherIni(iniPath, gameDir);

            for (int i = 0; i < 3; i++)
            {
                string d = Path.Combine(root, i == 0 ? "data" : (i == 1 ? "cache" : "logs"));
                Directory.CreateDirectory(d);
            }
            ApplyKeyboard(root);

            string titleId = TitleId(gameDir);
            if (titleId != null)
            {
                string data = Path.Combine(root, @"data\" + titleId);
                EnsureGameSettings(data);
            }

            CreateShortcut(root);

            var psi = new ProcessStartInfo();
            psi.FileName = Environment.GetEnvironmentVariable("ComSpec");
            if (string.IsNullOrEmpty(psi.FileName))
                psi.FileName = Path.Combine(Environment.SystemDirectory, "cmd.exe");
            psi.WorkingDirectory = root;
            psi.UseShellExecute = false;
            psi.CreateNoWindow = true;
            psi.WindowStyle = ProcessWindowStyle.Hidden;

            // Only this launcher's own LARP_* variables are passed on.
            var inherited = new List<string>();
            foreach (string key in psi.EnvironmentVariables.Keys) inherited.Add(key);
            foreach (string key in inherited)
            {
                if (key.StartsWith("LARP_", StringComparison.OrdinalIgnoreCase))
                    psi.EnvironmentVariables.Remove(key);
            }

            psi.EnvironmentVariables["LARP_GAME_DIR"] = gameDir;
            psi.EnvironmentVariables["LARP_SKIP_INTRO"] = "0";
            psi.EnvironmentVariables["LARP_DATA_DIR"] = Path.Combine(root, "data");
            psi.EnvironmentVariables["LARP_CACHE_DIR"] = Path.Combine(root, "cache");
            psi.EnvironmentVariables["LARP_FSR_PATH"] = Path.Combine(root, @"bin\fsr");
            psi.EnvironmentVariables["LARP_FSR_VERSION"] = "3";
            psi.EnvironmentVariables["LARP_MNK"] = "0";
            psi.EnvironmentVariables["LARP_CONTROLS_INI"] = Path.Combine(root, "controls.ini");
            psi.EnvironmentVariables["LARP_PIPELINE_HOLD"] = "all";
            psi.EnvironmentVariables["LARP_PIPELINE_BACKGROUND_THREADS"] = "2";
            if (Environment.ProcessorCount >= 5 && Environment.ProcessorCount <= 8)
                psi.EnvironmentVariables["LARP_DSTORAGE_WORKERS"] = "4";
            psi.EnvironmentVariables["LARP_MESH_REUSE_ARGS"] = "1";
            psi.EnvironmentVariables["LARP_MESH_SKIP_BINDS"] = "1";
            psi.EnvironmentVariables["LARP_MESH_DEFER_PIPELINE"] = "1";
            // 1.0.8's play-rx5700xt.cmd sets this; without it records draws that read
            // barycentrics keep the extra geometry stage (documented ~0.7 ms less).
            psi.EnvironmentVariables["LARP_RECORDS_CORNER_WEIGHTS"] = "1";
            psi.EnvironmentVariables["LARP_AMBIENT_DAYLIGHT"] = "1";
            psi.EnvironmentVariables["LARP_AMBIENT_ROOMS"] = "1";
            psi.EnvironmentVariables["LARP_SUBRENDER_WORKERS"] = "5";
            psi.EnvironmentVariables["LARP_FRAME_GENERATION"] = "off";

            if (titleId == null)
            {
                // No MicrosoftGame.config title id: the engine takes the choices as variables.
                psi.EnvironmentVariables["LARP_DISPLAY_MODE"] = "borderless";
                psi.EnvironmentVariables["LARP_UPSCALER"] = "fsr";
                psi.EnvironmentVariables["LARP_UPSCALER_SCALE"] = "0.58";
                psi.EnvironmentVariables["LARP_FRAME_RATE"] = "30";
                psi.EnvironmentVariables["LARP_SHARPENING"] = "0.6";
                psi.EnvironmentVariables["LARP_TEXTURE_DETAIL"] = "1 level down";
                psi.EnvironmentVariables["LARP_FIRST_PERSON"] = "off";
                psi.EnvironmentVariables["LARP_PROMPTS"] = "auto";
                psi.EnvironmentVariables["LARP_CONTROLS"] = "auto";
                psi.EnvironmentVariables["LARP_DS_TRIGGERS"] = "0";
                psi.EnvironmentVariables["LARP_PERF_OVERLAY"] = "0";
            }

            // Optional overrides for troubleshooting: LARP_* lines in user.env.
            // Frame generation is locked off regardless of user.env.
            ApplyUserEnv(psi, root);
            psi.EnvironmentVariables["LARP_FRAME_GENERATION"] = "off";

            string gameExe = Path.Combine(gameDir, GameExe);
            string args = "run \"" + gameExe + "\" --execute --console series-s --stream-budget 2500";
            psi.Arguments = "/d /s /c \"\"bin\\larp.exe\" " + args +
                            " >logs\\play-out.log 2>logs\\play.log\"";
            Process.Start(psi);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, Title, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    static void ApplyUserEnv(ProcessStartInfo psi, string root)
    {
        string path = Path.Combine(root, "user.env");
        if (!File.Exists(path)) return;
        try
        {
            foreach (string raw in File.ReadAllLines(path))
            {
                string line = raw.TrimStart('\uFEFF').Trim();
                if (line.Length == 0 || line.StartsWith("#") || line.StartsWith(";")) continue;
                int eq = line.IndexOf('=');
                if (eq <= 0) continue;
                string key = line.Substring(0, eq).Trim().ToUpperInvariant();
                string val = line.Substring(eq + 1).Trim();
                if (!key.StartsWith("LARP_") || key.Length <= 5) continue;
                if (key.Equals("LARP_FRAME_GENERATION", StringComparison.OrdinalIgnoreCase)) continue;
                bool ok = true;
                for (int i = 5; i < key.Length; i++)
                {
                    char c = key[i];
                    if (!(c == '_' || (c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9'))) { ok = false; break; }
                }
                if (ok) psi.EnvironmentVariables[key] = val;
            }
        }
        catch { }
    }

    static bool IsGame(string dir)
    {
        if (string.IsNullOrWhiteSpace(dir)) return false;
        try
        {
            var f = new FileInfo(Path.Combine(dir, GameExe));
            return f.Exists && f.Length >= (1L << 20);
        }
        catch { return false; }
    }

    static Dictionary<string, string> ReadIni(string path)
    {
        var d = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        try
        {
            if (!File.Exists(path)) return d;
            foreach (string raw in File.ReadAllLines(path))
            {
                string line = raw.TrimStart('\uFEFF');
                int eq = line.IndexOf('=');
                if (eq < 0) continue;
                string k = line.Substring(0, eq).Trim();
                if (k.Length == 0) continue;
                d[k] = line.Substring(eq + 1).Trim();
            }
        }
        catch { }
        return d;
    }

    static string Get(Dictionary<string, string> d, string key, string fallback)
    {
        string v;
        return d.TryGetValue(key, out v) ? v : fallback;
    }

    static void WriteLauncherIni(string path, string gameDir, string uiLanguage)
    {
        var v = new List<KeyValuePair<string, string>>();
        Action<string, string> add = delegate(string k, string x) { v.Add(new KeyValuePair<string, string>(k, x)); };
        add("ui_language", uiLanguage);
        add("game_dir", gameDir);
        add("console", "series-s");
        add("language", "auto");
        add("skip_intro", "off");
        add("window_mode", "borderless");
        add("resolution", "default");
        add("screen_size", "on");
        add("frame_rate", "30");
        add("hdr", "off");
        add("exposure", "0");
        add("upscaler", "fsr balanced");
        add("fsr_version", "3.1");
        add("dlss_model", "e");
        add("sharpening", "0.6");
        add("frame_generation", "off");
        add("texture_detail", "1 level down");
        add("stream_budget", "2500");
        add("input", "auto");
        add("keyboard", "classic");
        add("darner_mouse", "off");
        add("mouse_sens", "1.0");
        add("invert_y", "off");
        add("prompts", "auto");
        add("ds_triggers", "off");
        add("first_person", "off");
        add("perf_panel", "off");
        add("audio_lock", "auto");
        add("metrics", "off");
        add("pipelines_all", "on");
        add("pipeline_wait", "off");
        add("mesh_batch", "32");
        add("cpu_reuse", "on");
        add("mesh_defer", "on");
        add("interior_light", "on");
        add("cpu_workers", "5");
        add("world_lod", "0.5");
        add("extra", "");
        add("close_on_play", "on");
        add("last_tab", "game");
        add("nv_heap", "ask");
        add("nv_heap_crash", "0");
        add("update_check", "on");
        add("saves_import", "ask");
        add("crash_seen", "0");
        SetIniValues(path, v, null);
    }

    static void UpdateLauncherIni(string path, string gameDir)
    {
        var cur = ReadIni(path);
        var v = new List<KeyValuePair<string, string>>();
        v.Add(new KeyValuePair<string, string>("ui_language", Get(cur, "ui_language", "")));
        v.Add(new KeyValuePair<string, string>("game_dir", gameDir));
        v.Add(new KeyValuePair<string, string>("frame_generation", "off"));
        SetIniValues(path, v, new[] { "frame_generator" });
    }

    static void EnsureGameSettings(string dataDir)
    {
        Directory.CreateDirectory(dataDir);
        string settingsPath = Path.Combine(dataDir, "settings.ini");
        if (!File.Exists(settingsPath))
        {
            var file = new List<KeyValuePair<string, string>>();
            Action<string, string> a = delegate(string k, string x) { file.Add(new KeyValuePair<string, string>(k, x)); };
            a("language", "default");
            a("resolution", "default");
            a("frame_rate", "30");
            a("upscaler", "fsr");
            a("upscaler_mode", "balanced");
            a("upscaler_sharpening", "0.6");
            a("frame_generation", "off");
            a("exposure", "default");
            a("lod_scale", "0.5");
            a("texture_detail", "1 level down");
            a("first_person", "off");
            a("darner_mouse", "off");
            a("borderless", "on");
            SetIniValues(settingsPath, file, new[] { "frame_generator" });
        }
        else
        {
            // Keep the player's F10 choices; only frame generation stays forced off.
            var only = new List<KeyValuePair<string, string>>();
            only.Add(new KeyValuePair<string, string>("frame_generation", "off"));
            SetIniValues(settingsPath, only, new[] { "frame_generator" });
        }

        string menuPath = Path.Combine(dataDir, "menu_style.ini");
        if (!File.Exists(menuPath))
        {
            var menu = new List<KeyValuePair<string, string>>();
            menu.Add(new KeyValuePair<string, string>("prompts", "auto"));
            menu.Add(new KeyValuePair<string, string>("controls", "auto"));
            menu.Add(new KeyValuePair<string, string>("ds_triggers", "0"));
            menu.Add(new KeyValuePair<string, string>("perf_overlay", "0"));
            SetIniValues(menuPath, menu, null);
        }
    }

    static void ApplyKeyboard(string root)
    {
        string path = Path.Combine(root, "controls.ini");
        var lines = new List<string>();
        if (File.Exists(path))
        {
            try { lines.AddRange(File.ReadAllLines(path)); } catch { }
        }
        string profile = null;
        foreach (string raw in lines)
        {
            string line = raw.TrimStart('\uFEFF', ' ', '\t');
            int eq = line.IndexOf('=');
            if (eq < 0) continue;
            if (line.Substring(0, eq).Trim().Equals("profile", StringComparison.OrdinalIgnoreCase))
                profile = line.Substring(eq + 1).Trim();
        }
        if (profile == "classic") return;

        bool hasKeys = false;
        var keep = new List<string>();
        foreach (string raw in lines)
        {
            string line = raw.Trim();
            bool isKey = false;
            if (line.Length > 0 && !line.StartsWith(";") && !line.StartsWith("#") && !line.StartsWith("["))
            {
                int eq = line.IndexOf('=');
                if (eq > 0)
                {
                    string key = line.Substring(0, eq).Trim().ToLowerInvariant();
                    isKey = Array.IndexOf(ControlOptions, key) < 0;
                }
            }
            if (isKey) hasKeys = true; else keep.Add(raw);
        }
        if (hasKeys && File.Exists(path))
        {
            try { File.WriteAllText(Path.Combine(root, "controls.before-classic.ini"), string.Join("\r\n", lines.ToArray()) + "\r\n", new UTF8Encoding(false)); } catch { }
            string text = keep.Count > 0 ? string.Join("\r\n", keep.ToArray()) + "\r\n" : "";
            File.WriteAllText(path, text, new UTF8Encoding(false));
        }
        var v = new List<KeyValuePair<string, string>>();
        v.Add(new KeyValuePair<string, string>("profile", "classic"));
        SetIniValues(path, v, null);
    }

    static bool IsKeyLine(string raw, string key)
    {
        string t = raw.TrimStart('\uFEFF', ' ', '\t');
        if (t.Length < key.Length) return false;
        if (string.Compare(t, 0, key, 0, key.Length, StringComparison.OrdinalIgnoreCase) != 0) return false;
        return t.Substring(key.Length).TrimStart(' ', '\t').StartsWith("=");
    }

    static void SetIniValues(string path, List<KeyValuePair<string, string>> values, string[] removeKeys)
    {
        var lines = new List<string>();
        if (File.Exists(path))
        {
            try { lines.AddRange(File.ReadAllLines(path)); } catch { }
        }
        foreach (var kv in values)
        {
            string line = kv.Key + " = " + kv.Value;
            int at = -1;
            for (int i = lines.Count - 1; i >= 0; i--)
            {
                if (IsKeyLine(lines[i], kv.Key))
                {
                    at = i;
                    break;
                }
            }
            if (at >= 0)
            {
                lines[at] = line;
                var cleaned = new List<string>();
                for (int i = 0; i < lines.Count; i++)
                {
                    if (i != at && IsKeyLine(lines[i], kv.Key)) continue;
                    cleaned.Add(lines[i]);
                }
                lines = cleaned;
            }
            else
            {
                lines.Add(line);
            }
        }
        if (removeKeys != null)
        {
            for (int i = lines.Count - 1; i >= 0; i--)
            {
                bool drop = false;
                foreach (string k in removeKeys)
                {
                    if (IsKeyLine(lines[i], k)) { drop = true; break; }
                }
                if (drop) lines.RemoveAt(i);
            }
        }
        string text = string.Join("\r\n", lines.ToArray());
        if (lines.Count > 0) text += "\r\n";
        string dir = Path.GetDirectoryName(path);
        if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
        File.WriteAllText(path, text, new UTF8Encoding(false));
    }

    static string TitleId(string gameDir)
    {
        try
        {
            string text = File.ReadAllText(Path.Combine(gameDir, "MicrosoftGame.config"));
            int a = text.IndexOf("<TitleId>", StringComparison.Ordinal);
            if (a < 0) return null;
            a += "<TitleId>".Length;
            int b = text.IndexOf("</TitleId>", a, StringComparison.Ordinal);
            if (b < 0) return null;
            string id = text.Substring(a, b - a).Trim();
            if (id.Length != 8) return null;
            foreach (char c in id)
            {
                if (!Uri.IsHexDigit(c)) return null;
            }
            return id.ToUpperInvariant();
        }
        catch { return null; }
    }

    static void CreateShortcut(string root)
    {
        try
        {
            string desktop = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
            string lnk = Path.Combine(desktop, "Play Nacho Launcher.lnk");
            if (File.Exists(lnk)) return;
            Type shellType = Type.GetTypeFromProgID("WScript.Shell");
            if (shellType == null) return;
            object shell = Activator.CreateInstance(shellType);
            object shortcut = shellType.InvokeMember(
                "CreateShortcut", BindingFlags.InvokeMethod, null, shell, new object[] { lnk });
            Type st = shortcut.GetType();
            st.InvokeMember("TargetPath", BindingFlags.SetProperty, null, shortcut,
                new object[] { Application.ExecutablePath });
            st.InvokeMember("WorkingDirectory", BindingFlags.SetProperty, null, shortcut,
                new object[] { root });
            st.InvokeMember("IconLocation", BindingFlags.SetProperty, null, shortcut,
                new object[] { Application.ExecutablePath + ",0" });
            st.InvokeMember("Description", BindingFlags.SetProperty, null, shortcut,
                new object[] { "Play Nacho Launcher (RDNA 1 automatic profile)" });
            st.InvokeMember("Save", BindingFlags.InvokeMethod, null, shortcut, null);
        }
        catch
        {
            // A missing shortcut is not fatal.
        }
    }
}
