using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Windows.Forms;

[assembly: AssemblyTitle("Dirt Town More Players")]
[assembly: AssemblyProduct("Dirt Town More Players")]
[assembly: AssemblyDescription("Unofficial mod: lets you play Dirt Town with up to 8 players. Based on github.com/PSYCHOdk1/DirtTownMorePlayers v2.1.0, updated for the December 13 2026 game update.")]
[assembly: AssemblyCompany("PSYCHOdk1")]
[assembly: AssemblyCopyright("Copyright (c) 2026 PSYCHOdk1. MIT License. Based on the original mod by PSYCHO.")]
[assembly: AssemblyVersion("2.0.0.0")]
[assembly: AssemblyFileVersion("2.1.1.0")]
[assembly: AssemblyInformationalVersion("2.1.1")]

namespace DirtTownMorePlayers
{
    static class Theme
    {
        public static readonly Color Back = Color.FromArgb(27, 29, 31), Panel = Color.FromArgb(39, 42, 45),
            Edge = Color.FromArgb(66, 72, 77), Hover = Color.FromArgb(52, 56, 60), Text = Color.FromArgb(232, 230, 227),
            Muted = Color.FromArgb(150, 156, 162), Accent = Color.FromArgb(222, 170, 72), AccentDark = Color.FromArgb(70, 56, 30),
            Good = Color.FromArgb(112, 200, 126), Bad = Color.FromArgb(230, 112, 98), Warn = Color.FromArgb(226, 180, 84);
    }

    sealed class MainForm : Form
    {
        readonly GamePatch game = new GamePatch();
        readonly System.Windows.Forms.Timer tick = new System.Windows.Forms.Timer();
        readonly Panel dot = new Panel();
        readonly Label status = new Label(), big = new Label(), sub = new Label(), lastAction = new Label(), hint = new Label();
        readonly LinkLabel update = new LinkLabel();
        readonly Button[] pickButtons = new Button[GamePatch.Max - GamePatch.Min + 1];
        int wanted = 8;
        int lastFailedPid;

        static string SettingsPath
        {
            get
            {
                return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                                    "DirtTownMorePlayers", "settings.txt");
            }
        }

        protected override bool ShowWithoutActivation { get { return true; } }

        public MainForm()
        {
            LoadSettings();
            Text = "Dirt Town More Players";
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Theme.Back;
            ForeColor = Theme.Text;
            Font = new Font("Segoe UI", 9.5f);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(440, 430);   // grows when the update link is shown
            try { Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }

            var title = new Label { Text = "Dirt Town More Players", Font = new Font("Segoe UI Semibold", 15f),
                                    ForeColor = Theme.Text, AutoSize = true, Location = new Point(20, 16) };
            var by = new Label { Text = "v" + UpdateCheck.Show(UpdateCheck.Current) + " (Dec 13 fix)  ·  PSYCHOdk1  ·  original by PSYCHO",
                                 ForeColor = Theme.Muted,
                                 AutoSize = true, Location = new Point(22, 48) };

            var card = new Panel { BackColor = Theme.Panel, Location = new Point(20, 78), Size = new Size(400, 120) };
            dot.Size = new Size(10, 10); dot.Location = new Point(16, 19); dot.BackColor = Theme.Muted;
            status.AutoSize = true; status.Location = new Point(32, 14); status.ForeColor = Theme.Muted;
            big.AutoSize = true; big.Location = new Point(12, 38); big.Font = new Font("Segoe UI Semibold", 22f); big.Text = "-";
            sub.AutoSize = true; sub.Location = new Point(16, 88); sub.ForeColor = Theme.Muted;
            card.Controls.AddRange(new Control[] { dot, status, big, sub });

            var pickLabel = new Label { Text = "Players allowed in the session", AutoSize = true,
                                        Location = new Point(20, 212), ForeColor = Theme.Text };
            for (int i = 0; i < pickButtons.Length; i++)
            {
                int n = GamePatch.Min + i;
                var b = Btn(n == GamePatch.Normal ? "4 (normal)" : n.ToString());
                // "4 (normal)" is wider; the rest follow it with an 8 px gap, ending at x = 420.
                b.Location = new Point(i == 0 ? 20 : 118 + (i - 1) * 76, 238);
                b.Size = new Size(i == 0 ? 90 : 68, 36);
                b.Click += (s, e) => Pick(n);
                pickButtons[i] = b;
                Controls.Add(b);
            }

            lastAction.AutoSize = false; lastAction.Location = new Point(20, 284); lastAction.Size = new Size(400, 22);
            lastAction.ForeColor = Theme.Muted;
            hint.AutoSize = false; hint.Location = new Point(20, 310); hint.Size = new Size(400, 110); hint.ForeColor = Theme.Muted;
            hint.Text = "Everyone needs this running for 5-8 players: the host and every friend who joins (since the " +
                        "December 10 update the game checks the limit on both sides). Keep this window open while you " +
                        "play (minimised is fine). It changes the running game, not its files, so Dirt Town is back to " +
                        "4 players whenever it starts without this app. 8 is the most the game's networking can keep track of.";

            // Shown only when GitHub has a newer version. Opens the Releases page in the browser;
            // the app never downloads or installs anything itself.
            update.AutoSize = false; update.Location = new Point(20, 426); update.Size = new Size(400, 22);
            update.LinkColor = Theme.Accent; update.ActiveLinkColor = Theme.Text; update.VisitedLinkColor = Theme.Accent;
            update.Visible = false;
            update.LinkClicked += (s, e) =>
            {
                try { System.Diagnostics.Process.Start(UpdateCheck.ReleasesPage); } catch { }
            };

            Controls.AddRange(new Control[] { title, by, card, pickLabel, lastAction, hint, update });

            ShowPick();
            tick.Interval = 1000;
            tick.Tick += (s, e) => Poll(true);
            Shown += (s, e) => { Poll(true); tick.Start(); CheckForUpdate(); };
            FormClosed += (s, e) => { tick.Stop(); game.Dispose(); };
        }

