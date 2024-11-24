using System.Runtime.InteropServices;
// ReSharper disable FieldCanBeMadeReadOnly.Global
// ReSharper disable MemberCanBePrivate.Global
// ReSharper disable InconsistentNaming

namespace Launcher;

internal static class Native
{
    private const int PHYSICAL_MONITOR_DESCRIPTION_SIZE = 128;

    [DllImport("User32.dll")]
    internal static extern nint MonitorFromWindow(nint hwnd, MONITOR_DEFAULTTO dwFlags);

    [DllImport("Dxva2.dll")]
    internal static extern bool GetNumberOfPhysicalMonitorsFromHMONITOR(nint hMonitor, out uint pdwNumberOfPhysicalMonitors);

    [DllImport("Dxva2.dll")]
    internal static extern bool GetPhysicalMonitorsFromHMONITOR(nint hMonitor, uint dwPhysicalMonitorArraySize, ref PHYSICAL_MONITOR physicalMonitorArray);

    [DllImport("Dxva2.dll")]
    internal static extern bool DestroyPhysicalMonitors(uint dwPhysicalMonitorArraySize, ref PHYSICAL_MONITOR physicalMonitorArray);

    [DllImport("Dxva2.dll")]
    internal static extern bool SetVCPFeature(nint hMonitor, byte bVCPCode, int dwNewValue);

    [StructLayout(LayoutKind.Sequential)]
    internal struct PHYSICAL_MONITOR
    {
        public nint hPhysicalMonitor;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = PHYSICAL_MONITOR_DESCRIPTION_SIZE)]
        public string szPhysicalMonitorDescription;
    }

    internal enum MONITOR_DEFAULTTO
    {
        NULL = 0x00000000,
        PRIMARY = 0x00000001,
        NEAREST = 0x00000002,
    }
    
    internal delegate nint LowLevelKeyboardProc(int nCode, nint wParam, nint lParam);
}