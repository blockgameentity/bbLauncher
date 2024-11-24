// ReSharper disable MemberHidesStaticFromOuterClass
namespace Launcher;

public abstract class Constants
{
    public abstract class Paths
    {
        public static readonly string Main = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "bbLauncher");
        public static readonly string ConfigFile = Path.Combine(Main, "launcher.toml");
        public static readonly string Chiaki = Path.Combine(Main, "chiaki");
        public static readonly string NodeJs = Path.Combine(Main, "nodejs");
    }
    
    /// <summary>
    /// <para>PlayStation title identifiers are characterized by four letters and five numbers</para>
    /// 
    /// <para>The four letters are usually CUSA, but in some parts of Asia it can also be:</para>
    /// PCJS (The PC probably means Physical and the J is probably Japan), PCKS (the K is probably Korea), PCAS (the A is probably Asia)
    /// <para></para>
    /// CUSA03173 is the Bloodborne GOTY Disc identifier, the normal Bloodborne Disc identifier is different
    /// </summary>
    public const string BloodborneTitleId = "CUSA03173";
    
    public abstract class NodeJs
    {
        /// <summary>
        /// Url 0 is the URL to the NodeJS download page
        /// Url 1 is the xPath to get the download for Windows 64-bit
        /// Url 2 is the direct URL to download NodeJS for Windows 64-bit, the v0 gets replaced with the version found by Url 1
        /// </summary>
        public static readonly string[] Url = {
            "https://nodejs.org/en/download/",
            "/html/body/main/div/article/section[1]/p[1]/strong",
            "https://nodejs.org/dist/v0/node-v0-win-x64.zip"
        };   
    }

    public abstract class Chiaki
    {
        /// <summary>
        /// This is a hardcoded URL because the latest release was 2 years ago and no updates from "maintenance mode".
        /// </summary>
        public const string Url =
            "https://git.sr.ht/~thestr4ng3r/chiaki/refs/download/v2.1.1/Chiaki-v2.1.1-Windows-x86_64.zip";
    }
}