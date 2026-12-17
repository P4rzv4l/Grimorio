using System.IO;

namespace Grimorio.Core.Services.Settings;

/// <summary>
/// Caminhos de dados do usuário, em %LOCALAPPDATA%\GrimorioDados.
/// Não use %LOCALAPPDATA%\Grimorio: é a pasta de instalação, que o Velopack apaga ao desinstalar.
/// O build Debug usa uma pasta própria, para o desenvolvimento não mexer nos dados reais.
/// </summary>
public static class AppPaths
{
    private static readonly string Local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);

    /// <summary>Variável GRIMORIO_DADOS: usa outra pasta (testes e app portátil).</summary>
    private static readonly string? Override = Environment.GetEnvironmentVariable("GRIMORIO_DADOS");

#if DEBUG
    private const string Folder = "GrimorioDados-Dev";
    private const bool Debug = true;
#else
    private const string Folder = "GrimorioDados";
    private const bool Debug = false;
#endif

    public static string DataDir { get; } = string.IsNullOrWhiteSpace(Override) ? Path.Combine(Local, Folder) : Override;

    /// <summary>Pasta do app até a 1.9, quando se chamava D365SupportAssistant. Null = não migrar.</summary>
    public static string? OldDataDir { get; } =
        Debug || !string.IsNullOrWhiteSpace(Override) ? null : Path.Combine(Local, "D365SupportAssistant");

    /// <summary>Configurações do usuário (sobrepõe o appsettings.json da instalação).</summary>
    public static string UserSettingsFile => Path.Combine(DataDir, "appsettings.user.json");

    /// <summary>Cache MSAL do monitor de chamados (cifrado com DPAPI).</summary>
    public static string TokenCacheFile => Path.Combine(DataDir, "msal_tokens.bin");

    /// <summary>Cache MSAL das ferramentas (ambientes de clientes, cifrado com DPAPI).</summary>
    public static string ExternalTokenCacheFile => Path.Combine(DataDir, "msal_tokens_external.bin");

    /// <summary>Cache MSAL da conta que envia mensagens no Teams (cifrado com DPAPI).</summary>
    public static string TeamsTokenCacheFile => Path.Combine(DataDir, "msal_tokens_teams.bin");

    /// <summary>Cache antigo em texto puro, apagado na inicialização.</summary>
    public static string LegacyTokenCacheFile => Path.Combine(DataDir, ".token_cache.json");
}
