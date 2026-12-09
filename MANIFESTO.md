# MANIFESTO · Pacote de artefatos da Etapa 3 (PVJ3281-2026)

Gerado em 08/12/2026. Código da E3 no commit `772ed24` do repositório da Etapa 3.

## Conteúdo

| Pasta | Origem | O que contém |
|---|---|---|
| `E1-protocolo/` | `RedacaoFinal/Objetos/` (local) | Protocolo da revisão, versão 1.7 |
| `E2-caracterizacao/` | `E2-CaracterizacaoFontes/` (local, fora do git) | Fichas das fontes e quadro comparativo da E2 |
| `E3-sondagem/` | repositório da E3, `git archive 772ed24` | Código (`src/`), `config/`, `perfis/` e `analise/` |
| `E3-sondagem/logs/` | `dados/` da E3 (local) | `execucao.json`, `requisicoes.jsonl` e snapshots do Swagger de cada execução |

## Execuções por fonte

| Fonte | Rodada | Execução | Início | Fim | Commit | Papel |
|---|---|---|---|---|---|---|
| cndt | 1 | `20261122-222327` | 2026-11-22 22:23:27 | 22:23:30 | `6151cb7` | principal |
| cndt | 2 | `20261124-220706` | 2026-11-24 22:07:06 | 22:07:08 | `f7bedc7 (com alterações pendentes)` | principal |
| cnpj | 1 | `20261122-222329` | 2026-11-22 22:23:29 | 22:23:36 | `6151cb7` | principal |
| cnpj | 2 | `20261124-210846` | 2026-11-24 21:08:46 | 21:11:00 | `f8d43be (com alterações pendentes)` | evidencia: teste do download da amostra antes da execução 2 (mesmos arquivos); substituída por 20261124-220258 |
| cnpj | 2 | `20261124-220258` | 2026-11-24 22:02:58 | 22:04:48 | `f7bedc7 (com alterações pendentes)` | principal |
| pncp | 1 | `20261122-222915` | 2026-11-22 22:29:15 | 22:29:38 | `6151cb7` | evidencia-429: interrompida por 429 a ~36 req/min; substituída por 20261122-223518, com limite de 20/min |
| pncp | 1 | `20261122-223518` | 2026-11-22 22:35:18 | 23:24:47 | `6fddfe4` | principal |
| pncp | 2 | `20261124-221959` | 2026-11-24 22:19:59 | 23:16:43 | `f7bedc7 (com alterações pendentes)` | principal |
| portal-transparencia | 1 | `20261122-222619` | 2026-11-22 22:26:19 | 22:27:03 | `6151cb7` | principal |
| portal-transparencia | 2 | `20261124-221033` | 2026-11-24 22:10:33 | 22:11:17 | `f7bedc7 (com alterações pendentes)` | principal |
| sicaf | 1 | `20261122-222919` | 2026-11-22 22:29:19 | 22:34:21 | `6151cb7` | principal |
| sicaf | 2 | `20261124-221243` | 2026-11-24 22:12:43 | 22:19:13 | `f7bedc7 (com alterações pendentes)` | principal |
| transparencia-sc | 1 | `20261122-222340` | 2026-11-22 22:23:40 | 22:24:10 | `6151cb7` | evidencia: páginas de consulta são rotas de SPA (404 acessadas direto) e despesa_2011_01.zip não existe (o nome é despesa_2011_1.zip); substituída por 20261123-215022, pela API interna |
| transparencia-sc | 1 | `20261123-215022` | 2026-11-23 21:50:22 | 21:50:56 | `4e192f4` | principal |
| transparencia-sc | 2 | `20261124-220843` | 2026-11-24 22:08:43 | 22:09:17 | `f7bedc7 (com alterações pendentes)` | principal |

Cada fonte programática (PNCP, SICAF, Portal da Transparência, Transparência SC e CNPJ) tem uma execução principal em cada rodada, todas com situação "concluída". A CNDT não tem acesso programático; suas execuções só registram as páginas públicas. As alterações pendentes da rodada 2 foram commitadas em `e7ff0cc` logo após a rodada.

## Fora do pacote

- **Dados brutos** (`dados/*/*/bruto` e arquivos baixados): 145 arquivos, 954 MB, mantidos só na máquina local (LGPD e tamanho). O SHA-256 de cada um está em `E3-sondagem/logs/dados-brutos.sha256`.
- **Documentação das fontes** (`docs/`): cópias de material de terceiros, mantidas só localmente.

