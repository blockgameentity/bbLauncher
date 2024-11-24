using System.Diagnostics;
using HtmlAgilityPack;
using Tomlyn.Model;

namespace Launcher;

public static class NodeJs
{
    public static async Task Exists()
    {
        if (!File.Exists(Path.Combine(Constants.Paths.NodeJs, "node.exe")))
        {
            const string fileName = "nodejs";
            var doc = new HtmlDocument();
            var client = new HttpClient();
        
            doc.LoadHtml(await client.GetStringAsync(Constants.NodeJs.Url[0]));
        
            client.Dispose();

            await Chiaki.ExistsEx(Constants.Paths.NodeJs, fileName.Replace("js", ".exe"), fileName + "zip",
                Constants.NodeJs.Url[2].Replace("0", doc.DocumentNode.SelectSingleNode(Constants.NodeJs.Url[1]).InnerHtml));
            
            foreach (var directory in new DirectoryInfo(Constants.Paths.Main).EnumerateDirectories())
                if (directory.Name.StartsWith("node-v") && directory.Name.EndsWith("-win-x64"))
                    directory.MoveTo(Constants.Paths.NodeJs);
        
            await Process.Start(Path.Combine(Constants.Paths.NodeJs, "npm.cmd"), "install -g ps4-waker").WaitForExitAsync();
        }
    }
    
    /// <summary>
    /// Uses ps4-waker to send a wakeup packet to the configured PlayStation 4 console.
    /// </summary>
    /// <param name="config">The TomlTable for the config file</param>
    public static async Task Wake(TomlTable config) =>
        await Process.Start(Path.Combine(Constants.Paths.NodeJs, "ps4-waker.cmd"),
            $"--bind {((TomlTable)config["ps4-waker"])["bind"]}").WaitForExitAsync();

    /// <summary>
    /// Starts the configured title ID on the configured PlayStation 4 console.
    /// </summary>
    /// <param name="config">The TomlTable for the config file</param>
    public static async Task OpenBloodborne(TomlTable config) =>
        await Process.Start(Path.Combine(Constants.Paths.NodeJs, "ps4-waker.cmd"),
            $"--bind {((TomlTable)config["ps4-waker"])["bind"]} start {((TomlTable)config["ps4-waker"])["game_title_id"]}").WaitForExitAsync();
}