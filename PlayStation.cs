using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;

namespace GamepadDesk {
    internal static class HidApi {
        [StructLayout(LayoutKind.Sequential)] internal struct InterfaceData { public int Size; public Guid Class; public int Flags; public UIntPtr Reserved; }
        [StructLayout(LayoutKind.Sequential)] internal struct Attributes { public int Size; public ushort Vendor, Product, Version; }
        [StructLayout(LayoutKind.Sequential)] internal struct Caps {
            public ushort Usage, Page, InputLength, OutputLength, FeatureLength;
            [MarshalAs(UnmanagedType.ByValArray,SizeConst=17)] public ushort[] Reserved;
            public ushort LinkNodes, InputButtons, InputValues, InputIndices, OutputButtons, OutputValues, OutputIndices, FeatureButtons, FeatureValues, FeatureIndices;
        }
        [DllImport("hid.dll")] internal static extern void HidD_GetHidGuid(out Guid guid);
        [DllImport("hid.dll",SetLastError=true)] internal static extern bool HidD_GetAttributes(SafeFileHandle handle, ref Attributes attributes);
        [DllImport("hid.dll",SetLastError=true)] internal static extern bool HidD_GetPreparsedData(SafeFileHandle handle,out IntPtr data);
        [DllImport("hid.dll")] internal static extern bool HidD_FreePreparsedData(IntPtr data);
        [DllImport("hid.dll")] internal static extern int HidP_GetCaps(IntPtr data,out Caps caps);
        [DllImport("setupapi.dll",CharSet=CharSet.Unicode,SetLastError=true)] internal static extern IntPtr SetupDiGetClassDevs(ref Guid guid,IntPtr enumerator,IntPtr parent,int flags);
        [DllImport("setupapi.dll",SetLastError=true)] internal static extern bool SetupDiEnumDeviceInterfaces(IntPtr set,IntPtr device,ref Guid guid,int index,ref InterfaceData data);
        [DllImport("setupapi.dll",CharSet=CharSet.Unicode,SetLastError=true)] internal static extern bool SetupDiGetDeviceInterfaceDetail(IntPtr set,ref InterfaceData data,IntPtr detail,int size,out int required,IntPtr device);
        [DllImport("setupapi.dll")] internal static extern bool SetupDiDestroyDeviceInfoList(IntPtr set);
        [DllImport("kernel32.dll",CharSet=CharSet.Unicode,SetLastError=true)] internal static extern SafeFileHandle CreateFile(string name,uint access,uint share,IntPtr security,uint creation,uint flags,IntPtr template);
        [DllImport("kernel32.dll",SetLastError=true)] internal static extern bool WriteFile(SafeFileHandle handle,byte[] data,int size,out int written,IntPtr overlapped);
        internal static IEnumerable<string> Paths() {
            List<string> paths=new List<string>(); Guid guid; HidD_GetHidGuid(out guid);
            IntPtr set=SetupDiGetClassDevs(ref guid,IntPtr.Zero,IntPtr.Zero,0x12);
            if (set==new IntPtr(-1)) return paths;
            try {
                for (int i=0;;i++) {
                    InterfaceData d=new InterfaceData(); d.Size=Marshal.SizeOf(typeof(InterfaceData));
                    if (!SetupDiEnumDeviceInterfaces(set,IntPtr.Zero,ref guid,i,ref d)) break;
                    int size; SetupDiGetDeviceInterfaceDetail(set,ref d,IntPtr.Zero,0,out size,IntPtr.Zero);
                    if (size<6) continue; IntPtr buf=Marshal.AllocHGlobal(size);
                    try {
                        Marshal.WriteInt32(buf,IntPtr.Size==8 ? 8 : 6);
                        if (SetupDiGetDeviceInterfaceDetail(set,ref d,buf,size,out size,IntPtr.Zero)) {
                            string path=Marshal.PtrToStringUni(IntPtr.Add(buf,4));
                            if (path!=null && path.IndexOf("vid_054c",StringComparison.OrdinalIgnoreCase)>=0) paths.Add(path);
                        }
                    } finally { Marshal.FreeHGlobal(buf); }
                }
            } finally { SetupDiDestroyDeviceInfoList(set); }
            return paths;
        }
    }
    internal static class PlayStationReports {
        static double Axis(byte b) { return b<128 ? (b-128)/128.0 : (b-128)/127.0; }
        internal static Snapshot Parse(byte[] data,int length,bool sense,int capacity) {
            if (length<10) return null;
            int id=data[0], offset;
            bool bluetooth=id==0x31 || id==0x11 || (id==1 && capacity>64);
            bool minimal=id==1 && bluetooth;
            if (id==1) offset=1; else if ((sense && id==0x31) || (!sense && id==0x11)) offset=sense ? 2 : 3; else return null;
            int button=offset+(sense && !minimal ? 7 : 4), trigger=offset+(sense && !minimal ? 4 : 7);
            if (button+2>=length || trigger+1>=length) return null;
            Snapshot s=new Snapshot(); s.PlayStation=true; s.Device=(sense ? "DualSense" : "DualShock 4")+(bluetooth ? " · Bluetooth" : " · USB");
            s.LX=Axis(data[offset]); s.LY=Axis(data[offset+1]); s.RX=Axis(data[offset+2]); s.RY=Axis(data[offset+3]);
            int b0=data[button], b1=data[button+1], b2=data[button+2];
            string[] face={"X","A","B","Y"}; for (int i=0;i<4;i++) if ((b0 & (0x10<<i))!=0) s.Down.Add(face[i]);
            int hat=b0 & 15; if (hat==0 || hat==1 || hat==7) s.Down.Add("Up"); if (hat==1 || hat==2 || hat==3) s.Down.Add("Right");
            if (hat==3 || hat==4 || hat==5) s.Down.Add("Down"); if (hat==5 || hat==6 || hat==7) s.Down.Add("Left");
            string[] buttons={"LB","RB","LT","RT","Back","Start","LS","RS"};
            for (int i=0;i<8;i++) if ((b1 & (1<<i))!=0) s.Down.Add(buttons[i]);
            if (data[trigger]>=40) s.Down.Add("LT"); if (data[trigger+1]>=40) s.Down.Add("RT");
            if ((b2&1)!=0) s.Down.Add("Extra1"); if ((b2&2)!=0) s.Down.Add("Extra2"); if (sense && (b2&4)!=0) s.Down.Add("Extra3");
            return s;
        }
        internal static uint Crc(byte[] data,int count) {
            uint crc=0xffffffff; crc=Step(crc,0xa2);
            for (int i=0;i<count;i++) crc=Step(crc,data[i]); return ~crc;
        }
        static uint Step(uint crc,byte b) {
            crc^=b; for (int j=0;j<8;j++) crc=(crc>>1)^((crc&1)!=0 ? 0xedb88320u : 0u); return crc;
        }
        internal static byte[] Rumble(bool sense,bool bluetooth,byte left,byte right,int sequence,int outputLength) {
            if (bluetooth && outputLength!=78) return null;
            int size=bluetooth ? 78 : sense ? 63 : 32;
            if (outputLength<size) { if (!bluetooth && sense && outputLength>=48) size=outputLength; else return null; }
            byte[] b=new byte[Math.Max(size,outputLength)]; int common;
            if (sense) {
                b[0]=(byte)(bluetooth ? 0x31 : 0x02); common=bluetooth ? 3 : 1;
                if (bluetooth) { b[1]=(byte)((sequence&15)<<4); b[2]=0x10; }
                b[common]=3; b[common+2]=right; b[common+3]=left;
            } else {
                b[0]=(byte)(bluetooth ? 0x11 : 0x05); common=bluetooth ? 3 : 1;
                if (bluetooth) b[1]=0xc0;
                b[common]=1; b[common+3]=right; b[common+4]=left;
            }
            if (bluetooth) { uint crc=Crc(b,74); for (int i=0;i<4;i++) b[74+i]=(byte)(crc>>(8*i)); }
            return b;
        }
    }
    internal sealed class PsDevice : IDisposable {
        readonly bool sense; readonly int inputLength, outputLength; readonly object gate=new object();
        readonly FileStream input; readonly SafeFileHandle writer; readonly byte[] buffer;
        Snapshot latest; bool alive=true, disposed, bluetooth; int sequence;
        internal bool Alive { get { lock(gate) return alive && !disposed; } }
        internal Snapshot Latest { get { lock(gate) return latest; } }
        PsDevice(SafeFileHandle handle,SafeFileHandle writer,bool sense,int inputLength,int outputLength) {
            this.sense=sense; this.inputLength=inputLength; this.outputLength=outputLength; this.writer=writer;
            input=new FileStream(handle,FileAccess.Read,1,true); buffer=new byte[inputLength]; BeginRead();
        }
        internal static PsDevice Open() {
            foreach (string path in HidApi.Paths()) {
                SafeFileHandle h=HidApi.CreateFile(path,0x80000000,3,IntPtr.Zero,3,0x40000000,IntPtr.Zero);
                if (h.IsInvalid) { h.Dispose(); continue; }
                SafeFileHandle w=null;
                try {
                    HidApi.Attributes a=new HidApi.Attributes(); a.Size=Marshal.SizeOf(typeof(HidApi.Attributes));
                    if (!HidApi.HidD_GetAttributes(h,ref a) || a.Vendor!=0x054c || (a.Product!=0x05c4 && a.Product!=0x09cc && a.Product!=0x0ce6 && a.Product!=0x0df2)) continue;
                    IntPtr prep; if (!HidApi.HidD_GetPreparsedData(h,out prep)) continue;
                    HidApi.Caps c; try { if (HidApi.HidP_GetCaps(prep,out c)!=0x00110000 || c.Page!=1 || c.Usage!=5 || c.InputLength<10) continue; }
                    finally { HidApi.HidD_FreePreparsedData(prep); }
                    w=HidApi.CreateFile(path,0x40000000,3,IntPtr.Zero,3,0,IntPtr.Zero);
                    PsDevice device=new PsDevice(h,w,a.Product==0x0ce6 || a.Product==0x0df2,c.InputLength,c.OutputLength);
                    h=null; w=null; return device;
                } catch (Exception) {} finally { if (h!=null) h.Dispose(); if (w!=null) w.Dispose(); }
            }
            return null;
        }
        void BeginRead() {
            try { input.BeginRead(buffer,0,buffer.Length,ReadDone,null); } catch (Exception) { lock(gate) alive=false; }
        }
        void ReadDone(IAsyncResult ar) {
            try {
                int n=input.EndRead(ar); Snapshot s=PlayStationReports.Parse(buffer,n,sense,inputLength);
                lock(gate) {
                    if (disposed || n==0) { alive=false; return; }
                    if (s!=null) { latest=s; bluetooth=s.Device.EndsWith("Bluetooth"); }
                }
                BeginRead();
            } catch (Exception) { lock(gate) alive=false; }
        }
        internal bool Vibrate(ushort left,ushort right) {
            lock(gate) {
                if (!alive || disposed || latest==null || writer.IsInvalid || writer.IsClosed) return false;
                byte[] b=PlayStationReports.Rumble(sense,bluetooth,(byte)(left>>8),(byte)(right>>8),sequence++,outputLength);
                if (b==null) return false; int written; return HidApi.WriteFile(writer,b,b.Length,out written,IntPtr.Zero) && written==b.Length;
            }
        }
        public void Dispose() {
            lock(gate) { if (disposed) return; disposed=true; alive=false; }
            input.Dispose(); if (writer!=null) writer.Dispose();
        }
    }
    internal sealed class PsReader : IDisposable {
        PsDevice device; long nextScan;
        internal Snapshot Read(long now) {
            if (device!=null && !device.Alive) { device.Dispose(); device=null; nextScan=0; }
            if (device==null && now>=nextScan) { nextScan=now+3000; device=PsDevice.Open(); }
            return device==null ? null : device.Latest;
        }
        internal bool Vibrate(ushort left,ushort right) { return device!=null && device.Vibrate(left,right); }
        public void Dispose() { if (device!=null) { device.Dispose(); device=null; } }
    }
}
