using PluginLibrary.Sdk;
using System.Net.NetworkInformation;
using System.Net.Sockets;

namespace StandardPlugins.Commands;

public sealed class NetworkCommand : IJarvisCommand
{
    public string Name => "info_rede";
    public string Description =>
        "Informa se o computador está conectado à rede e quais são os endereços IP locais. " +
        "Use quando o usuário perguntar sobre internet, conexão, rede ou IP.";

    public bool RequiresConfirmation => false; // somente leitura

    public Task<string> ExecuteAsync(CommandContext context, CancellationToken ct)
    {
        if (!NetworkInterface.GetIsNetworkAvailable())
            return Task.FromResult("O computador não está conectado à rede.");

        var ips = NetworkInterface.GetAllNetworkInterfaces()
            .Where(n => n.OperationalStatus == OperationalStatus.Up &&
                        n.NetworkInterfaceType is not (NetworkInterfaceType.Loopback or NetworkInterfaceType.Tunnel))
            .SelectMany(n => n.GetIPProperties().UnicastAddresses
                .Where(a => a.Address.AddressFamily == AddressFamily.InterNetwork)
                .Select(a => $"{n.Name}: {a.Address}"))
            .ToList();

        return Task.FromResult(ips.Count == 0
            ? "Há uma interface ativa, mas sem endereço IPv4."
            : "Conectado. " + string.Join("; ", ips));
    }
}