        void CheckForUpdate()
        {
            ThreadPool.QueueUserWorkItem(_ =>
            {
                string error;
                var latest = UpdateCheck.Latest(out error);
                if (latest == null || latest <= UpdateCheck.Current) return;   // offline or up to date: say nothing
                try
                {
                    BeginInvoke((Action)(() =>
                    {
                        update.Text = "Version " + UpdateCheck.Show(latest) + " is out: open the download page";
                        // Grow by the link and its gap, measured after DPI scaling.
                        ClientSize = new Size(ClientSize.Width, ClientSize.Height + update.Bottom - hint.Bottom);
                        update.Visible = true;
                    }));
                }
                catch (InvalidOperationException) { }   // window already closed
            });
        }

        Button Btn(string text)
        {
            var b = new Button { Text = text, FlatStyle = FlatStyle.Flat, BackColor = Theme.Panel, ForeColor = Theme.Text,
                                 Font = new Font("Segoe UI Semibold", 10f), Cursor = Cursors.Hand, TabStop = false };
            b.FlatAppearance.BorderColor = Theme.Edge;
            b.FlatAppearance.MouseOverBackColor = Theme.Hover;
            b.FlatAppearance.MouseDownBackColor = Theme.Edge;
            return b;
        }

        void Pick(int n)
        {
            wanted = n;
            lastFailedPid = 0;
            SaveSettings();
            ShowPick();
            if (game.Refresh() == PatchState.Ready) Report(game.Apply(n));
            else SetResult(Theme.Muted, string.Format("Saved: {0} players. It goes into Dirt Town as soon as the game is running.", n));
            Poll(false);
        }

        void Poll(bool autoApply)
        {
            var state = game.Refresh();
            if (autoApply && state == PatchState.Ready && game.CurrentMax != wanted && game.Pid != lastFailedPid)
            {
                var r = game.Apply(wanted);
                if (!r.Item1) lastFailedPid = game.Pid;
                Report(r);
                state = game.Refresh();
            }
            switch (state)
            {
                case PatchState.Ready:
                    SetStatus(Theme.Good, string.Format("Connected to Dirt Town (PID {0})", game.Pid));
                    SetText(big, string.Format("{0} players", game.CurrentMax));
                    SetText(sub, game.CurrentMax != GamePatch.Normal ? "can be in the session" : "the normal limit is on");
                    break;
                case PatchState.NotRunning:
                    SetStatus(Theme.Muted, "Waiting for Dirt Town to start");
                    SetText(big, string.Format("{0} players", wanted));
                    SetText(sub, "goes into the game when it starts");
                    break;
                case PatchState.WrongVersion:
                    SetStatus(Theme.Bad, "Dirt Town was updated: this mod is off");
                    SetText(big, "-");
                    SetText(sub, "this game version isn't recognised, so the mod leaves it alone");
                    break;
                default:
                    SetStatus(Theme.Bad, "Can't reach the game");
                    SetText(big, "-");
                    SetText(sub, "if Dirt Town runs as administrator, run this app as administrator too");
                    break;
            }
        }

