using System;
using System.Runtime.InteropServices;

namespace GamepadDesk {
    internal static class Native {
        [StructLayout(LayoutKind.Sequential)] internal struct Pad {
            public ushort Buttons;
            public byte LeftTrigger, RightTrigger;
            public short LX, LY, RX, RY;
        }
        [StructLayout(LayoutKind.Sequential)] internal struct State { public uint Packet; public Pad Pad; }
        [DllImport("xinput1_4.dll", EntryPoint="XInputGetState")] static extern uint X14(uint index, out State state);
        [DllImport("xinput1_3.dll", EntryPoint="XInputGetState")] static extern uint X13(uint index, out State state);
        [DllImport("xinput9_1_0.dll", EntryPoint="XInputGetState")] static extern uint X910(uint index, out State state);
        [StructLayout(LayoutKind.Sequential)] struct Vibration { public ushort Left, Right; }
        [DllImport("xinput1_4.dll", EntryPoint="XInputSetState")] static extern uint V14(uint index, ref Vibration vibration);
        [DllImport("xinput1_3.dll", EntryPoint="XInputSetState")] static extern uint V13(uint index, ref Vibration vibration);
        [DllImport("xinput9_1_0.dll", EntryPoint="XInputSetState")] static extern uint V910(uint index, ref Vibration vibration);
        internal static bool Vibrate(uint index,ushort left,ushort right) {
            Vibration v=new Vibration(); v.Left=left; v.Right=right;
            if (xVersion==14) return V14(index,ref v)==0; if (xVersion==13) return V13(index,ref v)==0;
            if (xVersion==910) return V910(index,ref v)==0; return false;
        }
        static int xVersion;
        internal static bool GetXState(uint index, out State state) {
            state = new State();
            if (xVersion == 0) {
                try { uint result = X14(index, out state); xVersion = 14; return result == 0; } catch (DllNotFoundException) {} catch (EntryPointNotFoundException) {}
                try { uint result = X13(index, out state); xVersion = 13; return result == 0; } catch (DllNotFoundException) {} catch (EntryPointNotFoundException) {}
                try { uint result = X910(index, out state); xVersion = 910; return result == 0; } catch (DllNotFoundException) {} catch (EntryPointNotFoundException) {}
                xVersion = -1;
            }
            if (xVersion == 14) return X14(index, out state) == 0;
            if (xVersion == 13) return X13(index, out state) == 0;
            if (xVersion == 910) return X910(index, out state) == 0;
            return false;
        }
        [StructLayout(LayoutKind.Sequential)] internal struct JoyInfo {
            public uint Size, Flags, X, Y, Z, R, U, V, Buttons, ButtonNumber, Pov, Reserved1, Reserved2;
        }
        [DllImport("winmm.dll")] internal static extern uint joyGetNumDevs();
        [DllImport("winmm.dll")] internal static extern uint joyGetPosEx(uint id, ref JoyInfo info);
        [StructLayout(LayoutKind.Sequential, CharSet=CharSet.Unicode)] internal struct JoyCaps {
            public ushort Mid, Pid;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst=32)] public string Name;
            public uint XMin, XMax, YMin, YMax, ZMin, ZMax, Buttons, PeriodMin, PeriodMax;
            public uint RMin, RMax, UMin, UMax, VMin, VMax, Caps, MaxAxes, NumAxes, MaxButtons;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst=32)] public string RegKey;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst=260)] public string Oem;
        }
        [DllImport("winmm.dll", CharSet=CharSet.Unicode, EntryPoint="joyGetDevCapsW")] internal static extern uint joyGetDevCaps(UIntPtr id, out JoyCaps caps, uint size);
        [StructLayout(LayoutKind.Sequential)] struct MouseInput {
            public int X, Y;
            public uint Data, Flags, Time;
            public UIntPtr Extra;
        }
        [StructLayout(LayoutKind.Sequential)] struct KeyInput {
            public ushort Vk, Scan;
            public uint Flags, Time;
            public UIntPtr Extra;
        }
        [StructLayout(LayoutKind.Explicit)] struct InputUnion {
            [FieldOffset(0)] public MouseInput Mouse;
            [FieldOffset(0)] public KeyInput Key;
        }
        [StructLayout(LayoutKind.Sequential)] struct Input { public uint Type; public InputUnion Data; }
        [DllImport("user32.dll", SetLastError=true)] static extern uint SendInput(uint count, Input[] inputs, int size);
        [DllImport("user32.dll", SetLastError=true)] internal static extern bool RegisterHotKey(IntPtr hwnd, int id, uint modifiers, uint key);
        [DllImport("user32.dll")] internal static extern bool UnregisterHotKey(IntPtr hwnd, int id);
        [DllImport("dwmapi.dll")] static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int value, int size);
        internal static void SetMonochromeChrome(IntPtr hwnd, bool darkMode, int caption, int text, int border) {
            try {
                int dark=darkMode ? 1 : 0; if (DwmSetWindowAttribute(hwnd,20,ref dark,4)!=0) DwmSetWindowAttribute(hwnd,19,ref dark,4);
                DwmSetWindowAttribute(hwnd,35,ref caption,4); DwmSetWindowAttribute(hwnd,36,ref text,4); DwmSetWindowAttribute(hwnd,34,ref border,4);
            } catch (DllNotFoundException) {} catch (EntryPointNotFoundException) {}
        }
        static bool Send(Input input) { return SendInput(1, new Input[] { input }, Marshal.SizeOf(typeof(Input))) == 1; }
        internal static bool Move(int x, int y) {
            Input i = new Input(); i.Type = 0; i.Data.Mouse.X = x; i.Data.Mouse.Y = y; i.Data.Mouse.Flags = 1;
            return Send(i);
        }
        internal static bool Mouse(uint flags, int data) {
            Input i = new Input(); i.Type = 0; i.Data.Mouse.Flags = flags; i.Data.Mouse.Data = unchecked((uint)data);
            return Send(i);
        }
        internal static bool Key(int vk, bool up) {
            bool extended = (vk >= 0x21 && vk <= 0x28) || vk == 0x2D || vk == 0x2E || vk == 0x5B || vk == 0x5C || vk == 0xA3 || vk == 0xA5 || vk == 0x6F || vk == 0x90;
            Input i = new Input(); i.Type = 1; i.Data.Key.Vk = (ushort)vk;
            i.Data.Key.Flags = (uint)((up ? 2 : 0) | (extended ? 1 : 0));
            return Send(i);
        }
    }
}
