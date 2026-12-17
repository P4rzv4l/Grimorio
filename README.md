# Grimório

Ferramentas de desktop para quem trabalha com Dynamics 365, Dataverse e Power Platform no Windows.

- **Análise e ferramentas:** dependências, metadados, FetchXML, soluções, web resources, Ribbon Studio, SLA, acessos de usuários
- **Dados:** importação, edição em massa, comparação e conversão de arquivos
- **Produtividade:** cofre de credenciais, tarefas e notas
- **Suporte (opcional):** monitoramento de chamados, com alertas e análise por IA

## Instalar

Baixe `Grimorio-win-Setup.exe` na página de [Releases](https://github.com/P4rzv4l/Grimorio/releases).
Requer Windows 10 (1809) ou mais novo, 64 bits. O app se atualiza sozinho.

As versões ainda não são assinadas, então o Windows pode avisar sobre editor desconhecido. Veja [assinatura](docs/assinatura.md).

Quem usava o D365SupportAssistant: na primeira abertura, o Cofre e as configurações são copiados. Os originais não são apagados.

## Seus dados

Ficam em `%LOCALAPPDATA%\GrimorioDados`. O app não tem telemetria. Ele se conecta ao GitHub para procurar atualizações e aos serviços que você configurar: Dataverse, Teams e IA. Detalhes na [política de privacidade](docs/privacidade.md).

Senhas do Cofre usam AES-256-GCM com a sua senha mestre, **que não pode ser recuperada**. Chaves de IA e logins usam a proteção do Windows (DPAPI). Notas, históricos e logs não são cifrados.

## Desenvolver

Precisa do SDK do .NET 10.

```powershell
dotnet run --project src/Grimorio
```
```powershell
dotnet test Grimorio.sln
```

O build Debug usa a pasta `GrimorioDados-Dev`, separada dos seus dados reais.

| Pasta | Conteúdo |
|---|---|
| `src/Grimorio` | O app (WPF): `App` tem telas e ViewModels; `Core`, modelos e serviços |
| `tests/Grimorio.Tests` | Testes (xUnit) |
| `tools/Publicar` | Gera `Publicar.exe`, que testa e cria a tag de versão |

Para gerar o `Publicar.exe` na raiz:

```powershell
dotnet publish tools/Publicar -c Release -o .
```

## Code signing policy

Releases are **not signed yet**. We plan to apply for free code signing by [SignPath.io](https://about.signpath.io), with a certificate by [SignPath Foundation](https://signpath.org). This section will be updated if the project is accepted.

- **Builds:** every release is built from this repository by [GitHub Actions](.github/workflows/publish.yml).
- **Committer, reviewer and approver:** [P4rzv4l](https://github.com/P4rzv4l). Outside contributions are reviewed before merging, and each signing request will need manual approval.
- **Privacy:** see the [privacy policy](docs/privacidade.md#english).

## Licença

[MIT](LICENSE)
