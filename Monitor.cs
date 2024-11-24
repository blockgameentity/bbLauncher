namespace Launcher;

public static class Monitor
{
    /// <summary>
    /// Uses VCP to change the input source of the primary monitor to HDMI.
    /// </summary>
    public static void SwitchInputSourceToHdmi()
    {
        var monitor = Native.MonitorFromWindow(nint.Zero, Native.MONITOR_DEFAULTTO.PRIMARY);
        var pMonitor = new Native.PHYSICAL_MONITOR();

        Native.GetNumberOfPhysicalMonitorsFromHMONITOR(monitor, out var monitorCount);
        Native.GetPhysicalMonitorsFromHMONITOR(monitor, monitorCount, ref pMonitor);

        // 0x60 is the VCP code for switching input source
        // 0x11 is HDMI
        // 0x0F is DP
        Native.SetVCPFeature(pMonitor.hPhysicalMonitor, 0x60, 0x11);
        Native.DestroyPhysicalMonitors(monitorCount, ref pMonitor);
    }
}