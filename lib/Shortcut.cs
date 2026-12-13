using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;

// Use the Unicode Shell Link interface even on Windows with a non-Chinese ANSI code page.
public static class AntigravityShortcut
{
    [ComImport, Guid("00021401-0000-0000-C000-000000000046")]
    private class ShellLink { }

    // COM methods must remain in vtable order, including unused slots.
    [ComImport, Guid("000214F9-0000-0000-C000-000000000046"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    private interface IShellLinkW
    {
        void GetPath(IntPtr path, int length, IntPtr data, uint flags);
        void GetIDList(out IntPtr pidl);
        void SetIDList(IntPtr pidl);
        void GetDescription(IntPtr buffer, int length);
        void SetDescription([MarshalAs(UnmanagedType.LPWStr)] string text);
        void GetWorkingDirectory(IntPtr buffer, int length);
        void SetWorkingDirectory([MarshalAs(UnmanagedType.LPWStr)] string directory);
        void GetArguments(IntPtr buffer, int length);
        void SetArguments([MarshalAs(UnmanagedType.LPWStr)] string args);
        void GetHotkey(out ushort key);
        void SetHotkey(ushort key);
        void GetShowCmd(out int command);
        void SetShowCmd(int command);
        void GetIconLocation(IntPtr buffer, int length, out int index);
        void SetIconLocation([MarshalAs(UnmanagedType.LPWStr)] string path, int index);
        void SetRelativePath([MarshalAs(UnmanagedType.LPWStr)] string path, uint reserved);
        void Resolve(IntPtr window, uint flags);
        void SetPath([MarshalAs(UnmanagedType.LPWStr)] string path);
    }

    public static void Create(string destination, string target, string icon)
    {
        var link = (IShellLinkW)new ShellLink();
        // File.Move refuses to replace another shortcut created while this one was being saved.
        string temp = Path.Combine(Path.GetDirectoryName(destination), Guid.NewGuid().ToString("N") + ".lnk");
        try
        {
            link.SetPath(target);
            link.SetWorkingDirectory(Path.GetDirectoryName(target));
            link.SetShowCmd(7); // SW_SHOWMINNOACTIVE
            if (File.Exists(icon)) link.SetIconLocation(icon, 0);
            ((IPersistFile)link).Save(temp, true);
            File.Move(temp, destination);
        }
        finally
        {
            Marshal.ReleaseComObject(link);
            if (File.Exists(temp)) File.Delete(temp);
        }
    }
}