## Arquivos (SHA-256)

| Arquivo | Bytes | SHA-256 |
|---|---:|---|
| `E1-protocolo/Protocolo-v1.7.txt` | 30401 | `9fe2940a80a2c346699be650ef5120ceed34c908b5e8ee1ca78ccca76454e28b` |
| `E2-caracterizacao/fichas_fontes_etapa2.xlsx` | 27958 | `ac2024b6f8727c6d1fd5c4b22fa853072dc66fcc6f38260b96f84c4eba8565d0` |
| `E2-caracterizacao/quadro_comparativo_etapa2.xlsx` | 11149 | `1da60294668b405a90383bc3c082286b61528b448ce79bd7e77309e6a9390e91` |
| `E3-sondagem/.gitignore` | 8894 | `5f998faa8aece4bfda8cf14fa038be6486fa2cb895ada81bbe68369f7b2f5375` |
| `E3-sondagem/Sonda.sln` | 5399 | `1ce6fb8bba8d2291911aec527cb99d14b29e2444f1b8227793bc33f92ce5230b` |
| `E3-sondagem/analise/comparacao-execucoes.md` | 6286 | `fc9dfbb6fd54509dd12e4f4a3121f01e9fef1604283ea90676887dbf082a31a2` |
| `E3-sondagem/analise/divergencias.md` | 4081 | `8d35202a1102c1957cfe68159f4ee92aa8463cf425672b96f8d2c4a477c707ab` |
| `E3-sondagem/analise/resumo-achados.md` | 5036 | `3cebb16b8038cd7e9eb8e95b7f4e289edf4712438e3e19c90066c0dbf951ba98` |
| `E3-sondagem/config/fontes.json` | 22314 | `ba382fed9e6233c4c4d183d210386c780bcd2064baf3216dadba274a7c9228e0` |
| `E3-sondagem/config/perfil.json` | 10761 | `b5a84f18f51ba8fde933a07e438067991dbc69db80ff1c2590419a2c2602e4fb` |
| `E3-sondagem/logs/cndt/20261122-222327/execucao.json` | 1056 | `c043ec43b507765ff0a96cd55c2b946238880f119f919e5bcfad1358b09f165a` |
| `E3-sondagem/logs/cndt/20261122-222327/requisicoes.jsonl` | 441 | `a42d645dd69b4584b18bc9af16cc9e678d275cbde5a3b4a182597fe8069d7cfd` |
| `E3-sondagem/logs/cndt/20261124-220706/execucao.json` | 1057 | `fb3117b3106e0803b603288848a7a2ae10b3221f7bc9c26ba754327afd3eb274` |
| `E3-sondagem/logs/cndt/20261124-220706/requisicoes.jsonl` | 443 | `9a5833a05440ceb191c98492573fe0d2cc4f4a5a435c4ba5b6259bef790a2bde` |
| `E3-sondagem/logs/cnpj/20261122-222329/execucao.json` | 2405 | `2bd0864b7a503d5a69fc3e62fa08760ee7c863f9026b1a3d88ae76a374bccbeb` |
| `E3-sondagem/logs/cnpj/20261122-222329/requisicoes.jsonl` | 1294 | `b3328fca89908404abcdd2bbc2bbe2846d60e3cecdc64bb132ef9f6b43513bd3` |
| `E3-sondagem/logs/cnpj/20261124-210846/execucao.json` | 2844 | `97f4d44980c79e1067ccb4a4bf1ea7cc51d515512b9af0f2582564e9cf7cee77` |
| `E3-sondagem/logs/cnpj/20261124-210846/requisicoes.jsonl` | 2570 | `91146fb8ea15f22d402d9409bef39ae3b5b39fae76f57f9d4bc6c39330621db1` |
| `E3-sondagem/logs/cnpj/20261124-220258/execucao.json` | 2844 | `e3566899367561701ccfbe969a698f8dd9f541167926255d8a284f6ecc636398` |
| `E3-sondagem/logs/cnpj/20261124-220258/requisicoes.jsonl` | 2569 | `302e683db7c899fe260750d186a85ff212c1f3a4826425e0dbb7cc8283b259e6` |
| `E3-sondagem/logs/dados-brutos.sha256` | 18612 | `e6bb11629359163f8780476f4e562e0274712004a8907326581d8cfabc7fd206` |
| `E3-sondagem/logs/pncp/20261122-222915/execucao.json` | 5254 | `31dae4edad4aae56de03cb85cfb2a09e14b4c508bdd9e6d524bdb8bbd97703f4` |
| `E3-sondagem/logs/pncp/20261122-222915/requisicoes.jsonl` | 5053 | `77593049a2a6de2983d0b179cf16ce779093f307cb7fc93cb57bfad314b3ab9b` |
| `E3-sondagem/logs/pncp/20261122-222915/swagger-consulta.json` | 37943 | `13c40a3e3ad4aa0cd11bc951a3af801368897038db3fbcff02482dbc47a7beb5` |
| `E3-sondagem/logs/pncp/20261122-222915/swagger-integracao.json` | 421943 | `dd05d2a65a733417fa74a817980ab58acc6f9f27a8464e22f242987b7946aacb` |
| `E3-sondagem/logs/pncp/20261122-223518/execucao.json` | 5242 | `8bbc5979703dfc816536651a39503d6a4e7cd4db846e209a5faab0eb29a6eb5c` |
| `E3-sondagem/logs/pncp/20261122-223518/requisicoes.jsonl` | 178501 | `9737f179ae44ae7853067ce932ce22a678406573642b7b0669d3ab52a86d9711` |
| `E3-sondagem/logs/pncp/20261122-223518/swagger-consulta.json` | 37943 | `96273f93107c49d63909280258d0bd2573826cf6fe4f3e82b5c4ab7c60ab2c34` |
| `E3-sondagem/logs/pncp/20261122-223518/swagger-integracao.json` | 421943 | `0245d4afbb507b693c14bac446cb218dab16784fa6fadac353e1e284ecd4b666` |
| `E3-sondagem/logs/pncp/20261124-221959/execucao.json` | 5240 | `79244c0384f70bd82ba095a0d2c228f0badd3eb08f29f932cd26d7c27120af7d` |
| `E3-sondagem/logs/pncp/20261124-221959/requisicoes.jsonl` | 178890 | `13ab4015c5b3d1574e263ab791b4c89df9b6d27c2a0acdde9740506913184e55` |
| `E3-sondagem/logs/pncp/20261124-221959/swagger-consulta.json` | 36855 | `903e47cddf13de6095e574ec93c9cb55b7ab0fe75a967a7e3714af9e9848aa60` |
| `E3-sondagem/logs/pncp/20261124-221959/swagger-integracao.json` | 404717 | `ed6c08b1d1211d244aa74f2cddd14fd53cf5a1ae8cfb3f012c9fa5849f092b92` |
| `E3-sondagem/logs/portal-transparencia/20261122-222619/execucao.json` | 2947 | `4d67ff1d47cbc15d3908b4ddebea94e368be144d11ed254b75c91c13a5a1a64d` |
| `E3-sondagem/logs/portal-transparencia/20261122-222619/requisicoes.jsonl` | 46663 | `beede73da633b1d1388a9cd588c664fffdc08d6bc07d270b039e625b94c7164c` |
| `E3-sondagem/logs/portal-transparencia/20261122-222619/swagger.json` | 171293 | `f487a1c754e80c3a774219394b56e29856ca92448ab68563880bce7d4ec08a8c` |
| `E3-sondagem/logs/portal-transparencia/20261124-221033/execucao.json` | 2946 | `3c117340e4a11cfff1f6c42e214a015f0c6bd29feb2b798b4c76730c3014cf5a` |
| `E3-sondagem/logs/portal-transparencia/20261124-221033/requisicoes.jsonl` | 48503 | `41d3b79716f2931d179402176f997782d118e3c9046ec06d8139d6d3c87215da` |
| `E3-sondagem/logs/portal-transparencia/20261124-221033/swagger.json` | 171293 | `880680d822b987683a4013973e77b858f16f49d3f59e39d6c3a984d1be4f71a5` |
| `E3-sondagem/logs/sicaf/20261122-222919/execucao.json` | 3743 | `c45d917f1ee55ddfa623aeffee93ba4199d86ade97a779702fd741e7a607b9b2` |
| `E3-sondagem/logs/sicaf/20261122-222919/requisicoes.jsonl` | 66565 | `e622beaedc440c2bdc6057d52aa56f094a6ba0341f338457a61e004f90ca753e` |
| `E3-sondagem/logs/sicaf/20261122-222919/swagger.json` | 148682 | `c98777216bd49c6d73ecb626e417f7d04041dd8a2c1a15e70090e805ce83bfd9` |
| `E3-sondagem/logs/sicaf/20261124-221243/execucao.json` | 3743 | `79dee4c19ce79f55f42c01bae3802796a135cfbd05c8b2fa6ea9f340ce2672de` |
| `E3-sondagem/logs/sicaf/20261124-221243/requisicoes.jsonl` | 65958 | `20682d6b644fcf0ba4b5dea357611bdccc79a3c79d170499d9944dd36f4a33c5` |
| `E3-sondagem/logs/sicaf/20261124-221243/swagger.json` | 154948 | `7d9cebb77e896c537e95180b08aeb20ea13293c7c75a02c0bcb46f7d8fa9e239` |
| `E3-sondagem/logs/transparencia-sc/20261122-222340/execucao.json` | 2997 | `1026bbf5aaf874f1035f2fd114192f417fd972dcc5853c8c47874133deea431f` |
| `E3-sondagem/logs/transparencia-sc/20261122-222340/requisicoes.jsonl` | 4609 | `e4134e919b7cdc3d6a3ba2b74c017bca136f8adf1ee2b5f2c9c438ca3955010d` |
| `E3-sondagem/logs/transparencia-sc/20261123-215022/execucao.json` | 3395 | `7f9c66c5609783b9b56e6acf5234cf6c41b365b26b0ebff5b50741280fd61002` |
| `E3-sondagem/logs/transparencia-sc/20261123-215022/requisicoes.jsonl` | 7489 | `1e216c5e2984a988ecca4d167335ae1ca088897bae4a4311eb227681f80a7ac6` |
| `E3-sondagem/logs/transparencia-sc/20261124-220843/execucao.json` | 3393 | `303ee6e3bc96cc3fbd71233425d453b25841ade50205f8f10f88d309a842d9cf` |
| `E3-sondagem/logs/transparencia-sc/20261124-220843/requisicoes.jsonl` | 7487 | `28e9d31f55b1e4b5037bf83dd6c53e616645d1b8779b123d3a957c66c2833377` |
| `E3-sondagem/perfis/campos.csv` | 309740 | `1bf6196b5bf1db5a17f54e75f0cf56877f586c049effecbe3f2388692adae00c` |
| `E3-sondagem/perfis/comparacao.csv` | 10539 | `c9cfe0f97a71f23e51dbb611a547e167d2bfbc3d8f33797d2d9f270e3a5d2716` |
| `E3-sondagem/perfis/defasagem.csv` | 12137 | `62ea7e448ec3887f7d8a16cad65b4651e7ac55bef4b5cd0c158e287dfc28bd75` |
| `E3-sondagem/perfis/endpoints.csv` | 14562 | `341656414bafbe6bf557002afeb6e5a711769a652a9cb577c2b2abae978ba48e` |
| `E3-sondagem/perfis/execucoes.csv` | 2574 | `3f1c887b155a346ebb6e0b596b807304cb639d8ac969029ce5df385695830d92` |
| `E3-sondagem/perfis/limite-429.csv` | 339 | `15fcbd873211fccc98d47f2e2274f8c9edf3769b7dc4bb16538a8f799a1ee4fc` |
| `E3-sondagem/perfis/qualidade.csv` | 7654 | `eb10ef4ed056a045de82d41d3bb7e29ebaf0073f6c476ed460a06e43c673ef01` |
| `E3-sondagem/perfis/recorte-sc.csv` | 14939 | `fba24a93244ff9c6f0c7ba2206db6ab378bbcec4e357c73905613f5e96215413` |
| `E3-sondagem/perfis/resumo.md` | 41319 | `ec8b9aceaa2e6113a76165e274b00e2673c8867b67d15b95ffc7f3c36771fd62` |
| `E3-sondagem/src/Sonda.Cli/Program.cs` | 3387 | `8cc11d75e82bb665ba785e084ac70cfbce1a24986a976546365330edf58fa148` |
| `E3-sondagem/src/Sonda.Cli/Sonda.Cli.csproj` | 515 | `5aea894cef0893832f982ecc0bb971baff7e02df1d982c4ae7da54eb9e2b78f8` |
| `E3-sondagem/src/Sonda.Core/ClienteSonda.cs` | 10580 | `a2025e9c5657e32775538142054fa9c0382ecffaf89b89710a5ec7644e07c285` |
| `E3-sondagem/src/Sonda.Core/Configuracao.cs` | 2940 | `a744a458d600137279c9d8f7c61ae1d091d51ebb82fc4aedb35560c0f9e33dbd` |
| `E3-sondagem/src/Sonda.Core/Execucao.cs` | 8755 | `9922da4d620dc62fe5814376aa5501688e9f6b982642d0d5d616e081197ab732` |
| `E3-sondagem/src/Sonda.Core/ISonda.cs` | 574 | `9c37300a793f8644deec13e23c644391c9b6f1f4745957af5a18cb034c2404a0` |
| `E3-sondagem/src/Sonda.Core/Sonda.Core.csproj` | 270 | `b2b1139e01534f90ba108b1125c88c93607e99f5b9e36cc6a2456bbd4e8aa7d2` |
| `E3-sondagem/src/Sonda.Fontes/Cndt/SondaCndt.cs` | 1689 | `6351b38bd4b526a12c0725548980679fe81204db152f3a9678559e2900cb13a8` |
| `E3-sondagem/src/Sonda.Fontes/Cnpj/SondaCnpj.cs` | 4701 | `99bed4210c3cbef8d1352fa89e652ddcaa01b92544caefe750a967a92402c81b` |
| `E3-sondagem/src/Sonda.Fontes/Pncp/SondaPncp.cs` | 10679 | `894332e780fa06986a271f9c7b3002147ffca41f1a6176d12c9f4c85e278d5ee` |
| `E3-sondagem/src/Sonda.Fontes/PortalTransparencia/SondaPortalTransparencia.cs` | 7459 | `7099272741c62507e66353be1077bf59f46ff41c89d1f6d3e237943e031ec5ed` |
| `E3-sondagem/src/Sonda.Fontes/Sicaf/SondaSicaf.cs` | 12901 | `42bfac5fa55272cdfead2c91d30d8c83b728b3f02a6366a3ed400e225cbe560f` |
| `E3-sondagem/src/Sonda.Fontes/Sonda.Fontes.csproj` | 369 | `e2037462a69ca8e20c24f710c39cd4ccb72302d930f867391bf549b9f1d9eaab` |
| `E3-sondagem/src/Sonda.Fontes/TransparenciaSc/SondaTransparenciaSc.cs` | 15200 | `e1b7416e718b6597ba0cd211f49d846baba407345600856e8d208e4a5b20a181` |
| `E3-sondagem/src/Sonda.Perfilador/Defasagem.cs` | 8511 | `a6c2dfd114750d9b2badd0c14326587ee2b1655d947c51e37c153e56e5f488fc` |
| `E3-sondagem/src/Sonda.Perfilador/PerfilCampos.cs` | 20107 | `c2c3757a7c181e35723facb170d7158afe4bfee73c01ce8c3aa1c488f86d4511` |
| `E3-sondagem/src/Sonda.Perfilador/PerfilRequisicoes.cs` | 7422 | `c0753d3c4f531d347b3305dad5fc62820c2fb9ccb7550153e57bda12d307214d` |
| `E3-sondagem/src/Sonda.Perfilador/Program.cs` | 6845 | `f074d9b23da0851df39361238fe00e3ccc36e2a2e9cd90019a0ed44009666ff2` |
| `E3-sondagem/src/Sonda.Perfilador/Qualidade.cs` | 11932 | `881f9b3ad5782b703b53bb52984e87f232e0fb8489e5a27c0ce42e33f16a43dd` |
| `E3-sondagem/src/Sonda.Perfilador/RegrasPerfil.cs` | 5712 | `da11397c73605599a543172051070acec874789f767984ce791611fd7be791ca` |
| `E3-sondagem/src/Sonda.Perfilador/Saida.cs` | 29767 | `2ac2d9dea2f3d2681233e999a5a8d08ba64c0742f1565113911710b9383a1e4e` |
| `E3-sondagem/src/Sonda.Perfilador/Sonda.Perfilador.csproj` | 448 | `fce43a0057455dab4b8bf68232b554a92593af7b37cc8312968effcaca982bb3` |

O SHA-256 do arquivo `PacoteE3-PVJ3281-2026.zip` está em `PacoteE3-PVJ3281-2026.zip.sha256`, ao lado do zip (não pode constar dentro dele).
