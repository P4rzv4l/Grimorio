# Assinatura digital

As versões **ainda não são assinadas**. O Windows pode mostrar "Editor desconhecido" ao instalar.

O fluxo `.github/workflows/publish.yml` já tem as etapas de assinatura pela
[SignPath Foundation](https://signpath.org), gratuita para código aberto. Elas ficam desligadas
até a configuração abaixo existir e ainda não foram executadas com uma conta real.

Nenhum certificado ou senha entra neste repositório: a chave privada fica na SignPath.

## Ligar

1. Peça a adesão em [signpath.org](https://signpath.org). Confira antes as [condições](https://signpath.org/terms),
   que incluem autenticação em dois fatores no GitHub e na SignPath.
2. Depois da aprovação, crie na SignPath duas configurações de artefato:
   - `app`: um zip com `Grimorio.exe` e `Grimorio.dll`
   - `instalador`: um zip com `Grimorio-win-Setup.exe`
3. No GitHub, em **Settings > Secrets and variables > Actions**, crie:

| Tipo | Nome |
|---|---|
| Secret | `SIGNPATH_API_TOKEN` |
| Variable | `SIGNPATH_PROJECT_SLUG` |
| Variable | `SIGNPATH_POLICY_SLUG` |
| Variable | `SIGNPATH_ORGANIZATION_ID` (por último: é ela que liga a assinatura) |

4. Atualize o `README.md` com a política de assinatura e o crédito que a SignPath exige.

Com a assinatura ligada, uma assinatura ausente ou inválida impede a publicação. O `Update.exe`,
do Velopack, não é assinado por este fluxo. O SmartScreen ainda pode avisar no começo, até o
instalador ganhar reputação.
