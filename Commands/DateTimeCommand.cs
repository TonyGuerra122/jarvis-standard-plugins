using PluginLibrary.Sdk;
using System.Globalization;

namespace StandardPlugins.Commands;

public sealed class DateTimeCommand : IJarvisCommand
{
    public string Name => "data_hora";
    public string Description =>
        "Informa a data e a hora atuais do computador, com o dia da semana. " +
        "Use quando o usuário perguntar que horas são, que dia é hoje ou a data.";
    public bool RequiresConfirmation => false;

    public Task<string> ExecuteAsync(CommandContext context, CancellationToken ct)
    {
        var now = DateTime.Now;
        var pt = CultureInfo.GetCultureInfo("pt-BR");

        return Task.FromResult(now.ToString("dddd, dd 'de' MMMM 'de' yyyy, HH:mm", pt));
    }
}
