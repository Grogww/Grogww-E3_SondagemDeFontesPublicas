# Divergências entre documentação e observado

Documentado: fichas da E2 (`E2-CaracterizacaoFontes/fichas_fontes_etapa2.xlsx`). Observado: execuções 1 (22–23/11/2026) e 2 (24/11/2026) da E3. Só entram os pontos em desacordo.

## PNCP (fichas 1 e 2)

| Endpoint | Campo / item | Documentado | Observado | Evidência |
|---|---|---|---|---|
| `contratacoes-publicacao` | limite de requisições | Não informado; "sem limite de taxa declarado" (ficha 2) | 429 após 15 requisições em 60 s (~36/min), sem `Retry-After` | `perfis/limite-429.csv` |
| `compra-atas` | código de retorno | Consultas: 200, 400, 422 e 500 (ficha 1) | 204 em 78 de 85 consultas, quando não há ata | `perfis/endpoints.csv` |
| `compra-contratos` | código de retorno | Consultas: 200, 400, 422 e 500; 404 só nas rotinas de manutenção (ficha 1) | 404 "Não há contrato publicado" em 65 de 85 consultas | `perfis/endpoints.csv` |
| `orgao` | atributos | Só `cnpj` e `razaoSocial` (ficha 1, §15.3) | 16 campos, entre eles `situacaoCadastral`, `dataSituacaoCadastral`, `codigoNaturezaJuridica`, `nomeFantasia`, `esferaId`, `poderId` | `perfis/campos.csv` |
| `pca-atualizacao` | disponibilidade | Endpoint no Swagger (ficha 2) | 500 nas duas execuções, após ~50 s | `perfis/comparacao.csv` |
| `instrumentos-cobranca` | disponibilidade | Endpoint no Swagger (ficha 2) | 200 na execução 1; 500 na execução 2, após ~69 s | `perfis/comparacao.csv` |

## Portal da Transparência (fichas 3, 4 e 5)

| Endpoint | Campo / item | Documentado | Observado | Evidência |
|---|---|---|---|---|
| `ceis` | `dataReferencia` (atualização) | "A cada quatro horas" (Orig) ou "a cada duas horas" (Ent) | Carga de 19/11 ainda vigente na coleta de 22/11 (3 dias) | `perfis/defasagem.csv` |
| `cnep` | `orgaoSancionador.siglaUf` | UF do órgão sancionador como forma de identificar SC (ficha 4) | Campo vazio em 43% (exec. 1) e 47% (exec. 2) dos registros da listagem | `perfis/recorte-sc.csv` |

## Dados Abertos de CNPJ (ficha 6)

| Endpoint | Campo / item | Documentado | Observado | Evidência |
|---|---|---|---|---|
| `listagem-raiz`, `listagem-cnpj`, `listagem-ecf` | modalidade de acesso | Download em lote a partir das listagens de pastas e arquivos .zip | Listagens voltam 200 sem a lista de arquivos (página montada por script); o download só funcionou pelo endereço WebDAV (`public.php/dav/files/...`), que não consta da documentação | `perfis/endpoints.csv`; `dados/cnpj/20261124-220258/requisicoes.jsonl` |

## Transparência SC (ficha 8)

| Endpoint | Campo / item | Documentado | Observado | Evidência |
|---|---|---|---|---|
| `api-processo-carga` | `status.DESPESA.dataexecucao` | Atualização diária a partir do SIGEF | Última carga da despesa em 16/11 02:50, sem nova carga até 24/11 (8,8 dias) | `perfis/defasagem.csv` |
| páginas de consulta | modalidade de acesso | Consultas web parametrizadas e CSV; API não informada | Páginas de consulta são rotas de SPA (404 em acesso direto); dados obtidos por API interna não documentada (`api-despesa`, `api-processo-carga`) | execução de evidência `20261122-222340` |
| `api-despesa`, `api-despesa-macrocontexto`, `api-processo-carga`, `api-subareainteresse` | limite de requisições | Não informado | API devolve `x-ratelimit-limit: 300` | `dados/transparencia-sc/20261124-220843/` |

## SICAF (ficha 9)

| Endpoint | Campo / item | Documentado | Observado | Evidência |
|---|---|---|---|---|
| `fornecedores`, `fornecedores-cnpj`, `fornecedores-filtro` | esquema da resposta | `VwFtFornecedorDTO` com 13 campos, incluindo `habilitadoLicitar` e `naturezaJuridicaId` | Igual na execução 1; na execução 2, 27 campos: saíram `habilitadoLicitar` e `naturezaJuridicaId`; entraram `email`, `telefone`, `nomeFantasia`, `socios[]`, `linhasFornecimento[]`, `statusHabilitacaoGeral`, `naturezaJuridicaCodigoRFB`, sem aviso | `perfis/comparacao.csv` |

## CNDT (ficha 7)

Sem divergência: consulta web sem API, como documentado (ver ressalva em `comparacao-execucoes.md`).
