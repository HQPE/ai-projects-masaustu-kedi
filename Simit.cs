using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace SimitPet
{
    // ================================================================ Windows API
    static class Native
    {
        [DllImport("user32.dll")] public static extern bool SetProcessDPIAware();
        public delegate bool EnumProc(IntPtr h, IntPtr l);
        [DllImport("user32.dll")] public static extern bool EnumWindows(EnumProc cb, IntPtr l);
        [DllImport("user32.dll")] public static extern bool IsWindowVisible(IntPtr h);
        [DllImport("user32.dll")] public static extern bool IsIconic(IntPtr h);
        [DllImport("user32.dll")] public static extern int GetWindowLong(IntPtr h, int i);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern int GetWindowTextLength(IntPtr h);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern int GetClassName(IntPtr h, StringBuilder sb, int n);
        [DllImport("user32.dll")] public static extern IntPtr GetForegroundWindow();
        [DllImport("user32.dll")] public static extern bool GetWindowRect(IntPtr h, out RECT r);
        [DllImport("dwmapi.dll")] public static extern int DwmGetWindowAttribute(IntPtr h, int attr, out RECT r, int size);
        [DllImport("dwmapi.dll")] public static extern int DwmGetWindowAttribute(IntPtr h, int attr, out int v, int size);
        [DllImport("user32.dll")] public static extern bool GetLastInputInfo(ref LASTINPUTINFO li);
        [StructLayout(LayoutKind.Sequential)] public struct RECT { public int L, T, R, B; }
        [StructLayout(LayoutKind.Sequential)] public struct LASTINPUTINFO { public uint cbSize; public uint dwTime; }

        public static string ClassOf(IntPtr h) { StringBuilder sb = new StringBuilder(256); GetClassName(h, sb, 256); return sb.ToString(); }
        public static Rectangle RectOf(IntPtr h)
        {
            RECT r;
            try { if (DwmGetWindowAttribute(h, 9, out r, Marshal.SizeOf(typeof(RECT))) == 0) return Rectangle.FromLTRB(r.L, r.T, r.R, r.B); } catch { }
            GetWindowRect(h, out r); return Rectangle.FromLTRB(r.L, r.T, r.R, r.B);
        }
        public static bool Cloaked(IntPtr h)
        {
            int v = 0;
            try { if (DwmGetWindowAttribute(h, 14, out v, 4) == 0) return v != 0; } catch { }
            return false;
        }
        public static double IdleSeconds()
        {
            LASTINPUTINFO li = new LASTINPUTINFO(); li.cbSize = (uint)Marshal.SizeOf(typeof(LASTINPUTINFO));
            if (!GetLastInputInfo(ref li)) return 0;
            return ((uint)Environment.TickCount - li.dwTime) / 1000.0;
        }
    }

    // ================================================================ çizimler (Taşınma Günleri'ndeki Simit)
    static class Art
    {
        public const int W = 24, H = 30, OX = 12, OY = 29;   // ayak noktası (OX, OY); üstte kalp/zzz için boşluk
        public static readonly Color Key = Color.FromArgb(255, 0, 255);
        static readonly Color K = Color.FromArgb(0x3a, 0x2a, 0x2b), O = Color.FromArgb(0xef, 0x9a, 0x45), D = Color.FromArgb(0xc2, 0x65, 0x2a),
            Wt = Color.FromArgb(0xf6, 0xf1, 0xe7), Pk = Color.FromArgb(0xf3, 0xa6, 0xb8), Rd = Color.FromArgb(0xe0, 0x5a, 0x52), Zc = Color.FromArgb(0xf6, 0xf1, 0xe7);
        static Graphics g;
        static void P(int x, int y, int w, int h, Color c) { using (SolidBrush b = new SolidBrush(c)) g.FillRectangle(b, OX + x, OY + 1 + y, w, h); }
        static void R(int x, int y, int w, int h, Color fill) { P(x + 1, y, w - 2, h, K); P(x, y + 1, w, h - 2, K); P(x + 1, y + 1, w - 2, h - 2, fill); }

        public static Bitmap Make(string pose, int frame)
        {
            Bitmap bm = new Bitmap(W, H);
            g = Graphics.FromImage(bm);
            g.Clear(Key);
            if (pose == "sleep")
            {
                int lift = frame % 2;
                R(-8, -6 - lift, 15, 6 + lift, O); P(-6, -5 - lift, 2, 1, D); P(-2, -5 - lift, 2, 1, D); P(2, -5 - lift, 2, 1, D);
                R(4, -8, 6, 6, O); P(5, -9, 1, 1, K); P(8, -9, 1, 1, K); P(6, -5, 3, 1, K);
                P(-9, -2, 6, 1, K); P(-8, -3, 5, 1, D);
            }
            else if (pose == "sit" || pose == "blink" || pose == "groom" || pose == "meow")
            {
                R(-5, -10, 9, 10, O); P(-3, -8, 5, 1, D); P(-3, -5, 5, 1, D);
                R(1, -15, 7, 6, O); P(1, -16, 1, 2, K); P(6, -16, 1, 2, K); P(2, -16, 1, 1, O); P(5, -16, 1, 1, O);
                if (pose == "blink" || pose == "groom") { P(3, -13, 1, 1, D); P(5, -13, 1, 1, D); }
                else { P(3, -13, 1, 1, K); P(5, -13, 1, 1, K); }
                if (pose == "meow") { P(4, -11, 1, 2, K); } else P(4, -11, 1, 1, Pk);
                P(-7, -3, 3, 1, K); P(-8, -6, 1, 3, K); P(-7, -4, 2, 1, O);
                P(1, -1, 2, 1, Wt); P(-2, -1, 2, 1, Wt);
                if (pose == "groom") { P(6, -12, 2, 3, K); P(6, -11, 2, 1, Wt); P(7, -10, 1, 1, Pk); }
            }
            else if (pose == "fall")
            {
                R(-7, -11, 13, 6, O); P(-5, -10, 2, 1, D); P(-1, -10, 2, 1, D);
                R(4, -15, 7, 6, O); P(4, -16, 1, 2, K); P(9, -16, 1, 2, K); P(6, -13, 2, 2, K); P(9, -13, 1, 2, K); P(10, -11, 1, 1, Pk);
                P(-8, -6, 2, 1, K); P(-9, -5, 2, 2, K); P(-4, -5, 1, 3, K); P(2, -5, 1, 3, K); P(5, -6, 2, 1, K); P(6, -5, 2, 2, K);
                P(-9, -14, 1, 4, K); P(-10, -16, 1, 3, K);
            }
            else // walk / run
            {
                bool a = frame % 2 == 0;
                R(-7, -9, 13, 6, O); P(-5, -8, 2, 1, D); P(-1, -8, 2, 1, D);
                R(4, -13, 7, 6, O); P(4, -14, 1, 2, K); P(9, -14, 1, 2, K); P(6, -11, 1, 1, K); P(8, -11, 1, 1, K);
                P(10, -9, 1, 1, Pk);
                P(-9, -12, 1, 4, K); P(-8, -9, 1, 1, K); P(-10, -13, 1, 2, K);
                P(a ? -6 : -5, -4, 2, 4, K); P(a ? -2 : -3, -4, 2, 4, K); P(a ? 2 : 1, -4, 2, 4, K); P(a ? 4 : 5, -4, 2, 4, K);
                P(a ? -5 : -4, -3, 1, 2, O); P(a ? 3 : 2, -3, 1, 2, O);
            }
            g.Dispose();
            return bm;
        }
        public static Bitmap Hearts(Bitmap src, int step, bool z)
        {
            Bitmap bm = (Bitmap)src.Clone();
            g = Graphics.FromImage(bm);
            if (z)
            {
                int y = -14 - (step % 6), x = 6 + (step % 3);
                P(x, y, 3, 1, Zc); P(x + 1, y + 1, 1, 1, Zc); P(x, y + 2, 3, 1, Zc);
            }
            else
            {
                int y = -20 - step;
                if (y < -28) { g.Dispose(); return bm; }
                Heart(-3, y); Heart(4, y + 3);
            }
            g.Dispose();
            return bm;
        }
        static void Heart(int x, int y) { P(x, y, 1, 1, Rd); P(x + 2, y, 1, 1, Rd); P(x, y + 1, 3, 1, Rd); P(x + 1, y + 2, 1, 1, Rd); }
        public static Icon TrayIcon()
        {
            Bitmap bm = new Bitmap(16, 16);
            using (Graphics gg = Graphics.FromImage(bm))
            {
                gg.Clear(Color.Transparent);
                Bitmap s = Make("sit", 0);
                s.MakeTransparent(Key);
                gg.InterpolationMode = InterpolationMode.NearestNeighbor; gg.PixelOffsetMode = PixelOffsetMode.Half;
                // sadece kafa
                gg.DrawImage(s, new Rectangle(0, 0, 16, 16), new Rectangle(OX - 1, OY - 17, 12, 12), GraphicsUnit.Pixel);
            }
            return Icon.FromHandle(bm.GetHicon());
        }
    }

    // ================================================================ sesler (kodla üretilir)
    static class Snd
    {
        static byte[] Wav(float[] s)
        {
            int rate = 22050;
            MemoryStream ms = new MemoryStream();
            BinaryWriter w = new BinaryWriter(ms);
            w.Write(Encoding.ASCII.GetBytes("RIFF")); w.Write(36 + s.Length * 2); w.Write(Encoding.ASCII.GetBytes("WAVEfmt "));
            w.Write(16); w.Write((short)1); w.Write((short)1); w.Write(rate); w.Write(rate * 2); w.Write((short)2); w.Write((short)16);
            w.Write(Encoding.ASCII.GetBytes("data")); w.Write(s.Length * 2);
            foreach (float v in s) w.Write((short)(Math.Max(-1, Math.Min(1, v)) * 30000));
            return ms.ToArray();
        }
        static byte[] purr, meow;
        static Random rnd = new Random();
        public static void Init()
        {
            // mırlama: iki kez süzülmüş alçak gürültü, yumuşak titreşim, kısık ses
            int n = (int)(22050 * 1.1); float[] a = new float[n]; double l1 = 0, l2 = 0, peak = 0;
            double[] raw = new double[n];
            for (int i = 0; i < n; i++)
            {
                double t = i / 22050.0;
                l1 += ((rnd.NextDouble() * 2 - 1) - l1) * 0.02; l2 += (l1 - l2) * 0.02;
                double am = 0.55 + 0.45 * Math.Sin(2 * Math.PI * 22 * t);
                double env = Math.Min(1, t / 0.25) * Math.Min(1, (1.1 - t) / 0.35);
                raw[i] = l2 * am * env; peak = Math.Max(peak, Math.Abs(raw[i]));
            }
            for (int i = 0; i < n; i++) a[i] = (float)(raw[i] / Math.Max(1e-6, peak) * 0.22);
            purr = Wav(a);
            n = (int)(22050 * 0.55); float[] b = new float[n]; double ph = 0;
            for (int i = 0; i < n; i++)
            {
                double t = i / 22050.0, u = t / 0.55;
                double f = u < 0.35 ? 520 + u / 0.35 * 380 : 900 - (u - 0.35) / 0.65 * 420;
                ph += 2 * Math.PI * f / 22050;
                double env = Math.Min(1, t / 0.06) * Math.Pow(1 - u, 1.5);
                b[i] = (float)((Math.Sin(ph) * 0.7 + Math.Sin(ph * 2) * 0.2 + Math.Sin(ph * 3) * 0.06) * env * 0.16);
            }
            meow = Wav(b);
        }
        public static void Play(string which)
        {
            if (!App.Cfg.Sound) return;
            try { byte[] d = which == "purr" ? purr : meow; new System.Media.SoundPlayer(new MemoryStream(d)).Play(); } catch { }
        }
    }

    // ================================================================ ayarlar
    class Config
    {
        public int Scale = 4, BreakMin = 50; public bool Break = true, Talk = true, Sound = true, Welcomed = false;
        string path;
        public Config(string dir) { path = Path.Combine(dir, "ayarlar.txt"); Load(); }
        void Load()
        {
            try
            {
                if (!File.Exists(path)) return;
                foreach (string line in File.ReadAllLines(path))
                {
                    int i = line.IndexOf('='); if (i < 0) continue;
                    string k = line.Substring(0, i).Trim(), v = line.Substring(i + 1).Trim();
                    int n;
                    if (k == "boyut" && int.TryParse(v, out n)) Scale = Math.Max(1, Math.Min(6, n));
                    else if (k == "mola_dk" && int.TryParse(v, out n)) BreakMin = Math.Max(10, Math.Min(240, n));
                    else if (k == "mola") Break = v == "1";
                    else if (k == "konusma") Talk = v == "1";
                    else if (k == "ses") Sound = v == "1";
                    else if (k == "tanisti") Welcomed = v == "1";
                }
            }
            catch { }
        }
        public void Save()
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                File.WriteAllLines(path, new string[] {
                    "boyut=" + Scale, "mola_dk=" + BreakMin, "mola=" + (Break ? 1 : 0), "konusma=" + (Talk ? 1 : 0), "ses=" + (Sound ? 1 : 0), "tanisti=" + (Welcomed ? 1 : 0) });
            }
            catch { }
        }
    }

    // ================================================================ konuşma balonu
    class Bubble : Form
    {
        string text = ""; Font font = new Font("Segoe UI", 10f); public DateTime Until; public bool Sticky; public Action OnClick;
        public Bubble()
        {
            FormBorderStyle = FormBorderStyle.None; ShowInTaskbar = false; TopMost = true; StartPosition = FormStartPosition.Manual;
            BackColor = Color.FromArgb(0xf6, 0xed, 0xdc); DoubleBuffered = true;
            Click += delegate { if (OnClick != null) OnClick(); Hide(); };
        }
        protected override bool ShowWithoutActivation { get { return true; } }
        protected override CreateParams CreateParams { get { CreateParams cp = base.CreateParams; cp.ExStyle |= 0x80 | 0x08000000 | 0x8; return cp; } }
        public void Say(string t, double seconds, bool sticky)
        {
            text = t; Sticky = sticky; Until = DateTime.Now.AddSeconds(seconds);
            using (Graphics g = CreateGraphics())
            {
                SizeF s = g.MeasureString(text, font, 260);
                int w = (int)s.Width + 26, h = (int)s.Height + 26;
                Size = new Size(w, h);
                GraphicsPath p = new GraphicsPath();
                int r = 12, bh = h - 10;
                p.AddArc(0, 0, r, r, 180, 90); p.AddArc(w - r - 1, 0, r, r, 270, 90); p.AddArc(w - r - 1, bh - r - 1, r, r, 0, 90);
                p.AddLine(w / 2 + 8, bh - 1, w / 2, h); p.AddLine(w / 2, h, w / 2 - 4, bh - 1);
                p.AddArc(0, bh - r - 1, r, r, 90, 90); p.CloseFigure();
                Region = new Region(p);
            }
            Invalidate();
            if (!Visible) Show();
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            using (SolidBrush b = new SolidBrush(Color.FromArgb(0x3a, 0x2a, 0x2b)))
                e.Graphics.DrawString(text, font, b, new RectangleF(12, 9, Width - 22, Height - 20));
        }
    }

    // ================================================================ kedi penceresi
    class Win { public IntPtr H; public Rectangle R; }
    class Pet : Form
    {
        Random rnd = new Random();
        Dictionary<string, Bitmap[]> cache = new Dictionary<string, Bitmap[]>();
        public double X, Y, Vy;           // ayak noktası (ekran pikseli)
        public int Dir = 1;
        public string State = "fall", Pose = "fall";
        double stateT = 1, animT = 0; int frame = 0;
        IntPtr onWin = IntPtr.Zero; int onWinLeft;
        List<Win> wins = new List<Win>(); DateTime winsAt = DateTime.MinValue;
        double tx; double jx0, jy0, jx1, jy1, jt, jdur;
        bool held, moved; Point grab, downAt;
        int heartStep = -1; double heartT;
        public Bubble Bub = new Bubble();
        double activeSec = 0; DateTime lastTalk = DateTime.Now; bool nightSaid;
        Stopwatch clock = Stopwatch.StartNew(); double last;
        System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();
        bool hiddenForFullscreen;

        int S { get { return App.Cfg.Scale; } }
        double Speed { get { return 34.0 * S / 3.0 + 18; } }

        public Pet()
        {
            FormBorderStyle = FormBorderStyle.None; ShowInTaskbar = false; TopMost = true; StartPosition = FormStartPosition.Manual;
            BackColor = Art.Key; TransparencyKey = Art.Key; DoubleBuffered = true;
            Resize2();
            // görev çubuğunun üstünde, imlecin olduğu ekranda başla
            Point cur = Cursor.Position;
            Rectangle wa = Screen.FromPoint(cur).WorkingArea;
            X = Math.Max(wa.Left + 60, Math.Min(wa.Right - 60, cur.X)); Y = wa.Bottom; Vy = 0;
            State = "sit"; Pose = "sit"; stateT = 3;
            MouseDown += OnDown; MouseMove += OnMove; MouseUp += OnUp;
            timer.Interval = 33; timer.Tick += Tick; timer.Start();
        }
        protected override bool ShowWithoutActivation { get { return true; } }
        protected override CreateParams CreateParams { get { CreateParams cp = base.CreateParams; cp.ExStyle |= 0x80 | 0x08000000 | 0x8; return cp; } }
        public void Resize2() { Size = new Size(Art.W * S, Art.H * S); cache.Clear(); Invalidate(); }

        Bitmap Frame()
        {
            string key = Pose + (Dir < 0 ? "L" : "R");
            Bitmap[] arr;
            if (!cache.TryGetValue(key, out arr))
            {
                arr = new Bitmap[2];
                for (int i = 0; i < 2; i++) { arr[i] = Art.Make(Pose, i); if (Dir < 0) arr[i].RotateFlip(RotateFlipType.RotateNoneFlipX); }
                cache[key] = arr;
            }
            Bitmap b = arr[frame % 2];
            if (heartStep >= 0) return Art.Hearts(b, heartStep, false);
            if (Pose == "sleep") return Art.Hearts(b, (int)(clock.Elapsed.TotalSeconds * 2), true);
            return b;
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.InterpolationMode = InterpolationMode.NearestNeighbor;
            e.Graphics.PixelOffsetMode = PixelOffsetMode.Half;
            Bitmap b = Frame();
            e.Graphics.DrawImage(b, new Rectangle(0, 0, Art.W * S, Art.H * S));
            if (heartStep >= 0 || Pose == "sleep") b.Dispose();
        }

        // ------------------------------------------------------------ pencereler ve zemin
        void RefreshWins()
        {
            if ((DateTime.Now - winsAt).TotalMilliseconds < 250) return;
            winsAt = DateTime.Now;
            List<Win> list = new List<Win>();
            IntPtr me = Handle, bub = Bub.IsHandleCreated ? Bub.Handle : IntPtr.Zero;
            Native.EnumWindows(delegate (IntPtr h, IntPtr l)
            {
                if (h == me || h == bub) return true;
                if (!Native.IsWindowVisible(h) || Native.IsIconic(h) || Native.Cloaked(h)) return true;
                int ex = Native.GetWindowLong(h, -20), st = Native.GetWindowLong(h, -16);
                if ((ex & 0x80) != 0 && (ex & 0x40000) == 0) return true;   // araç penceresi
                if ((ex & 0x20) != 0 || (ex & 0x08000000) != 0) return true; // görünmez katman / tıklanamayan pencere
                if ((st & 0x00C00000) == 0 && (st & 0x00040000) == 0) return true; // başlık çubuğu ya da kenarlığı olmayan yardımcı pencereler
                if (Native.GetWindowTextLength(h) == 0) return true;
                string cls = Native.ClassOf(h);
                if (cls == "Progman" || cls == "WorkerW" || cls == "Shell_TrayWnd" || cls == "Shell_SecondaryTrayWnd") return true;
                Rectangle r = Native.RectOf(h);
                if (r.Width < 160 || r.Height < 90) return true;
                list.Add(new Win { H = h, R = r });
                return true;
            }, IntPtr.Zero);
            wins = list;
        }
        Screen ScreenAt(double x, double y)
        {
            foreach (Screen s in Screen.AllScreens) if (x >= s.Bounds.Left && x < s.Bounds.Right) return s;
            return Screen.FromPoint(new Point((int)x, (int)y));
        }
        bool EdgeVisible(int x, int y, int idx)
        {
            for (int j = 0; j < idx; j++) if (wins[j].R.Contains(x, y)) return false;
            return true;
        }
        // x noktasında, yFrom'dan aşağıda kalan ilk yüzey
        int Surface(double xd, double yFrom, out IntPtr h)
        {
            int x = (int)xd;
            Screen sc = ScreenAt(xd, yFrom);
            int best = sc.WorkingArea.Bottom; h = IntPtr.Zero;
            for (int i = 0; i < wins.Count; i++)
            {
                Rectangle r = wins[i].R;
                if (x < r.Left + 6 || x > r.Right - 6) continue;
                if (r.Top < yFrom - 1 || r.Top >= best) continue;
                Screen ws = Screen.FromRectangle(r);
                if (r.Top <= ws.WorkingArea.Top + 6) continue;                 // tam ekran / büyütülmüş
                if (!EdgeVisible(x, r.Top + 2, i)) continue;
                best = r.Top; h = wins[i].H;
            }
            return best;
        }
        Win Find(IntPtr h) { foreach (Win w in wins) if (w.H == h) return w; return null; }

        // ------------------------------------------------------------ fare
        void OnDown(object s, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;
            held = true; moved = false; grab = e.Location; downAt = Cursor.Position;
        }
        void OnMove(object s, MouseEventArgs e)
        {
            if (!held) return;
            Point c = Cursor.Position;
            if (!moved && Math.Abs(c.X - downAt.X) + Math.Abs(c.Y - downAt.Y) > 5) { moved = true; SetState("held"); }
            if (moved) { X = c.X - grab.X + Width / 2.0; Y = c.Y - grab.Y + Height; Place(); }
        }
        void OnUp(object s, MouseEventArgs e)
        {
            if (!held) return;
            held = false;
            if (moved) { Vy = 0; SetState("fall"); }
            else Pet_();
        }
        void Pet_()
        {
            if (Bub.Visible && Bub.Sticky) { Bub.Hide(); if (Bub.OnClick != null) Bub.OnClick(); return; }
            heartStep = 0; heartT = 0; Snd.Play("purr");
            if (State != "fall" && State != "jump") { SetState("sit"); stateT = 3; Pose = "blink"; }
        }

        // ------------------------------------------------------------ durum makinesi
        void SetState(string st)
        {
            State = st;
            if (st == "walk" || st == "chase") Pose = "walk";
            else if (st == "fall" || st == "held" || st == "jump") Pose = "fall";
            else if (st == "sleep") Pose = "sleep";
            else if (st == "groom") Pose = "groom";
            else Pose = "sit";
        }
        void Decide()
        {
            double idle = Native.IdleSeconds();
            int hour = DateTime.Now.Hour;
            double r = rnd.NextDouble();
            bool night = hour >= 23 || hour < 7;
            if (idle > 180 || (night && r < 0.35) || r < 0.12) { SetState("sleep"); stateT = 25 + rnd.NextDouble() * 60; return; }
            if (r < 0.30) { SetState("sit"); stateT = 3 + rnd.NextDouble() * 6; return; }
            if (r < 0.40) { SetState("groom"); stateT = 2.5 + rnd.NextDouble() * 2; return; }
            if (r < 0.55 && TryJump()) return;
            if (r < 0.70)
            {
                Point c = Cursor.Position;
                if (Math.Abs(c.Y - Y) < 400) { tx = c.X; SetState("chase"); stateT = 8; return; }
            }
            Rectangle vb = SystemInformation.VirtualScreen;
            tx = Math.Max(vb.Left + 30, Math.Min(vb.Right - 30, X + (rnd.NextDouble() * 2 - 1) * 500));
            SetState("walk"); stateT = 12;
        }
        bool TryJump()
        {
            RefreshWins();
            List<Point> cands = new List<Point>();
            for (int i = 0; i < wins.Count; i++)
            {
                Rectangle rr = wins[i].R;
                if (rr.Top >= Y - 30 || rr.Top < Y - 360) continue;
                Screen ws = Screen.FromRectangle(rr);
                if (rr.Top <= ws.WorkingArea.Top + 6) continue;
                for (int x = rr.Left + 20; x < rr.Right - 20; x += 24)
                {
                    if (Math.Abs(x - X) > 320) continue;
                    if (EdgeVisible(x, rr.Top + 2, i)) cands.Add(new Point(x, rr.Top));
                }
            }
            if (cands.Count == 0) return false;
            Point p = cands[rnd.Next(cands.Count)];
            jx0 = X; jy0 = Y; jx1 = p.X; jy1 = p.Y; jt = 0; jdur = 0.55 + Math.Abs(jy1 - jy0) / 1200.0;
            Dir = jx1 >= X ? 1 : -1;
            SetState("jump");
            return true;
        }

        void Tick(object sender, EventArgs e)
        {
            try { Step(); }
            catch (Exception ex) { App.Log(ex.ToString()); }
        }
        void Step()
        {
            double now = clock.Elapsed.TotalSeconds, dt = Math.Min(0.1, now - last); last = now;
            RefreshWins();
            FullscreenCheck();
            if (hiddenForFullscreen) return;
            BreakCheck(dt);
            animT += dt;
            if (heartStep >= 0) { heartT += dt; if (heartT > 0.12) { heartT = 0; heartStep++; if (heartStep > 9) heartStep = -1; } }

            if (State == "held") { Place(); return; }
            if (State == "jump")
            {
                jt += dt; double a = Math.Min(1, jt / jdur);
                X = jx0 + (jx1 - jx0) * a;
                Y = jy0 + (jy1 - jy0) * a - Math.Sin(a * Math.PI) * (40 + Math.Max(0, jy0 - jy1) * 0.35);
                if (a >= 1) { Y = jy1; IntPtr h; Surface(X, Y - 1, out h); onWin = h; Win w = Find(h); onWinLeft = w != null ? w.R.Left : 0; SetState("sit"); stateT = 1.5; }
                Place(); return;
            }
            if (State == "fall")
            {
                IntPtr h; double y0 = Y;
                Vy += 2600 * dt; Y += Vy * dt;
                int s = Surface(X, y0 - 1, out h);
                if (Y >= s) { Y = s; Vy = 0; onWin = h; Win w = Find(h); onWinLeft = w != null ? w.R.Left : 0; SetState("sit"); stateT = 1 + rnd.NextDouble() * 2; }
                Place(); return;
            }
            // ayakta: üzerinde durduğu pencere hareket etti mi?
            if (onWin != IntPtr.Zero)
            {
                Win w = Find(onWin);
                if (w == null || X < w.R.Left + 4 || X > w.R.Right - 4) { onWin = IntPtr.Zero; SetState("fall"); Place(); return; }
                if (w.R.Left != onWinLeft) { X += w.R.Left - onWinLeft; onWinLeft = w.R.Left; }
                if (Math.Abs(w.R.Top - Y) > 1) { if (Math.Abs(w.R.Top - Y) < 80 && w.R.Top > Screen.FromRectangle(w.R).WorkingArea.Top + 6) Y = w.R.Top; else { onWin = IntPtr.Zero; SetState("fall"); Place(); return; } }
            }
            else
            {
                IntPtr h; int s = Surface(X, Y - 1, out h);
                if (s > Y + 2) { SetState("fall"); Place(); return; }
                if (h != IntPtr.Zero && Math.Abs(s - Y) <= 2) { onWin = h; Win w = Find(h); onWinLeft = w != null ? w.R.Left : 0; }
                if (s < Y && h == IntPtr.Zero) Y = s;   // görev çubuğu yükseldi
            }

            stateT -= dt;
            if (State == "walk" || State == "chase")
            {
                if (State == "chase") tx = Cursor.Position.X;
                double dx = tx - X;
                if (Math.Abs(dx) < (State == "chase" ? 40 : 3) || stateT <= 0) { SetState("sit"); stateT = 2 + rnd.NextDouble() * 4; }
                else
                {
                    Dir = dx > 0 ? 1 : -1;
                    double nx = X + Dir * Speed * (State == "chase" ? 1.6 : 1) * dt;
                    Rectangle vb = SystemInformation.VirtualScreen;
                    if (nx < vb.Left + 20 || nx > vb.Right - 20) { Dir = -Dir; tx = X + Dir * 200; }
                    else
                    {
                        IntPtr h; int s = Surface(nx, Y - 1, out h);
                        if (s > Y + 3)
                        {
                            if (rnd.NextDouble() < 0.5) { X = nx; onWin = IntPtr.Zero; SetState("fall"); }
                            else { Dir = -Dir; tx = X + Dir * (80 + rnd.NextDouble() * 200); }
                        }
                        else X = nx;
                    }
                    if (animT > 0.16) { animT = 0; frame++; }
                }
            }
            else if (State == "sleep")
            {
                if (animT > 1.4) { animT = 0; frame++; }
                if (stateT <= 0) Decide();
            }
            else
            {
                if (Pose == "sit" && rnd.NextDouble() < dt * 0.3) Pose = "blink";
                else if (Pose == "blink" && rnd.NextDouble() < dt * 6) Pose = "sit";
                if (State == "groom" && animT > 0.25) { animT = 0; frame++; }
                if (stateT <= 0) Decide();
            }
            Talk();
            Place();
        }
        void Place()
        {
            int nx = (int)Math.Round(X - Width / 2.0), ny = (int)Math.Round(Y - Height);
            if (Left != nx || Top != ny) Location = new Point(nx, ny);
            Invalidate();
            if (Bub.Visible)
            {
                if (!Bub.Sticky && DateTime.Now > Bub.Until) Bub.Hide();
                else Bub.Location = new Point((int)X - Bub.Width / 2, (int)Y - 18 * S - Bub.Height);
            }
        }
        void FullscreenCheck()
        {
            IntPtr fg = Native.GetForegroundWindow();
            bool fs = false;
            if (fg != IntPtr.Zero && fg != Handle)
            {
                string cls = Native.ClassOf(fg);
                if (cls != "Progman" && cls != "WorkerW")
                {
                    Native.RECT r; Native.GetWindowRect(fg, out r);
                    Rectangle b = Screen.FromHandle(fg).Bounds;
                    fs = r.L <= b.Left && r.T <= b.Top && r.R >= b.Right && r.B >= b.Bottom;
                }
            }
            if (fs && !hiddenForFullscreen) { hiddenForFullscreen = true; Hide(); Bub.Hide(); }
            else if (!fs && hiddenForFullscreen) { hiddenForFullscreen = false; Show(); }
        }

        // ------------------------------------------------------------ mola ve konuşmalar
        void BreakCheck(double dt)
        {
            double idle = Native.IdleSeconds();
            if (idle >= 300) activeSec = 0;            // 5 dk uzaklaştıysan mola vermiş sayılırsın
            else if (idle < 60) activeSec += dt;
            if (!App.Cfg.Break || Bub.Visible) return;
            if (activeSec >= App.Cfg.BreakMin * 60)
            {
                int m = (int)(activeSec / 60);
                string[] msgs = {
                    m + " dakikadır ekran başındasın. Kalk biraz, su iç, gözlerini dinlendir. (Bana tıkla, tamam de.)",
                    "Mola zamanı! " + m + " dakika oldu. Ben de gerinmeye gidiyorum.",
                    "Miyav! Gözlerin yoruldu. 20 saniye uzağa bak, sonra devam.",
                };
                Say(msgs[rnd.Next(msgs.Length)], 600, true, delegate { activeSec = 0; });
                Snd.Play("meow");
                if (State != "fall" && State != "jump" && State != "held") { SetState("sit"); Pose = "meow"; stateT = 6; }
            }
        }
        void Talk()
        {
            if (!App.Cfg.Talk || Bub.Visible || State == "sleep") return;
            int h = DateTime.Now.Hour;
            if (!nightSaid && h >= 1 && h < 5 && Native.IdleSeconds() < 30) { nightSaid = true; Say("Saat " + DateTime.Now.ToString("HH:mm") + " oldu. Ben uyuyorum, sen de yatsan?", 9, false, null); return; }
            if ((DateTime.Now - lastTalk).TotalMinutes < 25 || rnd.NextDouble() > 0.0006) return;
            lastTalk = DateTime.Now;
            string[] lines = { "Mrrr.", "Mama saati geldi mi?", "Bu pencerenin üstü çok rahat.", "Fareni yakalayacağım!", "Pamuk nerede?", "Güneşli bir köşe arıyorum.", "Miyav." };
            Say(lines[rnd.Next(lines.Length)], 5, false, null);
        }
        public void Say(string t, double sec, bool sticky, Action onClick)
        {
            Bub.OnClick = onClick;
            Bub.Say(t, sec, sticky);
            Bub.Location = new Point((int)X - Bub.Width / 2, (int)Y - 18 * S - Bub.Height);
        }
        public void Summon()
        {
            Point c = Cursor.Position; X = c.X; Y = c.Y - 40; Vy = 0; onWin = IntPtr.Zero; SetState("fall");
            if (hiddenForFullscreen) { hiddenForFullscreen = false; Show(); }
        }
        public void Sleep() { if (State != "fall" && State != "jump" && State != "held") { SetState("sleep"); stateT = 120; } }
    }

    // ================================================================ uygulama
    public static class App
    {
        internal static Config Cfg; static string dir, log, script; static Pet pet; static NotifyIcon tray;
        public static void Log(string s) { try { File.AppendAllText(log, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "  " + s + Environment.NewLine); } catch { } }

        public static void Run(string scriptPath)
        {
            script = scriptPath;
            dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "SimitMasaustu");
            Directory.CreateDirectory(dir);
            log = Path.Combine(Path.GetDirectoryName(script), "simit-hata.log");
            // yeni kopya açılırsa eskisi kapanır (güncelleme sonrası yeniden başlatma için)
            EventWaitHandle quit = new EventWaitHandle(false, EventResetMode.AutoReset, "SimitMasaustuKapat");
            bool created;
            Mutex mx = new Mutex(true, "SimitMasaustuKedisi", out created);
            if (!created)
            {
                quit.Set();
                try { created = mx.WaitOne(4000); } catch (AbandonedMutexException) { created = true; }
                if (!created) return;
            }
            try
            {
                Native.SetProcessDPIAware();
                Application.EnableVisualStyles();
                Cfg = new Config(dir);
                Snd.Init();
                pet = new Pet();
                pet.Show();
                BuildTray();
                System.Windows.Forms.Timer qt = new System.Windows.Forms.Timer(); qt.Interval = 500;
                qt.Tick += delegate { if (quit.WaitOne(0)) { tray.Visible = false; Application.Exit(); } }; qt.Start();
                Application.ThreadException += delegate (object s, ThreadExceptionEventArgs e) { Log(e.Exception.ToString()); };
                if (!Cfg.Welcomed)
                {
                    Cfg.Welcomed = true; Cfg.Save();
                    Timer2(1500, delegate { pet.Say("Merhaba, ben Simit! Beni sürükleyebilir, sevebilirsin. Ayarlarım sağ alttaki simgede.", 12, false, null); Snd.Play("meow"); });
                }
                Application.Run();
            }
            catch (Exception ex) { Log(ex.ToString()); }
            finally { if (tray != null) tray.Visible = false; try { mx.ReleaseMutex(); } catch { } GC.KeepAlive(mx); }
        }
        static void Timer2(int ms, Action a)
        {
            System.Windows.Forms.Timer t = new System.Windows.Forms.Timer(); t.Interval = ms;
            t.Tick += delegate { t.Stop(); t.Dispose(); a(); }; t.Start();
        }
        static ToolStripMenuItem Item(string text, EventHandler h) { ToolStripMenuItem i = new ToolStripMenuItem(text); i.Click += h; return i; }
        static void BuildTray()
        {
            tray = new NotifyIcon(); tray.Icon = Art.TrayIcon(); tray.Text = "Simit"; tray.Visible = true;
            ContextMenuStrip m = new ContextMenuStrip();
            m.Items.Add(Item("Simit'i yanıma çağır", delegate { pet.Summon(); }));
            m.Items.Add(Item("Uyut", delegate { pet.Sleep(); }));
            m.Items.Add(new ToolStripSeparator());

            ToolStripMenuItem brk = Item("Mola hatırlatıcı", null); brk.CheckOnClick = true; brk.Checked = Cfg.Break;
            brk.CheckedChanged += delegate { Cfg.Break = brk.Checked; Cfg.Save(); };
            m.Items.Add(brk);
            ToolStripMenuItem every = new ToolStripMenuItem("Mola aralığı");
            foreach (int mins in new int[] { 30, 45, 50, 60, 90 })
            {
                int mm = mins;
                ToolStripMenuItem it = Item(mm + " dakika", null); it.Checked = Cfg.BreakMin == mm;
                it.Click += delegate { Cfg.BreakMin = mm; Cfg.Save(); foreach (ToolStripMenuItem x in every.DropDownItems) x.Checked = x == it; };
                every.DropDownItems.Add(it);
            }
            m.Items.Add(every);

            ToolStripMenuItem size = new ToolStripMenuItem("Boyut");
            string[] names = { "Küçük", "Orta", "Büyük", "Çok büyük" }; int[] vals = { 2, 3, 4, 5 };
            for (int i = 0; i < 4; i++)
            {
                int v = vals[i];
                ToolStripMenuItem it = Item(names[i], null); it.Checked = Cfg.Scale == v;
                it.Click += delegate { Cfg.Scale = v; Cfg.Save(); pet.Resize2(); foreach (ToolStripMenuItem x in size.DropDownItems) x.Checked = x == it; };
                size.DropDownItems.Add(it);
            }
            m.Items.Add(size);

            ToolStripMenuItem talk = Item("Konuşsun", null); talk.CheckOnClick = true; talk.Checked = Cfg.Talk;
            talk.CheckedChanged += delegate { Cfg.Talk = talk.Checked; Cfg.Save(); };
            m.Items.Add(talk);
            ToolStripMenuItem snd = Item("Sesler", null); snd.CheckOnClick = true; snd.Checked = Cfg.Sound;
            snd.CheckedChanged += delegate { Cfg.Sound = snd.Checked; Cfg.Save(); };
            m.Items.Add(snd);
            ToolStripMenuItem st = Item("Windows açılınca başlat", null); st.CheckOnClick = true; st.Checked = File.Exists(StartupLink());
            st.CheckedChanged += delegate { SetStartup(st.Checked); };
            m.Items.Add(st);
            m.Items.Add(new ToolStripSeparator());
            m.Items.Add(Item("Çıkış", delegate { tray.Visible = false; Application.Exit(); }));
            tray.ContextMenuStrip = m;
            tray.MouseClick += delegate (object s, MouseEventArgs e) { if (e.Button == MouseButtons.Left) pet.Summon(); };
        }
        static string StartupLink() { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Startup), "Simit.lnk"); }
        static void SetStartup(bool on)
        {
            try
            {
                string lnk = StartupLink();
                if (!on) { if (File.Exists(lnk)) File.Delete(lnk); return; }
                Type t = Type.GetTypeFromProgID("WScript.Shell");
                object sh = Activator.CreateInstance(t);
                object sc = t.InvokeMember("CreateShortcut", BindingFlags.InvokeMethod, null, sh, new object[] { lnk });
                Type lt = sc.GetType();
                string ps = Path.Combine(Environment.SystemDirectory, @"WindowsPowerShell\v1.0\powershell.exe");
                lt.InvokeMember("TargetPath", BindingFlags.SetProperty, null, sc, new object[] { ps });
                lt.InvokeMember("Arguments", BindingFlags.SetProperty, null, sc, new object[] { "-NoProfile -WindowStyle Hidden -ExecutionPolicy Bypass -File \"" + script + "\"" });
                lt.InvokeMember("WorkingDirectory", BindingFlags.SetProperty, null, sc, new object[] { Path.GetDirectoryName(script) });
                lt.InvokeMember("WindowStyle", BindingFlags.SetProperty, null, sc, new object[] { 7 });
                lt.InvokeMember("Description", BindingFlags.SetProperty, null, sc, new object[] { "Simit masaüstü kedisi" });
                lt.InvokeMember("Save", BindingFlags.InvokeMethod, null, sc, null);
            }
            catch (Exception ex) { Log("Başlangıç kısayolu: " + ex.Message); }
        }
    }
}
