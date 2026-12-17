using System.IO;

namespace Grimorio.Core.Services.Settings;

/// <summary>Leva os dados do app antigo (D365SupportAssistant, até a 1.9) para a pasta nova.</summary>
public static class DataMigration
{
    public static bool IsNeeded(string? oldDir, string newDir) =>
        oldDir is not null && Directory.Exists(oldDir) && !Directory.Exists(newDir);

    /// <summary>
    /// Copia tudo menos os logs e mantém os originais. Usa uma pasta provisória e só a renomeia
    /// no fim: uma cópia interrompida nunca passa por completa, e recomeça na próxima abertura.
    /// </summary>
    public static void Copy(string oldDir, string newDir)
    {
        var partial = newDir + ".copiando";
        if (Directory.Exists(partial)) Directory.Delete(partial, recursive: true);

        foreach (var file in Directory.EnumerateFiles(oldDir, "*", SearchOption.AllDirectories))
        {
            var relative = Path.GetRelativePath(oldDir, file);
            if (relative.StartsWith("logs" + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase)) continue;
            var target = Path.Combine(partial, relative);
            Directory.CreateDirectory(Path.GetDirectoryName(target)!);
            File.Copy(file, target);
        }
        Directory.CreateDirectory(partial); // pasta antiga vazia
        Directory.Move(partial, newDir);
    }
}
