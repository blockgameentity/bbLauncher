using System.Net;
using System.Net.Sockets;

namespace Launcher;

public static class Config
{
    /// <summary>
    ///  Finds the computer's local IP address
    /// </summary>
    // https://stackoverflow.com/a/27376368
    private static string? FindMainNetworkInterface()
    {
        using var socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, 0);
        // "So, this method will give the local address that would be used to connect to the specified remote host.
        // There is no real connection established, hence the specified remote ip can be unreachable."
        socket.Connect("8.8.8.8", 65530);
        return (socket.LocalEndPoint as IPEndPoint)?.Address.ToString();
    }

    private static string Failed(string nameOfAddress)
    {
        failed:
        Console.WriteLine($"Failed to automatically get {nameOfAddress}, type it in manually:");
        var input = Console.ReadLine();

        if (input is not null) return input;
        Console.WriteLine("Null input, try again");
        Thread.Sleep(2000);
        goto failed;

    }

    private static string Failsafe(string? address, string nameOfAddress)
    {
        string final;

        try
        {
            final = address!;
        }
        catch
        {
            final = Failed(nameOfAddress);
        }

        if (address is null)
            final = Failed(nameOfAddress);

        return final;
    }
    
    public static void Exists()
    {
        if (File.Exists(Constants.Paths.ConfigFile)) return;
        var config = $"""
            [chiaki]
            nickname = "{Failsafe(Chiaki.GetNickname(), "PS4 nickname")}"
            ip = "{Failsafe(Chiaki.GetIpAddress(), "IP address of PS4")}"
            
            [ps4-waker]
            bind = "{FindMainNetworkInterface()}"
            game_title_id = "{Constants.BloodborneTitleId}"
            """;
            
        File.WriteAllText(Constants.Paths.ConfigFile, config);
    }
}