using Grimorio.Core.Models.Vault;
using Grimorio.Core.Services;
using Microsoft.Data.Sqlite;

namespace Grimorio.Tests;

public class VaultChangeMasterTests
{
    private const string Antiga = "senha-forte-123";
    private const string Nova = "outra-senha-456";

    private static (VaultService Vault, int Client) CofreCheio(string path)
    {
        var vault = new VaultService(path);
        vault.SetupMaster(Antiga);
        var client = vault.AddClient("Cliente A");
        vault.AddCredential(client, "Admin", "user", "P@ss!", "extra");
        vault.AddCredential(client, "Sem senha"); // campos vazios continuam vazios
        vault.AddLink(client, "DEV", "https://dev.crm.dynamics.com", "link-user", "link-pass");
        vault.SaveSnippet(new VaultSnippet { ClientId = client, Title = "Contas", Content = "<fetch/>" });
        vault.SaveConnection(new VaultConnection { ClientId = client, Name = "App", Url = "https://dev.crm.dynamics.com", Username = "conn-user", Secret = "s3gr3d0" });
        return (vault, client);
    }

    private static void ConfereTudo(VaultService vault, int client)
    {
        var creds = vault.GetCredentials(client);
        Assert.Equal(("user", "P@ss!", "extra"), (creds[0].Username, creds[0].Password, creds[0].Extra));
        Assert.Equal(("", "", ""), (creds[1].Username, creds[1].Password, creds[1].Extra));
        var link = Assert.Single(vault.GetLinks(client));
        Assert.Equal(("link-user", "link-pass"), (link.Username, link.Password));
        Assert.Equal("<fetch/>", Assert.Single(vault.GetSnippets(client)).Content);
        var conn = Assert.Single(vault.GetConnections(client));
        Assert.Equal(("conn-user", "s3gr3d0"), (conn.Username, conn.Secret));
    }

    [Fact]
    public void Trocar_a_senha_mantem_todos_os_segredos_e_invalida_a_antiga()
    {
        using var db = new TestDb();
        var path = Path.Combine(db.Dir, "vault.db");
        var (vault, client) = CofreCheio(path);

        vault.ChangeMaster(Antiga, Nova);
        ConfereTudo(vault, client); // continua aberto
        vault.Dispose();

        using var reaberto = new VaultService(path);
        Assert.Throws<WrongPasswordException>(() => reaberto.Unlock(Antiga));
        reaberto.Unlock(Nova);
        ConfereTudo(reaberto, client);
    }

    [Fact]
    public void Troca_recusada_nao_altera_o_cofre()
    {
        using var db = new TestDb();
        var (vault, client) = CofreCheio(Path.Combine(db.Dir, "vault.db"));

        Assert.Throws<WrongPasswordException>(() => vault.ChangeMaster("errada-123", Nova));
        Assert.Throws<ArgumentException>(() => vault.ChangeMaster(Antiga, "1234"));
        Assert.Throws<ArgumentException>(() => vault.ChangeMaster(Antiga, Antiga));
        vault.Lock();
        Assert.Throws<VaultLockedException>(() => vault.ChangeMaster(Antiga, Nova));

        vault.Unlock(Antiga);
        ConfereTudo(vault, client);
        vault.Dispose();
    }

    [Fact]
    public void Registro_ilegivel_cancela_a_troca_inteira()
    {
        using var db = new TestDb();
        var path = Path.Combine(db.Dir, "vault.db");
        var (vault, client) = CofreCheio(path);
        // Último item lido: os anteriores já foram regravados quando a falha acontece.
        var ruim = vault.SaveConnection(new VaultConnection { ClientId = client, Name = "Ruim", Secret = "x" });
        using (var conn = new SqliteConnection($"Data Source={path}"))
        {
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = $"UPDATE vault_connections SET secret='AAAA' WHERE id={ruim}";
            cmd.ExecuteNonQuery();
        }

        var ex = Assert.Throws<InvalidOperationException>(() => vault.ChangeMaster(Antiga, Nova));
        Assert.Contains("Ruim", ex.Message);

        vault.DeleteConnection(ruim);
        vault.Lock();
        vault.Unlock(Antiga);
        ConfereTudo(vault, client);
        vault.Dispose();
    }

    [Fact]
    public void Outra_janela_com_a_chave_antiga_e_bloqueada()
    {
        using var db = new TestDb();
        var path = Path.Combine(db.Dir, "vault.db");
        var (vault, client) = CofreCheio(path);
        using var outra = new VaultService(path);
        outra.Unlock(Antiga);

        vault.ChangeMaster(Antiga, Nova);

        Assert.Null(outra.FindConnectionByUrl("https://dev.crm.dynamics.com"));
        Assert.Throws<VaultLockedException>(() => outra.AddCredential(client, "Nova", "u", "p"));
        Assert.False(outra.IsUnlocked);
        outra.Unlock(Nova);
        ConfereTudo(outra, client);
        vault.Dispose();
    }
}
