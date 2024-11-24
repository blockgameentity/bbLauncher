using System.Diagnostics;
using System.IO.Compression;
using Microsoft.Win32;

namespace Launcher;

public static class Chiaki
{
    /// <summary>
    /// The setup process
    /// </summary>
    /// <param name="dir">Subdirectory to install Chiaki to, Chiaki will be installed in the directory: "chiaki"</param>
    /// <param name="fileName">File to check for e.g. chiaki.exe</param>
    /// <param name="fileNameZip">Filename for the temporarily downloaded zip file which will be extracted and then deleted</param>
    /// <param name="url">Direct URL to the zip file</param>
    public static async Task ExistsEx(string dir, string fileName, string fileNameZip, string url)
    {
        if (File.Exists(Path.Combine(dir, fileName)))
            return;

        // why so much just to download a file? the old WebClient was better imo
        var client = new HttpClient();
        var stream = await client.GetStreamAsync(url);
        var fileStream = new FileStream(fileNameZip, FileMode.CreateNew);

        stream.CopyToAsync(fileStream).Wait();
        
        client.Dispose();
        await stream.DisposeAsync();
        await fileStream.DisposeAsync();

        if (dir != Constants.Paths.NodeJs)
            if (!Directory.Exists(Constants.Paths.Chiaki))
                Directory.CreateDirectory(Constants.Paths.Chiaki);

        ZipFile.ExtractToDirectory(fileNameZip, dir == Constants.Paths.NodeJs ? Constants.Paths.Main : Constants.Paths.Chiaki);
        File.Delete(fileNameZip);
    }
    
    /// <summary>
    /// Calls to the real Exists task with valid parameters.
    /// </summary>
    public static async Task Exists()
    {
        const string dir = "chiaki";
        await ExistsEx(Constants.Paths.Chiaki, dir + ".exe", dir + ".zip", Constants.Chiaki.Url);
    }
    
    /// <summary>
    /// Since Chiaki v2.1.1, Chiaki's audio on Windows is very choppy.
    ///
    /// A workaround is to delete the qtaudio_windows.dll file.
    /// </summary>
    public static void FixAudio()
    {
        var qtAudio = Path.Combine(Constants.Paths.Main, "chiaki", "audio", "qtaudio_windows.dll");
        
        if (File.Exists(qtAudio))
            File.Delete(qtAudio);
    }

    /// <summary>
    /// Streams to the provided PlayStation 4 console
    /// </summary>
    /// <param name="nickname">Nickname of the PlayStation 4 console e.g. PS4-501</param>
    /// <param name="ip">(Of course, local) IP address of the PlayStation 4 console</param>
    public static void Stream(string nickname, string ip) =>
        Process.Start(Path.Combine(Constants.Paths.Main, "chiaki", "chiaki.exe"), $"stream {nickname} {ip}");

    private static string? GetRegistryKeyValue(string hostsName, string keyName)
    {
        using var registry = Registry.CurrentUser.OpenSubKey(@$"Software\Chiaki\Chiaki\{hostsName}");

        if (!int.TryParse(registry?.GetValue("size")?.ToString(), out var size))
            return null;

        return size is 1 ? registry.OpenSubKey("1")?.GetValue(keyName)?.ToString() : null;
    }
    
    /// <summary>
    /// Gets the local IP address of the PlayStation 4 console manually registered, provided that only one is registered
    /// </summary>
    public static string? GetIpAddress() => GetRegistryKeyValue("manual_hosts", "host");

    /// <summary>
    /// Gets the nickname of the PlayStation 4 console registered, provided that only one is registered
    /// </summary>
    public static string? GetNickname() => GetRegistryKeyValue("registered_hosts", "server_nickname");
}