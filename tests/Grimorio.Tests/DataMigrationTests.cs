using Grimorio.Core.Services;
using Grimorio.Core.Services.Settings;

namespace Grimorio.Tests;

public class DataMigrationTests
{
    [Fact]
    public void Copia_tudo_menos_logs_e_mantem_os_originais()
    {
        using var db = new TestDb();
        var (old, dest) = (Path.Combine(db.Dir, "antigo"), Path.Combine(db.Dir, "novo"));
        Directory.CreateDirectory(Path.Combine(old, "data"));
        Directory.CreateDirectory(Path.Combine(old, "logs"));
        File.WriteAllText(Path.Combine(old, "vault.db"), "cofre");
        File.WriteAllText(Path.Combine(old, "data", "support_assistant.db"), "banco");
        File.WriteAllText(Path.Combine(old, "logs", "d365_1.log"), "log");

        Assert.True(DataMigration.IsNeeded(old, dest));
        DataMigration.Copy(old, dest);

        Assert.Equal("cofre", File.ReadAllText(Path.Combine(dest, "vault.db")));
        Assert.Equal("banco", File.ReadAllText(Path.Combine(dest, "data", "support_assistant.db")));
        Assert.False(Directory.Exists(Path.Combine(dest, "logs")));
        Assert.True(File.Exists(Path.Combine(old, "vault.db")));
        Assert.False(DataMigration.IsNeeded(old, dest)); // nunca sobrescreve os dados novos
    }

    [Fact]
    public void Copia_interrompida_recomeca()
    {
        using var db = new TestDb();
        var (old, dest) = (Path.Combine(db.Dir, "antigo"), Path.Combine(db.Dir, "novo"));
        Directory.CreateDirectory(old);
        File.WriteAllText(Path.Combine(old, "vault.db"), "cofre");
        using (File.Open(Path.Combine(old, "vault.db"), FileMode.Open, FileAccess.ReadWrite, FileShare.None))
            Assert.ThrowsAny<IOException>(() => DataMigration.Copy(old, dest));

        Assert.True(DataMigration.IsNeeded(old, dest));
        DataMigration.Copy(old, dest);
        Assert.Equal("cofre", File.ReadAllText(Path.Combine(dest, "vault.db")));
    }

    [Fact]
    public void Cofre_copiado_abre_com_a_mesma_senha_mestre()
    {
        using var db = new TestDb();
        var (old, dest) = (Path.Combine(db.Dir, "antigo"), Path.Combine(db.Dir, "novo"));
        Directory.CreateDirectory(old);
        new VaultService(Path.Combine(old, "vault.db")).SetupMaster("senha-de-teste");
        Microsoft.Data.Sqlite.SqliteConnection.ClearAllPools();

        DataMigration.Copy(old, dest);

        var vault = new VaultService(Path.Combine(dest, "vault.db"));
        vault.Unlock("senha-de-teste"); // lança se a senha não servir
        Assert.True(vault.IsUnlocked);
    }

    [Fact]
    public void Sem_app_antigo_nao_ha_o_que_migrar()
    {
        using var db = new TestDb();
        Assert.False(DataMigration.IsNeeded(null, Path.Combine(db.Dir, "novo")));
        Assert.False(DataMigration.IsNeeded(Path.Combine(db.Dir, "nao-existe"), Path.Combine(db.Dir, "novo")));
    }
}
