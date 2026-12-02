using PluginLibrary.Sdk;
using System.Runtime.InteropServices;

namespace StandardPlugins.Commands;

public sealed class SystemInfoCommand : IJarvisCommand
{
    public string Name => "info_sistema";

    public string Description =>
        "Informa dados do computador: sistema operacional, nome da máquina, número de processadores, " +
        "memória usada pelo Jarvis e há quanto tempo o computador está ligado. " +
        "Use quando o usuário perguntar sobre o PC, o sistema ou o tempo ligado.";

    public bool RequiresConfirmation => false; // somente leitura

    public Task<string> ExecuteAsync(CommandContext context, CancellationToken ct)
    {
        var on = TimeSpan.FromMilliseconds(Environment.TickCount64);
        var gc = GC.GetGCMemoryInfo();
        var text = $"{RuntimeInformation.OSDescription}, máquina {Environment.MachineName}, " +
            $"{Environment.ProcessorCount} processadores lógicos, " +
            $"{gc.TotalAvailableMemoryBytes / 1024d / 1024 / 1024:0.#} GB de RAM, " +
            $"ligado há {Format(on)}.";

        return Task.FromResult(text);
    }

    private static string Format(TimeSpan t) =>
        t.TotalDays >= 1 ? $"{(int)t.TotalDays} dias e {t.Hours} horas"
        : t.TotalHours >= 1 ? $"{(int)t.TotalHours} horas e {t.Minutes} minutos"
        : $"{t.Minutes} minutos";
}
