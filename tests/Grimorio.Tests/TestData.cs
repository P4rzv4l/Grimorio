using System.Runtime.CompilerServices;

namespace Grimorio.Tests;

internal static class TestData
{
    /// <summary>Testes nunca tocam na pasta real. Criá-la também impediria a migração do app antigo.</summary>
    [ModuleInitializer]
    internal static void UseTemporaryFolder() => Environment.SetEnvironmentVariable(
        "GRIMORIO_DADOS", Path.Combine(Path.GetTempPath(), "grimorio-tests-dados"));
}
