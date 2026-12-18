using Grimorio.Core.Services.Tools;
using System.Net;
using System.Net.Http;
using System.Text;

namespace Grimorio.Tests;

public class UserBulkServiceTests
{
    private const string Env = "https://org.crm.dynamics.com";

    /// <summary>O usuário tem as roles A, B e Velha; na BU nova a B recusa a gravação.</summary>
    private sealed class MoveHandler(Guid roleBNova) : HttpMessageHandler
    {
        public List<string> Posts { get; } = [];

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            var url = request.RequestUri!.ToString();
            HttpResponseMessage Json(HttpStatusCode s, string body) => new(s) { Content = new StringContent(body, Encoding.UTF8, "application/json") };
            if (request.Method == HttpMethod.Get)
                return Task.FromResult(Json(HttpStatusCode.OK,
                    """{"value":[{"roleid":"00000000-0000-0000-0000-0000000000a1","name":"A"},{"roleid":"00000000-0000-0000-0000-0000000000b1","name":"B"},{"roleid":"00000000-0000-0000-0000-0000000000c1","name":"Velha"}]}"""));
            if (request.Method == HttpMethod.Patch) return Task.FromResult(new HttpResponseMessage(HttpStatusCode.NoContent));
            var body = request.Content!.ReadAsStringAsync(ct).Result;
            Posts.Add(body);
            return Task.FromResult(body.Contains(roleBNova.ToString())
                ? Json(HttpStatusCode.BadRequest, """{"error":{"message":"recusado"}}""")
                : new HttpResponseMessage(HttpStatusCode.NoContent));
        }
    }

    [Fact]
    public async Task Mudar_de_BU_reaplica_as_outras_roles_quando_uma_falha()
    {
        var (antiga, nova) = (Guid.NewGuid(), Guid.NewGuid());
        var (aNova, bNova) = (Guid.NewGuid(), Guid.NewGuid());
        NamedItem[] roles = [new(aNova, "A", nova), new(bNova, "B", nova)]; // "Velha" não existe na BU nova
        var handler = new MoveHandler(bNova);
        var svc = new UserBulkService(new HttpClient(handler), new FakeAuth());
        var user = new BulkUser(Guid.NewGuid(), "Ana", "ana@x.com", antiga, "Antiga", false);

        var missing = await svc.MoveToBusinessUnitAsync(Env, user, nova, roles);

        Assert.Equal(2, handler.Posts.Count); // tentou A e B, mesmo com B falhando
        Assert.Contains(handler.Posts, p => p.Contains(aNova.ToString()));
        Assert.Equal(2, missing.Count);
        Assert.Contains(missing, m => m.StartsWith("B (erro:"));
        Assert.Contains("Velha (não existe na BU nova)", missing);
    }
}
