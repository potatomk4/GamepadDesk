using System;
using Microsoft.Win32;

namespace GamepadDesk {
    internal static class Startup {
        const string Path="Software\\Microsoft\\Windows\\CurrentVersion\\Run", Name="GamepadDesk";
        internal static bool Enabled() {
            using (RegistryKey key=Registry.CurrentUser.OpenSubKey(Path,false)) return key!=null && key.GetValue(Name)!=null;
        }
        internal static void Set(bool enabled,string executable) {
            using (RegistryKey key=Registry.CurrentUser.CreateSubKey(Path)) {
                if (enabled) key.SetValue(Name,"\""+executable+"\" --tray",RegistryValueKind.String);
                else key.DeleteValue(Name,false);
            }
        }
    }
}
