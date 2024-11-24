using Launcher;
using Tomlyn;
using Tomlyn.Model;
using Monitor = Launcher.Monitor;

if (!Directory.Exists(Constants.Paths.Main))
    Directory.CreateDirectory(Constants.Paths.Main);

await Chiaki.Exists();
await NodeJs.Exists();
Config.Exists();

Chiaki.FixAudio();

var model = Toml.ToModel(File.ReadAllText(Constants.Paths.ConfigFile));

await NodeJs.Wake(model);
await NodeJs.OpenBloodborne(model);

Chiaki.Stream(((TomlTable)model["chiaki"])["nickname"].ToString()!, ((TomlTable)model["chiaki"])["ip"].ToString()!);

Monitor.SwitchInputSourceToHdmi();