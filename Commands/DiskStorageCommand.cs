using PluginLibrary.Sdk;
using System.Text;

namespace StandardPlugins.Commands;

public sealed class DiskStorageCommand : IJarvisCommand
{
    public string Name => "espaco_em_disco";
    public string Description =>
        "Informa o espaço livre e o total dos discos do computador. " +
        "Use quando o usuário perguntar quanto espaço livre ou disponível há nos discos, HD ou SSD.";

    public bool RequiresConfirmation => false; // somente leitura

    public IReadOnlyList<CommandParameter> Parameters =>
    [
        new("unidade", "Letra da unidade, ex.: C. Deixe vazio para listar todas.", Required: false)
    ];

    public Task<string> ExecuteAsync(CommandContext context, CancellationToken ct)
    {
        var filter = context.Arg("unidade").Trim().TrimEnd(':', '\\', '/');

        var drives = DriveInfo.GetDrives()
            .Where(d => d.DriveType == DriveType.Fixed || d.DriveType == DriveType.Removable)
            .Where(d => d.IsReady)
            .Where(d => filter.Length == 0 || d.Name.StartsWith(filter, StringComparison.OrdinalIgnoreCase))
            .ToList();

        if (drives.Count == 0)
            return Task.FromResult(filter.Length == 0
                ? "Não encontrei nenhum disco disponível."
                : $"Não encontrei a unidade {filter.ToUpperInvariant()}.");

        var sb = new StringBuilder();
        foreach (var d in drives)
        {
            ct.ThrowIfCancellationRequested();
            var free = Format(d.AvailableFreeSpace);
            var total = Format(d.TotalSize);
            sb.AppendLine($"{d.Name.TrimEnd('\\')} {free} livres de {total}");
        }

        return Task.FromResult(sb.ToString().TrimEnd());
    }

    private static string Format(long bytes)
    {
        const double gb = 1024d * 1024 * 1024;
        return bytes >= gb * 1024
            ? $"{bytes / (gb * 1024):0.##} TB"
            : $"{bytes / gb:0.#} GB";
    }
}
