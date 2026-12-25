using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace GamepadDesk {
    internal sealed class Profile {
        public int Version { get; set; }
        public Dictionary<string,string> Bindings { get; set; }
        public string LeftStick { get; set; }
        public string RightStick { get; set; }
        public int DeadZone { get; set; }
        public int MouseSpeed { get; set; }
        public int ScrollSpeed { get; set; }
        public int[] GenericAxes { get; set; }
        public int[] GenericTriggers { get; set; }
        public Dictionary<string,string> DoubleBindings { get; set; }
        public Dictionary<string,string> HoldBindings { get; set; }
        public int DoubleMs { get; set; }
        public int HoldMs { get; set; }
        public int Smoothing { get; set; }
        public string ThemeName { get; set; }
        public bool? MinimizeToTray { get; set; }
        public double[] Centers { get; set; }
        public double[] Minimums { get; set; }
        public double[] Maximums { get; set; }
        public string CalibrationDevice { get; set; }
        internal static readonly string[] Buttons = { "A", "B", "X", "Y", "LB", "RB", "LT", "RT", "Back", "Start", "LS", "RS", "Up", "Down", "Left", "Right", "Extra1", "Extra2", "Extra3", "Extra4", "Extra5", "Extra6" };
        internal static readonly string[] Modes = { "none", "mouse", "scroll", "wasd", "arrows" };
        internal static Profile Create() {
            Profile p = new Profile(); p.Version = 1; p.Bindings = new Dictionary<string,string>();
            foreach (string b in Buttons) p.Bindings[b] = "none";
            p.Bindings["A"] = "left"; p.Bindings["B"] = "right"; p.Bindings["X"] = "key:13"; p.Bindings["Y"] = "key:32";
            p.Bindings["LB"] = "wheelup"; p.Bindings["RB"] = "wheeldown";
            p.Bindings["LT"] = "right"; p.Bindings["RT"] = "left";
            p.Bindings["Back"] = "key:27"; p.Bindings["Start"] = "key:13"; p.Bindings["LS"] = "key:9"; p.Bindings["RS"] = "middle";
            p.Bindings["Up"] = "key:38"; p.Bindings["Down"] = "key:40"; p.Bindings["Left"] = "key:37"; p.Bindings["Right"] = "key:39";
            p.LeftStick = "mouse"; p.RightStick = "scroll"; p.DeadZone = 20; p.MouseSpeed = 850; p.ScrollSpeed = 8;
            p.GenericAxes = new int[] { 0, 1, 2, 3 }; p.GenericTriggers = new int[] { 0, 0 };
            p.DoubleBindings=new Dictionary<string,string>(); p.HoldBindings=new Dictionary<string,string>();
            foreach (string b in Buttons) { p.DoubleBindings[b]="none"; p.HoldBindings[b]="none"; }
            p.DoubleMs=300; p.HoldMs=500; p.Smoothing=25; p.ThemeName="black"; p.MinimizeToTray=true;
            p.Centers=new double[4]; p.Minimums=new double[] {-1,-1,-1,-1}; p.Maximums=new double[] {1,1,1,1}; return p;
        }
        internal void Normalize() {
            Profile d = Create(); Version = 1;
            if (Bindings == null) Bindings = new Dictionary<string,string>();
            foreach (string b in Buttons) {
                string a; if (!Bindings.TryGetValue(b, out a) || !Actions.Valid(a)) Bindings[b] = d.Bindings[b];
            }
            if (Array.IndexOf(Modes, LeftStick) < 0) LeftStick = d.LeftStick;
            if (Array.IndexOf(Modes, RightStick) < 0) RightStick = d.RightStick;
            DeadZone = Math.Max(5, Math.Min(60, DeadZone)); MouseSpeed = Math.Max(100, Math.Min(2500, MouseSpeed));
            ScrollSpeed = Math.Max(1, Math.Min(20, ScrollSpeed));
            if (GenericAxes == null || GenericAxes.Length != 4) GenericAxes = d.GenericAxes;
            for (int i = 0; i < 4; i++) if (GenericAxes[i] < 0 || GenericAxes[i] > 5) GenericAxes[i] = i;
            if (GenericTriggers == null || GenericTriggers.Length != 2) GenericTriggers = d.GenericTriggers;
            for (int i=0;i<2;i++) if (GenericTriggers[i]<0 || GenericTriggers[i]>12) GenericTriggers[i]=0;
            if (DoubleBindings==null) DoubleBindings=new Dictionary<string,string>();
            if (HoldBindings==null) HoldBindings=new Dictionary<string,string>();
            foreach (string b in Buttons) {
                if (!DoubleBindings.ContainsKey(b) || !Actions.Valid(DoubleBindings[b])) DoubleBindings[b]="none";
                if (!HoldBindings.ContainsKey(b) || !Actions.Valid(HoldBindings[b])) HoldBindings[b]="none";
            }
            DoubleMs=DoubleMs==0 ? 300 : Math.Max(150,Math.Min(700,DoubleMs));
            HoldMs=HoldMs==0 ? 500 : Math.Max(250,Math.Min(1500,HoldMs));
            Smoothing=Math.Max(0,Math.Min(90,Smoothing));
            if (ThemeName!="black" && ThemeName!="white" && ThemeName!="gray") ThemeName="black";
            if (!MinimizeToTray.HasValue) MinimizeToTray=true;
            if (Centers==null || Centers.Length!=4 || Minimums==null || Minimums.Length!=4 || Maximums==null || Maximums.Length!=4) {
                Centers=d.Centers; Minimums=d.Minimums; Maximums=d.Maximums;
            }
            for (int i=0;i<4;i++) if (Double.IsNaN(Centers[i]) || Double.IsNaN(Minimums[i]) || Double.IsNaN(Maximums[i]) ||
                Centers[i]<-0.4 || Centers[i]>0.4 || Minimums[i]<-1.1 || Maximums[i]>1.1 || Minimums[i]>Centers[i]-0.45 || Maximums[i]<Centers[i]+0.45) {
                Centers[i]=0; Minimums[i]=-1; Maximums[i]=1;
            }
        }
        internal Snapshot Calibrate(Snapshot s) {
            if (s==null) return null;
            if (!String.IsNullOrEmpty(CalibrationDevice) && CalibrationDevice!=s.Device) return s;
            Snapshot n=new Snapshot(); n.Device=s.Device; n.Generic=s.Generic; n.PlayStation=s.PlayStation; n.Down=s.Down;
            double[] v={s.LX,s.LY,s.RX,s.RY};
            for (int i=0;i<4;i++) { double d=v[i]-Centers[i]; double range=d<0 ? Centers[i]-Minimums[i] : Maximums[i]-Centers[i]; v[i]=Math.Max(-1,Math.Min(1,d/Math.Max(0.45,range))); }
            n.LX=v[0]; n.LY=v[1]; n.RX=v[2]; n.RY=v[3]; return n;
        }
    }
    internal static class Actions {
        internal static readonly int[] KeysList = MakeKeys();
        static int[] MakeKeys() {
            List<int> keys = new List<int>();
            for (int i = 65; i <= 90; i++) keys.Add(i);
            for (int i = 48; i <= 57; i++) keys.Add(i);
            for (int i = 112; i <= 123; i++) keys.Add(i);
            keys.AddRange(new int[] { 32,13,27,9,8,46,45,36,35,33,34,37,38,39,40,160,161,162,163,164,165,91,20,19,186,187,188,189,190,191,192,219,220,221,222 });
            return keys.ToArray();
        }
        internal static bool Valid(string a) {
            if (a == "none" || a == "left" || a == "right" || a == "middle" || a == "wheelup" || a == "wheeldown" || a == "wheelleft" || a == "wheelright") return true;
            if (a != null && a.StartsWith("keys:")) {
                string[] parts=a.Substring(5).Split(','); if (parts.Length<2 || parts.Length>5) return false;
                HashSet<int> seen=new HashSet<int>();
                for (int i=0;i<parts.Length;i++) { int v; if (!Int32.TryParse(parts[i],out v) || Array.IndexOf(KeysList,v)<0 || !seen.Add(v)) return false;
                    if (i<parts.Length-1 && !Modifier(v)) return false; }
                return true;
            }
            int k; return a != null && a.StartsWith("key:") && Int32.TryParse(a.Substring(4), out k) && Array.IndexOf(KeysList, k) >= 0;
        }
        internal static bool Modifier(int k) { return k==160 || k==162 || k==164 || k==91 || k==161 || k==163 || k==165; }
        internal static string KeyName(int k) {
            if (k>=48 && k<=57) return ((char)k).ToString();
            switch (k) {
                case 32: return "Пробел"; case 13: return "Enter"; case 27: return "Esc"; case 9: return "Tab"; case 8: return "Backspace";
                case 46: return "Delete"; case 45: return "Insert"; case 36: return "Home"; case 35: return "End";
                case 33: return "Page Up"; case 34: return "Page Down"; case 37: return "←"; case 38: return "↑"; case 39: return "→"; case 40: return "↓";
                case 160: return "Left Shift"; case 161: return "Right Shift"; case 162: return "Left Ctrl"; case 163: return "Right Ctrl";
                case 164: return "Left Alt"; case 165: return "Right Alt"; case 91: return "Left Win"; case 20: return "Caps Lock"; case 19: return "Pause";
                case 186: return ";"; case 187: return "="; case 188: return ","; case 189: return "-"; case 190: return ".";
                case 191: return "/"; case 192: return "`"; case 219: return "["; case 220: return "\\"; case 221: return "]"; case 222: return "'";
            }
            return ((Keys)k).ToString();
        }
        internal static string Name(string a) {
            if (a == "none") return "Без действия";
            if (a == "left") return "ЛКМ"; if (a == "right") return "ПКМ"; if (a == "middle") return "СКМ";
            if (a == "wheelup") return "Колесо вверх"; if (a == "wheeldown") return "Колесо вниз";
            if (a == "wheelleft") return "Колесо влево"; if (a == "wheelright") return "Колесо вправо";
            if (a != null && a.StartsWith("keys:")) {
                List<string> names=new List<string>(); foreach (string part in a.Substring(5).Split(',')) names.Add(KeyName(Int32.Parse(part)));
                return String.Join(" + ",names.ToArray());
            }
            if (a != null && a.StartsWith("key:")) return "Клавиша · " + KeyName(Int32.Parse(a.Substring(4)));
            return "Без действия";
        }
        internal static string ModeName(string m) {
            switch (m) { case "mouse": return "Курсор мыши"; case "scroll": return "Прокрутка"; case "wasd": return "W A S D"; case "arrows": return "Стрелки"; default: return "Без действия"; }
        }
    }
    internal sealed class Snapshot {
        public string Device;
        public bool Generic;
        public bool PlayStation;
        public HashSet<string> Down = new HashSet<string>();
        public double LX, LY, RX, RY;
    }
    internal sealed class PadReader : IDisposable {
        readonly PsReader playstation=new PsReader(); int xIndex=-1; bool usingPs;
        int genericId = -1;
        long nextScan;
        Native.JoyCaps caps;
        static readonly ushort[] masks = { 0x1000,0x2000,0x4000,0x8000,0x0100,0x0200,0,0,0x0020,0x0010,0x0040,0x0080,0x0001,0x0002,0x0004,0x0008 };
        static double Axis(short v) { return v < 0 ? v / 32768.0 : v / 32767.0; }
        static double JoyAxis(uint value, uint min, uint max) { return max <= min ? 0 : Math.Max(-1, Math.Min(1, 2.0 * (value - (double)min) / (max - (double)min) - 1)); }
        public Snapshot Read(long now, int[] axes, int[] triggers) {
            Snapshot ps=playstation.Read(now); if (ps!=null) { usingPs=true; xIndex=-1; return ps; }
            usingPs=false; xIndex=-1;
            for (uint i = 0; i < 4; i++) {
                Native.State s; if (!Native.GetXState(i, out s)) continue;
                xIndex=(int)i;
                genericId = -1;
                Snapshot n = new Snapshot(); n.Device = "XInput · " + (i + 1);
                for (int j = 0; j < masks.Length; j++) if (masks[j] != 0 && (s.Pad.Buttons & masks[j]) != 0) n.Down.Add(Profile.Buttons[j]);
                if (s.Pad.LeftTrigger >= 40) n.Down.Add("LT"); if (s.Pad.RightTrigger >= 40) n.Down.Add("RT");
                n.LX = Axis(s.Pad.LX); n.LY = -Axis(s.Pad.LY); n.RX = Axis(s.Pad.RX); n.RY = -Axis(s.Pad.RY); return n;
            }
            Native.JoyInfo info = new Native.JoyInfo(); info.Size = (uint)Marshal.SizeOf(typeof(Native.JoyInfo)); info.Flags = 0xFF;
            if (genericId >= 0 && Native.joyGetPosEx((uint)genericId, ref info) != 0) { genericId = -1; nextScan = 0; }
            if (genericId < 0 && now >= nextScan) {
                nextScan = now + 1000;
                for (uint i = 0; i < Native.joyGetNumDevs(); i++) {
                    if (Native.joyGetPosEx(i, ref info) != 0) continue;
                    Native.JoyCaps c; if (Native.joyGetDevCaps(new UIntPtr(i), out c, (uint)Marshal.SizeOf(typeof(Native.JoyCaps))) != 0) continue;
                    genericId = (int)i; caps = c; break;
                }
            }
            if (genericId < 0) return null;
            Snapshot g = new Snapshot(); g.Device = String.IsNullOrEmpty(caps.Name) ? "Обычный контроллер" : caps.Name; g.Generic = true;
            string[] genericButtons = { "A","B","X","Y","LB","RB","Back","Start","LS","RS","Extra1","Extra2","Extra3","Extra4","Extra5","Extra6" };
            for (int i = 0; i < genericButtons.Length; i++) if ((info.Buttons & (1u << i)) != 0) g.Down.Add(genericButtons[i]);
            if (info.Pov != 0xFFFF && info.Pov < 36000) {
                double angle = info.Pov / 100.0 * Math.PI / 180.0;
                if (Math.Cos(angle) > 0.5) g.Down.Add("Up"); if (Math.Cos(angle) < -0.5) g.Down.Add("Down");
                if (Math.Sin(angle) > 0.5) g.Down.Add("Right"); if (Math.Sin(angle) < -0.5) g.Down.Add("Left");
            }
            double[] values = { JoyAxis(info.X,caps.XMin,caps.XMax), JoyAxis(info.Y,caps.YMin,caps.YMax),
                (caps.Caps & 1) != 0 ? JoyAxis(info.Z,caps.ZMin,caps.ZMax) : 0,
                (caps.Caps & 2) != 0 ? JoyAxis(info.R,caps.RMin,caps.RMax) : 0,
                (caps.Caps & 4) != 0 ? JoyAxis(info.U,caps.UMin,caps.UMax) : 0,
                (caps.Caps & 8) != 0 ? JoyAxis(info.V,caps.VMin,caps.VMax) : 0 };
            g.LX = values[axes[0]]; g.LY = values[axes[1]]; g.RX = values[axes[2]]; g.RY = values[axes[3]];
            for (int i=0;i<2;i++) {
                int t=triggers[i]; if (t==0) continue;
                double v=values[(t-1)/2] * (t%2==1 ? 1 : -1);
                if (v>0.4) g.Down.Add(i==0 ? "LT" : "RT");
            }
            return g;
        }
        internal bool Vibrate(ushort left,ushort right) {
            if (usingPs) return playstation.Vibrate(left,right);
            return xIndex>=0 && Native.Vibrate((uint)xIndex,left,right);
        }
        public void Dispose() { playstation.Dispose(); }
    }
    internal interface IOutput {
        bool Key(int vk, bool up);
        bool Mouse(uint flags, int data);
        bool Move(int x, int y);
    }
    internal sealed class WindowsOutput : IOutput {
        public bool Key(int vk, bool up) { return Native.Key(vk,up); }
        public bool Mouse(uint flags, int data) { return Native.Mouse(flags,data); }
        public bool Move(int x, int y) { return Native.Move(x,y); }
    }
    internal sealed class Engine {
        readonly IOutput output;
        readonly Gestures gestures=new Gestures();
        internal Engine() : this(new WindowsOutput()) {}
        internal Engine(IOutput output) { this.output=output; }
        HashSet<string> held = new HashSet<string>();
        Dictionary<string,double> repeats = new Dictionary<string,double>();
        double mouseX, mouseY, wheelX, wheelY, smoothX, smoothY;
        internal bool OutputFailed { get; private set; }
        static void AddStick(HashSet<string> actions, string mode, double x, double y) {
            if (mode != "wasd" && mode != "arrows") return;
            int[] k = mode == "wasd" ? new int[] { 65,68,87,83 } : new int[] { 37,39,38,40 };
            if (x < -0.45) actions.Add("key:" + k[0]); if (x > 0.45) actions.Add("key:" + k[1]);
            if (y < -0.45) actions.Add("key:" + k[2]); if (y > 0.45) actions.Add("key:" + k[3]);
        }
        internal static HashSet<string> Desired(Snapshot s, Profile p) {
            HashSet<string> a = new HashSet<string>();
            foreach (string b in s.Down) {
                string value; if (!p.Bindings.TryGetValue(b,out value) || value=="none") continue;
                AddAction(a,value);
            }
            AddStick(a, p.LeftStick, s.LX, s.LY); AddStick(a, p.RightStick, s.RX, s.RY); return a;
        }
        internal static void AddAction(HashSet<string> a,string value) {
            if (value==null || value=="none") return;
            if (value.StartsWith("keys:")) foreach (string k in value.Substring(5).Split(',')) a.Add("key:"+k);
            else a.Add(value);
        }
        static void Dead(ref double x, ref double y, double dz) {
            double len = Math.Sqrt(x*x + y*y); if (len <= dz) { x = y = 0; return; }
            double scaled = (Math.Min(1, len) - dz) / (1 - dz); x = x / len * scaled; y = y / len * scaled;
        }
        bool Emit(string a, bool up) {
            if (a.StartsWith("key:")) return output.Key(Int32.Parse(a.Substring(4)), up);
            if (a == "left") return output.Mouse(up ? 4u : 2u, 0);
            if (a == "right") return output.Mouse(up ? 16u : 8u, 0);
            if (a == "middle") return output.Mouse(up ? 64u : 32u, 0);
            return true;
        }
        static bool IsWheel(string a) { return a.StartsWith("wheel"); }
        static bool IsModifier(string a) { return a.StartsWith("key:") && Actions.Modifier(Int32.Parse(a.Substring(4))); }
        void Wheel(string a) {
            bool ok = true;
            if (a == "wheelup") ok = output.Mouse(0x800,120); if (a == "wheeldown") ok = output.Mouse(0x800,-120);
            if (a == "wheelleft") ok = output.Mouse(0x1000,-120); if (a == "wheelright") ok = output.Mouse(0x1000,120);
            if (!ok) OutputFailed = true;
        }
        internal void Tick(Snapshot s, Profile p, double dt) {
            if (s == null) { Release(); return; }
            dt = Math.Max(0, Math.Min(0.05, dt));
            double lx=s.LX, ly=s.LY, rx=s.RX, ry=s.RY;
            Dead(ref lx, ref ly, p.DeadZone/100.0); Dead(ref rx, ref ry, p.DeadZone/100.0);
            HashSet<string> desired=gestures.Update(s.Down,p,dt);
            AddStick(desired,p.LeftStick,lx,ly); AddStick(desired,p.RightStick,rx,ry);
            foreach (string a in held) if (!IsModifier(a) && !desired.Contains(a) && !Emit(a,true)) OutputFailed = true;
            foreach (string a in held) if (IsModifier(a) && !desired.Contains(a) && !Emit(a,true)) OutputFailed = true;
            HashSet<string> next = new HashSet<string>();
            foreach (string a in desired) if (IsModifier(a)) {
                if (held.Contains(a) || Emit(a,false)) next.Add(a); else OutputFailed=true;
            }
            foreach (string a in desired) {
                if (IsModifier(a)) continue;
                if (IsWheel(a)) {
                    double t; if (!repeats.TryGetValue(a,out t)) { Wheel(a); repeats[a] = 0.12; }
                    else { t -= dt; if (t <= 0) { Wheel(a); t = 0.12; } repeats[a] = t; }
                } else if (held.Contains(a) || Emit(a,false)) next.Add(a); else OutputFailed = true;
            }
            List<string> expired = new List<string>(); foreach (string a in repeats.Keys) if (!desired.Contains(a)) expired.Add(a);
            foreach (string a in expired) repeats.Remove(a); held = next;
            double mx=0,my=0,wx=0,wy=0;
            if (p.LeftStick == "mouse") { mx+=lx; my+=ly; } if (p.RightStick == "mouse") { mx+=rx; my+=ry; }
            if (p.LeftStick == "scroll") { wx+=lx; wy+=ly; } if (p.RightStick == "scroll") { wx+=rx; wy+=ry; }
            double blend=p.Smoothing==0 ? 1 : 1-Math.Exp(-dt/(0.015+0.20*p.Smoothing/90.0));
            smoothX+=(mx-smoothX)*blend; smoothY+=(my-smoothY)*blend;
            if (Math.Abs(smoothX)<0.005) smoothX=0; if (Math.Abs(smoothY)<0.005) smoothY=0;
            mouseX += smoothX*p.MouseSpeed*dt; mouseY += smoothY*p.MouseSpeed*dt;
            int dx=(int)mouseX, dy=(int)mouseY; mouseX-=dx; mouseY-=dy;
            if ((dx != 0 || dy != 0) && !output.Move(dx,dy)) OutputFailed = true;
            wheelX += wx*p.ScrollSpeed*dt; wheelY += -wy*p.ScrollSpeed*dt;
            int sx=(int)wheelX, sy=(int)wheelY; wheelX-=sx; wheelY-=sy;
            if (sx != 0 && !output.Mouse(0x1000,sx*120)) OutputFailed = true;
            if (sy != 0 && !output.Mouse(0x800,sy*120)) OutputFailed = true;
        }
        internal void Release() {
            foreach (string a in held) if (!IsModifier(a) && !Emit(a,true)) OutputFailed = true;
            foreach (string a in held) if (IsModifier(a) && !Emit(a,true)) OutputFailed = true;
            held.Clear(); repeats.Clear(); gestures.Reset(); mouseX=mouseY=wheelX=wheelY=smoothX=smoothY=0;
        }
        internal void ClearFailure() { OutputFailed = false; }
    }
}