        void Report(Tuple<bool, string> r) { SetResult(r.Item1 ? Theme.Good : Theme.Bad, r.Item2); }
        void SetResult(Color c, string text) { lastAction.ForeColor = c; SetText(lastAction, text); }

        void ShowPick()
        {
            for (int i = 0; i < pickButtons.Length; i++)
            {
                bool on = GamePatch.Min + i == wanted;
                pickButtons[i].BackColor = on ? Theme.AccentDark : Theme.Panel;
                pickButtons[i].ForeColor = on ? Theme.Accent : Theme.Text;
                pickButtons[i].FlatAppearance.BorderColor = on ? Theme.Accent : Theme.Edge;
            }
        }

        void SetStatus(Color c, string text) { dot.BackColor = c; status.ForeColor = c; SetText(status, text); }
        static void SetText(Label l, string text) { if (l.Text != text) l.Text = text; }

        void LoadSettings()
        {
            try
            {
                if (!File.Exists(SettingsPath)) return;
                foreach (var line in File.ReadAllLines(SettingsPath))
                {
                    var kv = line.Split(new[] { '=' }, 2);
                    int n;
                    if (kv.Length == 2 && kv[0].Trim() == "players" && int.TryParse(kv[1].Trim(), out n))
                        wanted = Math.Max(GamePatch.Min, Math.Min(GamePatch.Max, n));
                }
            }
            catch { }
        }

        void SaveSettings()
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(SettingsPath));
                File.WriteAllLines(SettingsPath, new[] { "players=" + wanted });
            }
            catch { }
        }
    }

    static class Program
    {
        [STAThread]
        static int Main(string[] args)
        {
            if (args.Length > 0 && args[0].StartsWith("--")) return Cli(args);

            bool first;
            using (new Mutex(true, "DirtTownMorePlayers.SingleInstance", out first))
            {
                if (!first)
                {
                    MessageBox.Show("Dirt Town More Players is already open.\n\nIf the old version is still running, " +
                                    "close it first (check the system tray / taskbar).", "Dirt Town More Players");
                    return 1;
                }
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.Run(new MainForm());
            }
            return 0;
        }

        static int Cli(string[] args)
        {
            Native.AttachConsole(-1);
            Console.WriteLine();
            switch (args[0])
            {
                case "--scan":
                    if (args.Length < 2) break;
                    Console.WriteLine(GamePatch.ScanFile(args[1]));
                    return 0;
                case "--status":
                    using (var g = new GamePatch())
                    {
                        var st = g.Refresh();
                        Console.WriteLine("state {0}, pid {1}, max players {2}, sites {3}", st, g.Pid, g.CurrentMax, g.Describe());
                        return st == PatchState.Ready ? 0 : 2;
                    }
                case "--apply":
                    int n;
                    if (args.Length < 2 || !int.TryParse(args[1], out n)) break;
                    using (var g = new GamePatch())
                    {
                        var r = g.Apply(n);
                        Console.WriteLine((r.Item1 ? "ok: " : "failed: ") + r.Item2);
                        Console.WriteLine("  [" + g.Describe() + "]");
                        return r.Item1 ? 0 : 1;
                    }
                case "--check-update":
                {
                    string error;
                    var latest = UpdateCheck.Latest(out error);
                    if (latest == null) { Console.WriteLine("couldn't check: " + error); return 2; }
                    Console.WriteLine("this is {0}, newest on GitHub is {1}{2}", UpdateCheck.Show(UpdateCheck.Current),
                        UpdateCheck.Show(latest), latest > UpdateCheck.Current ? ": download it from " + UpdateCheck.ReleasesPage : " (up to date)");
                    return 0;
                }
            }
            Console.WriteLine("usage: DirtTownMorePlayers.exe [--status | --apply N | --scan dirttown.exe | --check-update]");
            return 1;
        }
    }
}
