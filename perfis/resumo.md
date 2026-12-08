# Perfil das execuções da sondagem

Gerado em 2026-12-08 10:29 a partir de `dados/`, sem acesso à rede. Detalhes completos nos CSV desta pasta.

**Como ler:**
- **Requisição** é a tentativa final de cada chamada; repetições por 5xx ou timeout aparecem em *retentativas*.
- **Vazio** é resposta sem dados sinalizada pela fonte: 204, ou o status listado em `config/perfil.json` (ex.: 404 "Não há contrato publicado" no PNCP). Não conta como erro.
- **Sem conteúdo** é resposta 2xx que não traz o que se esperava, como uma página "casca" montada por script. Não conta como OK nem como erro.
- **Taxa de erro** = (4xx não vazios + 5xx + falhas de rede + 429) ÷ requisições.
- **p50/p95** da latência total (até o fim do corpo) de todas as tentativas com resposta HTTP, por interpolação linear (igual ao PERCENTIL.INC). Em downloads, a latência inclui a transferência do arquivo.
- **Preenchido** = valor não nulo, não vazio e diferente dos marcadores ("Sem informação", "Sem Informação", "Não informado", "Não Informado"). Em listas, o registro conta como preenchido se algum elemento tiver valor.
- **% SC** é calculado sobre os registros **com UF**. *Sem UF* são registros em que o campo de UF veio nulo ou vazio, o que também é um achado de completude. Quando todos vêm sem UF, o % fica "—". A *nota* de cada endpoint diz a que UF o campo se refere.
- No recorte por **junção** (ex.: Empresas do CNPJ, sem UF própria), o registro é de SC quando a chave aparece em algum registro de SC do endpoint ligado; *sem UF* são as chaves que não aparecem nele.
- **% SC não estima a participação de SC na base.** As amostras não são aleatórias: vêm das primeiras páginas, de janelas de data e de filtros escolhidos na sondagem. O % descreve a amostra coletada; serve para saber se o recorte por UF funciona, não para medir o peso de SC na fonte.
- **Sem UF de Empresas do CNPJ não é falta de preenchimento.** O arquivo de Empresas não tem UF; ela vem da junção com o de Estabelecimentos, e só uma parte de cada um foi baixada. *Sem UF* são as empresas cujo estabelecimento está em outra parte, por isso o número é alto e o de SC é baixo.
- **No CEIS/CNEP a UF é a do órgão sancionador**, não a da empresa sancionada. Uma sanção "de SC" foi aplicada por um órgão de SC; a empresa pode ser de qualquer estado, e uma empresa de SC sancionada por órgão federal ou de outro estado não entra como SC.
- **Defasagem** = início da execução − data mais recente que a fonte entregava (campo de atualização ou de referência de cada fonte). Campo só com data: dias inteiros. Datas posteriores à coleta ficam de fora do máximo e são contadas à parte. Detalhe por endpoint e campo em `defasagem.csv`.
- Execuções marcadas como **evidência de 429** em `config/perfil.json` aparecem só na seção de limite de acessos, e as marcadas como **evidência** só na lista de evidências; ambas ficam fora dos números das rodadas.

## Execução 1: visão geral

| Fonte | Execução | Situação | Req. | OK | Vazio | Sem conteúdo | Erro | Taxa de erro | p50 (ms) | p95 (ms) | Registros | SC | Sem UF |
|---|---|---|--:|--:|--:|--:|--:|--:|--:|--:|--:|--:|--:|
| cndt | 20261122-222327 | concluida | 2 | 2 | 0 | 0 | 0 | 0,0% | 292,8 | 338,9 | 0 | 0 | 0 |
| cnpj | 20261122-222329 | concluida | 5 | 1 | 0 | 4 | 0 | 0,0% | 252,9 | 368,5 | 0 | 0 | 0 |
| pncp | 20261122-223518 | concluida | 558 | 411 | 146 | 0 | 1 | 0,2% | 45,7 | 892,7 | 10647 | 4963 | 90 |
| portal-transparencia | 20261122-222619 | concluida | 166 | 166 | 0 | 0 | 0 | 0,0% | 100,7 | 223,3 | 838 | 85 | 142 |
| sicaf | 20261122-222919 | concluida | 157 | 157 | 0 | 0 | 0 | 0,0% | 251,1 | 1716,3 | 30580 | 2164 | 17 |
| transparencia-sc | 20261123-215022 | concluida | 21 | 21 | 0 | 0 | 0 | 0,0% | 191,4 | 548,2 | 205503 | 205305 | 0 |

*Registros*, *SC* e *Sem UF* somam todos os endpoints, inclusive detalhes que repetem registros das listas; por endpoint, veja as seções de cada fonte.

## Execução 2: visão geral

*Nota:* as execuções rodaram com alterações ainda não commitadas sobre f7bedc7 (commit marcado com *). As alterações pendentes eram as da sonda do CNPJ (download da amostra pelo endereço WebDAV) e as do perfilador para o dump, commitadas em e7ff0cc (24/11/2026 22:26), logo após a rodada. As sondas das demais fontes não mudaram entre f7bedc7 e e7ff0cc.

| Fonte | Execução | Situação | Req. | OK | Vazio | Sem conteúdo | Erro | Taxa de erro | p50 (ms) | p95 (ms) | Registros | SC | Sem UF |
|---|---|---|--:|--:|--:|--:|--:|--:|--:|--:|--:|--:|--:|
| cndt | 20261124-220706 | concluida | 2 | 2 | 0 | 0 | 0 | 0,0% | 298,4 | 388,7 | 0 | 0 | 0 |
| cnpj | 20261124-220258 | concluida | 9 | 5 | 0 | 4 | 0 | 0,0% | 287,3 | 56075,9 | 9257938 | 236327 | 4014705 |
| pncp | 20261124-221959 | concluida | 556 | 408 | 146 | 0 | 2 | 0,4% | 38,6 | 8781,6 | 10347 | 4961 | 90 |
| portal-transparencia | 20261124-221033 | concluida | 172 | 172 | 0 | 0 | 0 | 0,0% | 101,9 | 223,1 | 859 | 107 | 155 |
| sicaf | 20261124-221243 | concluida | 155 | 155 | 0 | 0 | 0 | 0,0% | 976,7 | 5817 | 28651 | 2002 | 8 |
| transparencia-sc | 20261124-220843 | concluida | 21 | 21 | 0 | 0 | 0 | 0,0% | 192,2 | 441,4 | 205503 | 205305 | 0 |

*Registros*, *SC* e *Sem UF* somam todos os endpoints, inclusive detalhes que repetem registros das listas; por endpoint, veja as seções de cada fonte.

## Defasagem de atualização

| Fonte | Execução | Rodada | Coleta | Data mais recente | Onde | Defasagem (dias) | Posteriores à coleta |
|---|---|--:|---|---|---|--:|--:|
| cnpj | 20261124-220258 | 2 | 2026-11-24 22:02 | 2026-10-10 | `estabelecimentos.data_situacao_cadastral` (evento cadastral mais recente no dump amostrado) | 45 | 0 |
| pncp | 20261122-223518 | 1 | 2026-11-22 22:35 | 2026-11-22 15:30 | `contratacoes-proposta.dataAtualizacaoGlobal` (última atualização do registro ou de seus filhos) | 0,3 | 0 |
| pncp | 20261124-221959 | 2 | 2026-11-24 22:19 | 2026-11-24 | `atas.dataAtualizacaoGlobal` (última atualização do registro ou de seus filhos) | 0 | 0 |
| portal-transparencia | 20261122-222619 | 1 | 2026-11-22 22:26 | 2026-11-19 | `ceis.dataReferencia` (data de referência da carga do cadastro) | 3 | 0 |
| portal-transparencia | 20261124-221033 | 2 | 2026-11-24 22:10 | 2026-11-24 | `ceis.dataReferencia` (data de referência da carga do cadastro) | 0 | 0 |
| transparencia-sc | 20261123-215022 | 1 | 2026-11-23 21:50 | 2026-11-16 02:50 | `api-processo-carga.status.DESPESA.dataexecucao` (execução da última carga da despesa) | 7,8 | 0 |
| transparencia-sc | 20261124-220843 | 2 | 2026-11-24 22:08 | 2026-11-16 02:50 | `api-processo-carga.status.DESPESA.dataexecucao` (execução da última carga da despesa) | 8,8 | 0 |

*Onde* é o endpoint e campo com a data mais recente da execução; os demais estão em `defasagem.csv`.

## Comparação entre as execuções 1 e 2

Números das duas execuções lado a lado; *×* é a razão execução 2 ÷ execução 1. Sem limiar nem julgamento de estabilidade: a leitura fica na análise. Detalhe por endpoint em `comparacao.csv`.

| Fonte | Início 1 | Início 2 | Duração (min) | Ritmo observado (/min) | Retentativas | Taxa de erro | p50 (ms) | p95 (ms) |
|---|---|---|---|---|---|---|---|---|
| cndt | dom 22/11 22:23 | ter 24/11 22:07 | 0 → 0 | 38,3 → 40,9 | 0 → 0 | 0,0% → 0,0% | 292,8 → 298,4 (×1,0) | 338,9 → 388,7 (×1,1) |
| cnpj | dom 22/11 22:23 | ter 24/11 22:02 | 0,1 → 1,8 | 35,9 → 4,4 | 0 → 0 | 0,0% → 0,0% | 252,9 → 287,3 (×1,1) | 368,5 → 56075,9 (×152,2) |
| pncp | dom 22/11 22:35 | ter 24/11 22:19 | 49,5 → 56,7 | 11,3 → 9,9 | 2 → 4 | 0,2% → 0,4% | 45,7 → 38,6 (×0,8) | 892,7 → 8781,6 (×9,8) |
| portal-transparencia | dom 22/11 22:26 | ter 24/11 22:10 | 0,7 → 0,7 | 227,5 → 230,7 | 0 → 0 | 0,0% → 0,0% | 100,7 → 101,9 (×1,0) | 223,3 → 223,1 (×1,0) |
| sicaf | dom 22/11 22:29 | ter 24/11 22:12 | 5 → 6,5 | 31 → 23,7 | 0 → 0 | 0,0% → 0,0% | 251,1 → 976,7 (×3,9) | 1716,3 → 5817 (×3,4) |
| transparencia-sc | seg 23/11 21:50 | ter 24/11 22:08 | 0,6 → 0,6 | 36 → 36 | 0 → 0 | 0,0% → 0,0% | 191,4 → 192,2 (×1,0) | 548,2 → 441,4 (×0,8) |

**O que mudou entre as execuções** (endpoints com mudança nos códigos de status, nos campos ou com registros zerados):

- `cnpj/dominio-cnaes`: presente só na execução 2; registros 0 → 1359.
- `cnpj/ecf-lucro-arbitrado`: presente só na execução 2; registros 0 → 8284.
- `cnpj/empresas`: presente só na execução 2; registros 0 → 4494860.
- `cnpj/estabelecimentos`: presente só na execução 2; registros 0 → 4753435.
- `pncp/instrumentos-cobranca`: status 200×3 → 500×1; registros 300 → 0.
- `sicaf/arp-itens-fornecedor`: registros 2 → 0.
- `sicaf/fornecedores`: campos 13 → 27; entraram `email`, `linhasFornecimento`, `linhasFornecimento[]`, `linhasFornecimento[].codigoCatmat`, `linhasFornecimento[].codigoCatser`, `linhasFornecimento[].descricao`, `naturezaJuridicaCodigoRFB`, `nomeFantasia`, `socios`, `socios[]` (+6); saíram `habilitadoLicitar`, `naturezaJuridicaId`.
- `sicaf/fornecedores-cnpj`: campos 13 → 27; entraram `email`, `linhasFornecimento`, `linhasFornecimento[]`, `linhasFornecimento[].codigoCatmat`, `linhasFornecimento[].codigoCatser`, `linhasFornecimento[].descricao`, `naturezaJuridicaCodigoRFB`, `nomeFantasia`, `socios`, `socios[]` (+6); saíram `habilitadoLicitar`, `naturezaJuridicaId`.
- `sicaf/fornecedores-filtro`: campos 13 → 27; entraram `email`, `linhasFornecimento`, `linhasFornecimento[]`, `linhasFornecimento[].codigoCatmat`, `linhasFornecimento[].codigoCatser`, `linhasFornecimento[].descricao`, `naturezaJuridicaCodigoRFB`, `nomeFantasia`, `socios`, `socios[]` (+6); saíram `habilitadoLicitar`, `naturezaJuridicaId`.
- `sicaf/resultados-fornecedor`: registros 12 → 0.

## Execuções guardadas como evidência

- `cnpj/20261124-210846` (evidencia): teste do download da amostra antes da execução 2 (mesmos arquivos); substituída por 20261124-220258.
- `transparencia-sc/20261122-222340` (evidencia): páginas de consulta são rotas de SPA (404 acessadas direto) e despesa_2011_01.zip não existe (o nome é despesa_2011_1.zip); substituída por 20261123-215022, pela API interna.

## Limite de acessos (429)

| Fonte | Execução | Papel | Endpoint | Tentativa | s desde o início | Tentativas nos 60 s anteriores | Ritmo configurado (/min) | Retry-After |
|---|---|---|---|--:|--:|--:|--:|---|
| pncp | 20261122-222915 | evidencia-429 | contratacoes-publicacao | 15ª | 23,3 | 15 | 36 | ausente |

- `pncp/20261122-222915` (evidencia-429): interrompida por 429 a ~36 req/min; substituída por 20261122-223518, com limite de 20/min.
- Cabeçalhos de limite: transparencia-sc: x-ratelimit-limit, x-ratelimit-remaining; transparencia-sc: x-ratelimit-limit, x-ratelimit-remaining

## cndt · 20261122-222327 · execução 1

- Situação: **concluida** · 1 segmento(s) · commit 6151cb7
- Início 22/11/2026 22:23 · duração 0 min · 2 tentativas
- Ritmo: limite declarado nenhum (base 60/min), configurado 36/min, observado 38,3/min

| Endpoint | Req. | OK | Vazio | Sem conteúdo | Erro | Taxa de erro | p50 (ms) | p95 (ms) | Status |
|---|--:|--:|--:|--:|--:|--:|--:|--:|---|
| pagina-apresentacao | 1 | 1 | 0 | 0 | 0 | 0,0% | 241,6 | 241,6 | 200×1 |
| pagina-emissao | 1 | 1 | 0 | 0 | 0 | 0,0% | 344 | 344 | 200×1 |
| **total** | 2 | 2 | 0 | 0 | 0 | 0,0% | 292,8 | 338,9 | |

Respostas em HTML ou texto, sem registros para perfilar: pagina-apresentacao, pagina-emissao.

## cndt · 20261124-220706 · execução 2

- Situação: **concluida** · 1 segmento(s) · commit f7bedc7*
- Início 24/11/2026 22:07 · duração 0 min · 2 tentativas
- Ritmo: limite declarado nenhum (base 60/min), configurado 36/min, observado 40,9/min

| Endpoint | Req. | OK | Vazio | Sem conteúdo | Erro | Taxa de erro | p50 (ms) | p95 (ms) | Status |
|---|--:|--:|--:|--:|--:|--:|--:|--:|---|
| pagina-apresentacao | 1 | 1 | 0 | 0 | 0 | 0,0% | 198 | 198 | 200×1 |
| pagina-emissao | 1 | 1 | 0 | 0 | 0 | 0,0% | 398,7 | 398,7 | 200×1 |
| **total** | 2 | 2 | 0 | 0 | 0 | 0,0% | 298,4 | 388,7 | |

Respostas em HTML ou texto, sem registros para perfilar: pagina-apresentacao, pagina-emissao.

## cnpj · 20261122-222329 · execução 1

- Situação: **concluida** · 1 segmento(s) · commit 6151cb7
- Início 22/11/2026 22:23 · duração 0,1 min · 5 tentativas
- Ritmo: limite declarado nenhum (base 60/min), configurado 36/min, observado 35,9/min

| Endpoint | Req. | OK | Vazio | Sem conteúdo | Erro | Taxa de erro | p50 (ms) | p95 (ms) | Status |
|---|--:|--:|--:|--:|--:|--:|--:|--:|---|
| listagem-cnpj | 2 | 0 | 0 | 2 | 0 | 0,0% | 253,4 | 253,8 | 200×2 |
| listagem-ecf | 1 | 0 | 0 | 1 | 0 | 0,0% | 202,8 | 202,8 | 200×1 |
| listagem-raiz | 1 | 0 | 0 | 1 | 0 | 0,0% | 397,2 | 397,2 | 200×1 |
| pagina-conjunto | 1 | 1 | 0 | 0 | 0 | 0,0% | 201,6 | 201,6 | 200×1 |
| **total** | 5 | 1 | 0 | 4 | 0 | 0,0% | 252,9 | 368,5 | |

**Sem conteúdo útil** em `listagem-raiz`, `listagem-cnpj`, `listagem-ecf`: status 200, mas página "casca" do Nextcloud: a lista de arquivos e pastas é montada por script e não vem no HTML.

Respostas em HTML ou texto, sem registros para perfilar: listagem-cnpj, listagem-ecf, listagem-raiz, pagina-conjunto.

## cnpj · 20261124-220258 · execução 2

- Situação: **concluida** · 1 segmento(s) · commit f7bedc7*
- Início 24/11/2026 22:02 · duração 1,8 min · 9 tentativas
- Ritmo: limite declarado nenhum (base 60/min), configurado 36/min, observado 4,4/min

| Endpoint | Req. | OK | Vazio | Sem conteúdo | Erro | Taxa de erro | p50 (ms) | p95 (ms) | Status |
|---|--:|--:|--:|--:|--:|--:|--:|--:|---|
| dominio-cnaes | 1 | 1 | 0 | 0 | 0 | 0,0% | 285,5 | 285,5 | 200×1 |
| ecf-lucro-arbitrado | 1 | 1 | 0 | 0 | 0 | 0,0% | 268,2 | 268,2 | 200×1 |
| empresas | 1 | 1 | 0 | 0 | 0 | 0,0% | 18417,8 | 18417,8 | 200×1 |
| estabelecimentos | 1 | 1 | 0 | 0 | 0 | 0,0% | 81181,3 | 81181,3 | 200×1 |
| listagem-cnpj | 2 | 0 | 0 | 2 | 0 | 0,0% | 245,8 | 283,2 | 200×2 |
| listagem-ecf | 1 | 0 | 0 | 1 | 0 | 0,0% | 245,9 | 245,9 | 200×1 |
| listagem-raiz | 1 | 0 | 0 | 1 | 0 | 0,0% | 364,5 | 364,5 | 200×1 |
| pagina-conjunto | 1 | 1 | 0 | 0 | 0 | 0,0% | 290,1 | 290,1 | 200×1 |
| **total** | 9 | 5 | 0 | 4 | 0 | 0,0% | 287,3 | 56075,9 | |

**Sem conteúdo útil** em `listagem-raiz`, `listagem-cnpj`, `listagem-ecf`: status 200, mas página "casca" do Nextcloud: a lista de arquivos e pastas é montada por script e não vem no HTML.

| Endpoint | Registros | SC | Sem UF | % SC (com UF) | Recorte | Campos | 100% preenchidos | Nunca preenchidos |
|---|--:|--:|--:|--:|---|--:|--:|---|
| dominio-cnaes | 1359 | — | — | — | nao-se-aplica | 2 | 2 | — |
| ecf-lucro-arbitrado | 8284 | — | — | — | sem-uf | 5 | 5 | — |
| empresas | 4494860 | 23323 | 4014705 (89,3%) | 4,9% | juncao (`cnpj_basico` em `estabelecimentos.cnpj_basico`) | 7 | 6 | — |
| estabelecimentos | 4753435 | 213004 | 0 (0,0%) | 4,5% | campo (`uf`) | 30 | 12 | — |

Respostas em HTML ou texto, sem registros para perfilar: listagem-cnpj, listagem-ecf, listagem-raiz, pagina-conjunto.

## pncp · 20261122-223518 · execução 1

- Situação: **concluida** · 1 segmento(s) · commit 6fddfe4
- Início 22/11/2026 22:35 · duração 49,5 min · 560 tentativas
- Ritmo: limite declarado 20/min, configurado 12/min, observado 11,3/min

| Endpoint | Req. | OK | Vazio | Sem conteúdo | Erro | Taxa de erro | p50 (ms) | p95 (ms) | Status |
|---|--:|--:|--:|--:|--:|--:|--:|--:|---|
| atas | 3 | 3 | 0 | 0 | 0 | 0,0% | 1906,5 | 11877 | 200×3 |
| atas-atualizacao | 2 | 2 | 0 | 0 | 0 | 0,0% | 305,3 | 356,7 | 200×2 |
| compra-atas | 85 | 7 | 78 | 0 | 0 | 0,0% | 36,4 | 88,4 | 200×7 204×78 |
| compra-contratos | 85 | 20 | 65 | 0 | 0 | 0,0% | 47,1 | 89,7 | 200×20 404×65 |
| compra-item-resultados | 90 | 90 | 0 | 0 | 0 | 0,0% | 32,4 | 71,4 | 200×90 |
| compra-itens | 85 | 85 | 0 | 0 | 0 | 0,0% | 46,2 | 164,7 | 200×85 |
| contratacao-chave | 85 | 85 | 0 | 0 | 0 | 0,0% | 43,3 | 419,6 | 200×85 |
| contratacoes-atualizacao | 6 | 6 | 0 | 0 | 0 | 0,0% | 580,7 | 1692,5 | 200×6 |
| contratacoes-proposta | 5 | 5 | 0 | 0 | 0 | 0,0% | 459,3 | 2082,2 | 200×5 |
| contratacoes-publicacao | 53 | 50 | 3 | 0 | 0 | 0,0% | 668,9 | 2363,8 | 200×50 204×3 |
| contrato-chave | 20 | 20 | 0 | 0 | 0 | 0,0% | 49,7 | 92,2 | 200×20 |
| contratos | 5 | 5 | 0 | 0 | 0 | 0,0% | 673,6 | 1094,4 | 200×5 |
| contratos-atualizacao | 2 | 2 | 0 | 0 | 0 | 0,0% | 477,5 | 503 | 200×2 |
| dominio-modalidades | 1 | 1 | 0 | 0 | 0 | 0,0% | 62,8 | 62,8 | 200×1 |
| dominio-modos-disputas | 1 | 1 | 0 | 0 | 0 | 0,0% | 28,7 | 28,7 | 200×1 |
| dominio-naturezas-juridicas | 1 | 1 | 0 | 0 | 0 | 0,0% | 72,9 | 72,9 | 200×1 |
| dominio-portes-empresa | 1 | 1 | 0 | 0 | 0 | 0,0% | 35,7 | 35,7 | 200×1 |
| dominio-situacoes-resultado | 1 | 1 | 0 | 0 | 0 | 0,0% | 26,4 | 26,4 | 200×1 |
| dominio-tipos-contratos | 1 | 1 | 0 | 0 | 0 | 0,0% | 28,4 | 28,4 | 200×1 |
| instrumentos-cobranca | 3 | 3 | 0 | 0 | 0 | 0,0% | 8256,7 | 19593,2 | 200×3 |
| orgao | 10 | 10 | 0 | 0 | 0 | 0,0% | 54,4 | 70,7 | 200×10 |
| orgao-unidades | 10 | 10 | 0 | 0 | 0 | 0,0% | 61,5 | 87,4 | 200×10 |
| pca-atualizacao | 1 | 0 | 0 | 0 | 1 | 100,0% | 50428,7 | 50580,5 | 500×1 |
| swagger | 2 | 2 | 0 | 0 | 0 | 0,0% | 347,5 | 464,1 | 200×2 |
| **total** | 558 | 411 | 146 | 0 | 1 | 0,2% | 45,7 | 892,7 | |

| Endpoint | Registros | SC | Sem UF | % SC (com UF) | Recorte | Campos | 100% preenchidos | Nunca preenchidos |
|---|--:|--:|--:|--:|---|--:|--:|---|
| atas | 1500 | — | — | — | sem-uf | 24 | 18 | — |
| atas-atualizacao | 1000 | — | — | — | sem-uf | 24 | 18 | — |
| compra-atas | 59 | 59 | 0 (0,0%) | 100,0% | campo (`unidadeOrgao.ufSigla`) | 32 | 28 | `dataCancelamento`, `orgaoSubRogado`, `unidadeSubRogada` |
| compra-contratos | 24 | 24 | 0 (0,0%) | 100,0% | campo (`unidadeOrgao.ufSigla`) | 60 | 45 | `identificadorCipi`, `informacaoComplementar`, `niFornecedorSubContratado`, `nomeFornecedorSubContratado`, `orgaoParteEnvolvida`, `orgaoSubRogado`, `tipoParteEnvolvida`, `tipoPessoaSubContratada` (+3) |
| compra-item-resultados | 117 | 19 | 90 (76,9%) | 70,4% | campo (`localidadeFornecedor.uf`) | 47 | 24 | `amparoLegalMargemPreferencia`, `dataCancelamento`, `dataCotacaoMoedaEstrangeira`, `localidadeExterior`, `moedaEstrangeira`, `motivoCancelamento`, `paisOrigemProdutoServico`, `timezoneCotacaoMoedaEstrangeira` (+1) |
| compra-itens | 898 | 898 | — | 100,0% | herdado | 49 | 24 | `ncmNbsDescricao`, `percentualMargemPreferenciaAdicional`, `percentualMargemPreferenciaNormal`, `tipoMargemPreferencia` |
| contratacao-chave | 85 | 85 | 0 (0,0%) | 100,0% | campo (`unidadeOrgao.ufSigla`) | 56 | 40 | `orgaoSubRogado`, `unidadeSubRogada` |
| contratacoes-atualizacao | 300 | 300 | 0 (0,0%) | 100,0% | campo (`unidadeOrgao.ufSigla`); filtro na origem: 100,0% de SC | 53 | 37 | `orgaoSubRogado`, `unidadeSubRogada` |
| contratacoes-proposta | 250 | 250 | 0 (0,0%) | 100,0% | campo (`unidadeOrgao.ufSigla`); filtro na origem: 100,0% de SC | 53 | 39 | `emendaParlamentar`, `orgaoSubRogado`, `unidadeSubRogada` |
| contratacoes-publicacao | 2273 | 2273 | 0 (0,0%) | 100,0% | campo (`unidadeOrgao.ufSigla`); filtro na origem: 100,0% de SC | 53 | 37 | `orgaoSubRogado`, `unidadeSubRogada` |
| contrato-chave | 20 | 20 | 0 (0,0%) | 100,0% | campo (`unidadeOrgao.ufSigla`) | 60 | 45 | `identificadorCipi`, `informacaoComplementar`, `niFornecedorSubContratado`, `nomeFornecedorSubContratado`, `orgaoParteEnvolvida`, `orgaoSubRogado`, `tipoParteEnvolvida`, `tipoPessoaSubContratada` (+4) |
| contratos | 2500 | 689 | 0 (0,0%) | 27,6% | campo (`unidadeOrgao.ufSigla`) | 65 | 41 | `niFornecedorSubContratado`, `nomeFornecedorSubContratado`, `tipoPessoaSubContratada` |
| contratos-atualizacao | 1000 | 163 | 0 (0,0%) | 16,3% | campo (`unidadeOrgao.ufSigla`) | 65 | 39 | `niFornecedorSubContratado`, `nomeFornecedorSubContratado`, `tipoPessoaSubContratada` |
| dominio-modalidades | 20 | — | — | — | nao-se-aplica | 7 | 7 | — |
| dominio-modos-disputas | 6 | — | — | — | nao-se-aplica | 6 | 6 | — |
| dominio-naturezas-juridicas | 96 | — | — | — | nao-se-aplica | 6 | 5 | — |
| dominio-portes-empresa | 6 | — | — | — | nao-se-aplica | 6 | 5 | — |
| dominio-situacoes-resultado | 4 | — | — | — | nao-se-aplica | 2 | 2 | — |
| dominio-tipos-contratos | 12 | — | — | — | nao-se-aplica | 6 | 6 | — |
| instrumentos-cobranca | 300 | 6 | 0 (0,0%) | 2,0% | campo (`recuperarContratoDTO.unidadeOrgao.ufSigla`) | 118 | 56 | `notaFiscalEletronica.eventos`, `recuperarContratoDTO.identificadorCipi`, `recuperarContratoDTO.niFornecedorSubContratado`, `recuperarContratoDTO.nomeFornecedorSubContratado`, `recuperarContratoDTO.tipoPessoaSubContratada`, `recuperarContratoDTO.urlCipi` |
| orgao | 10 | 10 | — | 100,0% | herdado | 16 | 8 | `dataSituacaoCadastral`, `descricaoNaturezaJuridica`, `justificativaAtualizacao`, `motivoSituacaoCadastral`, `nomeFantasia`, `situacaoCadastral` |
| orgao-unidades | 167 | 167 | 0 (0,0%) | 100,0% | campo (`municipio.uf.siglaUF`) | 25 | 22 | `orgao.cnpjEnteResponsavel` |

## pncp · 20261124-221959 · execução 2

- Situação: **concluida** · 1 segmento(s) · commit f7bedc7*
- Início 24/11/2026 22:19 · duração 56,7 min · 560 tentativas
- Ritmo: limite declarado 20/min, configurado 12/min, observado 9,9/min

| Endpoint | Req. | OK | Vazio | Sem conteúdo | Erro | Taxa de erro | p50 (ms) | p95 (ms) | Status |
|---|--:|--:|--:|--:|--:|--:|--:|--:|---|
| atas | 3 | 3 | 0 | 0 | 0 | 0,0% | 10874,7 | 44366 | 200×3 |
| atas-atualizacao | 2 | 2 | 0 | 0 | 0 | 0,0% | 4619,2 | 7582,3 | 200×2 |
| compra-atas | 85 | 7 | 78 | 0 | 0 | 0,0% | 28,3 | 38,2 | 200×7 204×78 |
| compra-contratos | 85 | 20 | 65 | 0 | 0 | 0,0% | 37,5 | 49,3 | 200×20 404×65 |
| compra-item-resultados | 90 | 90 | 0 | 0 | 0 | 0,0% | 27,3 | 38,8 | 200×90 |
| compra-itens | 85 | 85 | 0 | 0 | 0 | 0,0% | 40 | 103,9 | 200×85 |
| contratacao-chave | 85 | 85 | 0 | 0 | 0 | 0,0% | 3309,4 | 7359,9 | 200×85 |
| contratacoes-atualizacao | 6 | 6 | 0 | 0 | 0 | 0,0% | 7600,8 | 12667,3 | 200×6 |
| contratacoes-proposta | 5 | 5 | 0 | 0 | 0 | 0,0% | 3587,6 | 8532,4 | 200×5 |
| contratacoes-publicacao | 53 | 50 | 3 | 0 | 0 | 0,0% | 6451,4 | 12465,9 | 200×50 204×3 |
| contrato-chave | 20 | 20 | 0 | 0 | 0 | 0,0% | 40,7 | 67 | 200×20 |
| contratos | 5 | 5 | 0 | 0 | 0 | 0,0% | 3934,1 | 6233,5 | 200×5 |
| contratos-atualizacao | 2 | 2 | 0 | 0 | 0 | 0,0% | 9512,6 | 15417,8 | 200×2 |
| dominio-modalidades | 1 | 1 | 0 | 0 | 0 | 0,0% | 27,7 | 27,7 | 200×1 |
| dominio-modos-disputas | 1 | 1 | 0 | 0 | 0 | 0,0% | 23,5 | 23,5 | 200×1 |
| dominio-naturezas-juridicas | 1 | 1 | 0 | 0 | 0 | 0,0% | 30,7 | 30,7 | 200×1 |
| dominio-portes-empresa | 1 | 1 | 0 | 0 | 0 | 0,0% | 35 | 35 | 200×1 |
| dominio-situacoes-resultado | 1 | 1 | 0 | 0 | 0 | 0,0% | 29,4 | 29,4 | 200×1 |
| dominio-tipos-contratos | 1 | 1 | 0 | 0 | 0 | 0,0% | 27,6 | 27,6 | 200×1 |
| instrumentos-cobranca | 1 | 0 | 0 | 0 | 1 | 100,0% | 69318 | 69949,7 | 500×1 |
| orgao | 10 | 10 | 0 | 0 | 0 | 0,0% | 25 | 30,4 | 200×10 |
| orgao-unidades | 10 | 10 | 0 | 0 | 0 | 0,0% | 34,8 | 43,2 | 200×10 |
| pca-atualizacao | 1 | 0 | 0 | 0 | 1 | 100,0% | 52872,3 | 56992,8 | 500×1 |
| swagger | 2 | 2 | 0 | 0 | 0 | 0,0% | 263,2 | 309,2 | 200×2 |
| **total** | 556 | 408 | 146 | 0 | 2 | 0,4% | 38,6 | 8781,6 | |

| Endpoint | Registros | SC | Sem UF | % SC (com UF) | Recorte | Campos | 100% preenchidos | Nunca preenchidos |
|---|--:|--:|--:|--:|---|--:|--:|---|
| atas | 1500 | — | — | — | sem-uf | 24 | 18 | — |
| atas-atualizacao | 1000 | — | — | — | sem-uf | 24 | 18 | — |
| compra-atas | 59 | 59 | 0 (0,0%) | 100,0% | campo (`unidadeOrgao.ufSigla`) | 32 | 28 | `dataCancelamento`, `orgaoSubRogado`, `unidadeSubRogada` |
| compra-contratos | 24 | 24 | 0 (0,0%) | 100,0% | campo (`unidadeOrgao.ufSigla`) | 60 | 45 | `identificadorCipi`, `informacaoComplementar`, `niFornecedorSubContratado`, `nomeFornecedorSubContratado`, `orgaoParteEnvolvida`, `orgaoSubRogado`, `tipoParteEnvolvida`, `tipoPessoaSubContratada` (+3) |
| compra-item-resultados | 117 | 19 | 90 (76,9%) | 70,4% | campo (`localidadeFornecedor.uf`) | 47 | 24 | `amparoLegalMargemPreferencia`, `dataCancelamento`, `dataCotacaoMoedaEstrangeira`, `localidadeExterior`, `moedaEstrangeira`, `motivoCancelamento`, `paisOrigemProdutoServico`, `timezoneCotacaoMoedaEstrangeira` (+1) |
| compra-itens | 898 | 898 | — | 100,0% | herdado | 49 | 24 | `ncmNbsDescricao`, `percentualMargemPreferenciaAdicional`, `percentualMargemPreferenciaNormal`, `tipoMargemPreferencia` |
| contratacao-chave | 85 | 85 | 0 (0,0%) | 100,0% | campo (`unidadeOrgao.ufSigla`) | 56 | 40 | `orgaoSubRogado`, `unidadeSubRogada` |
| contratacoes-atualizacao | 300 | 300 | 0 (0,0%) | 100,0% | campo (`unidadeOrgao.ufSigla`); filtro na origem: 100,0% de SC | 53 | 37 | `orgaoSubRogado`, `unidadeSubRogada` |
| contratacoes-proposta | 250 | 250 | 0 (0,0%) | 100,0% | campo (`unidadeOrgao.ufSigla`); filtro na origem: 100,0% de SC | 53 | 39 | `emendaParlamentar`, `orgaoSubRogado`, `unidadeSubRogada` |
| contratacoes-publicacao | 2273 | 2273 | 0 (0,0%) | 100,0% | campo (`unidadeOrgao.ufSigla`); filtro na origem: 100,0% de SC | 53 | 37 | `orgaoSubRogado`, `unidadeSubRogada` |
| contrato-chave | 20 | 20 | 0 (0,0%) | 100,0% | campo (`unidadeOrgao.ufSigla`) | 60 | 45 | `identificadorCipi`, `informacaoComplementar`, `niFornecedorSubContratado`, `nomeFornecedorSubContratado`, `orgaoParteEnvolvida`, `orgaoSubRogado`, `tipoParteEnvolvida`, `tipoPessoaSubContratada` (+4) |
| contratos | 2500 | 689 | 0 (0,0%) | 27,6% | campo (`unidadeOrgao.ufSigla`) | 65 | 41 | `niFornecedorSubContratado`, `nomeFornecedorSubContratado`, `tipoPessoaSubContratada` |
| contratos-atualizacao | 1000 | 167 | 0 (0,0%) | 16,7% | campo (`unidadeOrgao.ufSigla`) | 65 | 39 | `niFornecedorSubContratado`, `nomeFornecedorSubContratado`, `tipoPessoaSubContratada` |
| dominio-modalidades | 20 | — | — | — | nao-se-aplica | 7 | 7 | — |
| dominio-modos-disputas | 6 | — | — | — | nao-se-aplica | 6 | 6 | — |
| dominio-naturezas-juridicas | 96 | — | — | — | nao-se-aplica | 6 | 5 | — |
| dominio-portes-empresa | 6 | — | — | — | nao-se-aplica | 6 | 5 | — |
| dominio-situacoes-resultado | 4 | — | — | — | nao-se-aplica | 2 | 2 | — |
| dominio-tipos-contratos | 12 | — | — | — | nao-se-aplica | 6 | 6 | — |
| orgao | 10 | 10 | — | 100,0% | herdado | 16 | 8 | `dataSituacaoCadastral`, `descricaoNaturezaJuridica`, `justificativaAtualizacao`, `motivoSituacaoCadastral`, `nomeFantasia`, `situacaoCadastral` |
| orgao-unidades | 167 | 167 | 0 (0,0%) | 100,0% | campo (`municipio.uf.siglaUF`) | 25 | 22 | `orgao.cnpjEnteResponsavel` |

## portal-transparencia · 20261122-222619 · execução 1

- Situação: **concluida** · 1 segmento(s) · commit 6151cb7
- Início 22/11/2026 22:26 · duração 0,7 min · 166 tentativas
- Ritmo: limite declarado 400/min, configurado 240/min, observado 227,5/min

| Endpoint | Req. | OK | Vazio | Sem conteúdo | Erro | Taxa de erro | p50 (ms) | p95 (ms) | Status |
|---|--:|--:|--:|--:|--:|--:|--:|--:|---|
| ceis | 24 | 24 | 0 | 0 | 0 | 0,0% | 207 | 213,8 | 200×24 |
| ceis-cnpj | 27 | 27 | 0 | 0 | 0 | 0,0% | 185,4 | 236,4 | 200×27 |
| ceis-id | 10 | 10 | 0 | 0 | 0 | 0,0% | 39,4 | 40 | 200×10 |
| cepim | 9 | 9 | 0 | 0 | 0 | 0,0% | 63,2 | 101,2 | 200×9 |
| cepim-cnpj | 27 | 27 | 0 | 0 | 0 | 0,0% | 41,7 | 63,7 | 200×27 |
| cepim-id | 10 | 10 | 0 | 0 | 0 | 0,0% | 36 | 65,8 | 200×10 |
| cnep | 21 | 21 | 0 | 0 | 0 | 0,0% | 216,7 | 269,4 | 200×21 |
| cnep-cnpj | 27 | 27 | 0 | 0 | 0 | 0,0% | 95,5 | 120 | 200×27 |
| cnep-id | 10 | 10 | 0 | 0 | 0 | 0,0% | 40 | 61,1 | 200×10 |
| swagger | 1 | 1 | 0 | 0 | 0 | 0,0% | 248,8 | 248,8 | 200×1 |
| **total** | 166 | 166 | 0 | 0 | 0 | 0,0% | 100,7 | 223,3 | |

| Endpoint | Registros | SC | Sem UF | % SC (com UF) | Recorte | Campos | 100% preenchidos | Nunca preenchidos |
|---|--:|--:|--:|--:|---|--:|--:|---|
| ceis | 342 | 15 | 12 (3,5%) | 4,5% | campo (`orgaoSancionador.siglaUf`) | 41 | 24 | — |
| ceis-cnpj | 26 | 15 | 0 (0,0%) | 57,7% | campo (`orgaoSancionador.siglaUf`) | 41 | 32 | `informacoesAdicionaisDoOrgaoSancionador`, `linkPublicacao`, `pessoa.cpfFormatado`, `pessoa.numeroInscricaoSocial` |
| ceis-id | 10 | 10 | 0 (0,0%) | 100,0% | campo (`orgaoSancionador.siglaUf`) | 38 | 25 | `detalhamentoPublicacao`, `fundamentacao`, `informacoesAdicionaisDoOrgaoSancionador`, `linkPublicacao`, `pessoa.numeroInscricaoSocial` |
| cepim | 116 | — | — | — | sem-uf | 26 | 21 | `pessoaJuridica.cpfFormatado`, `pessoaJuridica.numeroInscricaoSocial` |
| cepim-cnpj | 10 | — | — | — | sem-uf | 26 | 23 | `pessoaJuridica.cpfFormatado`, `pessoaJuridica.numeroInscricaoSocial` |
| cepim-id | 10 | 10 | — | 100,0% | herdado | 26 | 23 | `pessoaJuridica.cpfFormatado`, `pessoaJuridica.numeroInscricaoSocial` |
| cnep | 300 | 11 | 130 (43,3%) | 6,5% | campo (`orgaoSancionador.siglaUf`) | 42 | 25 | — |
| cnep-cnpj | 14 | 14 | 0 (0,0%) | 100,0% | campo (`orgaoSancionador.siglaUf`) | 42 | 31 | `linkPublicacao`, `pessoa.cpfFormatado`, `pessoa.numeroInscricaoSocial` |
| cnep-id | 10 | 10 | 0 (0,0%) | 100,0% | campo (`orgaoSancionador.siglaUf`) | 39 | 25 | `detalhamentoPublicacao`, `fundamentacao`, `linkPublicacao`, `pessoa.numeroInscricaoSocial` |

## portal-transparencia · 20261124-221033 · execução 2

- Situação: **concluida** · 1 segmento(s) · commit f7bedc7*
- Início 24/11/2026 22:10 · duração 0,7 min · 172 tentativas
- Ritmo: limite declarado 400/min, configurado 240/min, observado 230,7/min

| Endpoint | Req. | OK | Vazio | Sem conteúdo | Erro | Taxa de erro | p50 (ms) | p95 (ms) | Status |
|---|--:|--:|--:|--:|--:|--:|--:|--:|---|
| ceis | 24 | 24 | 0 | 0 | 0 | 0,0% | 201,4 | 220,8 | 200×24 |
| ceis-cnpj | 29 | 29 | 0 | 0 | 0 | 0,0% | 185,7 | 232,3 | 200×29 |
| ceis-id | 10 | 10 | 0 | 0 | 0 | 0,0% | 41,3 | 51,1 | 200×10 |
| cepim | 9 | 9 | 0 | 0 | 0 | 0,0% | 64,4 | 82,1 | 200×9 |
| cepim-cnpj | 29 | 29 | 0 | 0 | 0 | 0,0% | 42 | 48,2 | 200×29 |
| cepim-id | 10 | 10 | 0 | 0 | 0 | 0,0% | 47,7 | 48,6 | 200×10 |
| cnep | 21 | 21 | 0 | 0 | 0 | 0,0% | 209,8 | 268,2 | 200×21 |
| cnep-cnpj | 29 | 29 | 0 | 0 | 0 | 0,0% | 99,8 | 172,6 | 200×29 |
| cnep-id | 10 | 10 | 0 | 0 | 0 | 0,0% | 44,4 | 83,7 | 200×10 |
| swagger | 1 | 1 | 0 | 0 | 0 | 0,0% | 185,7 | 185,7 | 200×1 |
| **total** | 172 | 172 | 0 | 0 | 0 | 0,0% | 101,9 | 223,1 | |

| Endpoint | Registros | SC | Sem UF | % SC (com UF) | Recorte | Campos | 100% preenchidos | Nunca preenchidos |
|---|--:|--:|--:|--:|---|--:|--:|---|
| ceis | 343 | 20 | 15 (4,4%) | 6,1% | campo (`orgaoSancionador.siglaUf`) | 41 | 25 | — |
| ceis-cnpj | 43 | 21 | 0 (0,0%) | 48,8% | campo (`orgaoSancionador.siglaUf`) | 41 | 30 | `informacoesAdicionaisDoOrgaoSancionador`, `linkPublicacao`, `pessoa.cpfFormatado`, `pessoa.numeroInscricaoSocial` |
| ceis-id | 10 | 10 | 0 (0,0%) | 100,0% | campo (`orgaoSancionador.siglaUf`) | 38 | 25 | `fundamentacao`, `informacoesAdicionaisDoOrgaoSancionador`, `linkPublicacao`, `pessoa.numeroInscricaoSocial` |
| cepim | 116 | — | — | — | sem-uf | 26 | 21 | `pessoaJuridica.cpfFormatado`, `pessoaJuridica.numeroInscricaoSocial` |
| cepim-cnpj | 10 | — | — | — | sem-uf | 26 | 23 | `pessoaJuridica.cpfFormatado`, `pessoaJuridica.numeroInscricaoSocial` |
| cepim-id | 10 | 10 | — | 100,0% | herdado | 26 | 23 | `pessoaJuridica.cpfFormatado`, `pessoaJuridica.numeroInscricaoSocial` |
| cnep | 300 | 19 | 140 (46,7%) | 11,9% | campo (`orgaoSancionador.siglaUf`) | 42 | 26 | `pessoa.numeroInscricaoSocial` |
| cnep-cnpj | 17 | 17 | 0 (0,0%) | 100,0% | campo (`orgaoSancionador.siglaUf`) | 42 | 32 | `informacoesAdicionaisDoOrgaoSancionador`, `linkPublicacao`, `pessoa.cpfFormatado`, `pessoa.numeroInscricaoSocial` |
| cnep-id | 10 | 10 | 0 (0,0%) | 100,0% | campo (`orgaoSancionador.siglaUf`) | 39 | 27 | `detalhamentoPublicacao`, `fundamentacao`, `informacoesAdicionaisDoOrgaoSancionador`, `linkPublicacao`, `pessoa.numeroInscricaoSocial` |

## sicaf · 20261122-222919 · execução 1

- Situação: **concluida** · 1 segmento(s) · commit 6151cb7
- Início 22/11/2026 22:29 · duração 5 min · 157 tentativas
- Ritmo: limite declarado nenhum (base 60/min), configurado 36/min, observado 31/min

| Endpoint | Req. | OK | Vazio | Sem conteúdo | Erro | Taxa de erro | p50 (ms) | p95 (ms) | Status |
|---|--:|--:|--:|--:|--:|--:|--:|--:|---|
| arp-itens-fornecedor | 20 | 20 | 0 | 0 | 0 | 0,0% | 108 | 495,7 | 200×20 |
| contratos | 5 | 5 | 0 | 0 | 0 | 0,0% | 1121,4 | 2730,5 | 200×5 |
| contratos-fim-vigencia | 5 | 5 | 0 | 0 | 0 | 0,0% | 3172 | 9928,1 | 200×5 |
| contratos-fornecedor | 10 | 10 | 0 | 0 | 0 | 0,0% | 590,9 | 1505,5 | 200×10 |
| contratos-itens | 5 | 5 | 0 | 0 | 0 | 0,0% | 1957,1 | 12317,4 | 200×5 |
| fornecedores | 45 | 45 | 0 | 0 | 0 | 0,0% | 241,9 | 465,4 | 200×45 |
| fornecedores-cnpj | 30 | 30 | 0 | 0 | 0 | 0,0% | 235 | 406,8 | 200×30 |
| fornecedores-filtro | 14 | 14 | 0 | 0 | 0 | 0,0% | 265 | 373,5 | 200×14 |
| resultados-fornecedor | 20 | 20 | 0 | 0 | 0 | 0,0% | 224,7 | 672,8 | 200×20 |
| swagger | 1 | 1 | 0 | 0 | 0 | 0,0% | 308 | 308 | 200×1 |
| uasg | 2 | 2 | 0 | 0 | 0 | 0,0% | 129,5 | 144,9 | 200×2 |
| **total** | 157 | 157 | 0 | 0 | 0 | 0,0% | 251,1 | 1716,3 | |

| Endpoint | Registros | SC | Sem UF | % SC (com UF) | Recorte | Campos | 100% preenchidos | Nunca preenchidos |
|---|--:|--:|--:|--:|---|--:|--:|---|
| arp-itens-fornecedor | 2 | — | — | — | sem-uf | 34 | 33 | `dataHoraExclusao` |
| contratos | 58 | — | — | — | sem-uf | 38 | 28 | `codigoSubcategoria`, `nomeSubcategoria`, `totalDespesasAcessorias` |
| contratos-fim-vigencia | 89 | — | — | — | sem-uf | 38 | 30 | `codigoSubcategoria`, `dataHoraExclusao`, `nomeSubcategoria`, `totalDespesasAcessorias` |
| contratos-fornecedor | 16 | — | — | — | sem-uf | 38 | 32 | `codigoSubcategoria`, `nomeSubcategoria`, `totalDespesasAcessorias` |
| contratos-itens | 94 | — | — | — | sem-uf | 35 | 29 | — |
| fornecedores | 22500 | 1032 | 5 (0,0%) | 4,6% | campo (`ufSigla`) | 13 | 3 | — |
| fornecedores-cnpj | 30 | 23 | 0 (0,0%) | 76,7% | campo (`ufSigla`) | 13 | 12 | `cpf` |
| fornecedores-filtro | 7000 | 330 | 0 (0,0%) | 4,7% | campo (`ufSigla`) | 13 | 12 | `cpf` |
| resultados-fornecedor | 12 | 0 | 12 (100,0%) | — | campo (`ufFornecedor`) | 43 | 30 | `amparoLegalCriterioDesempateId`, `amparoLegalCriterioDesempateNome`, `amparoLegalMargemPreferenciaId`, `amparoLegalMargemPreferenciaNome`, `dataCancelamentoPncp`, `dataCotacaoMoedaEstrangeira`, `moedaEstrangeiraId`, `motivoCancelamento` (+4) |
| uasg | 779 | 779 | 0 (0,0%) | 100,0% | campo (`siglaUf`); filtro na origem: 100,0% de SC | 22 | 15 | — |

## sicaf · 20261124-221243 · execução 2

- Situação: **concluida** · 1 segmento(s) · commit f7bedc7*
- Início 24/11/2026 22:12 · duração 6,5 min · 155 tentativas
- Ritmo: limite declarado nenhum (base 60/min), configurado 36/min, observado 23,7/min

| Endpoint | Req. | OK | Vazio | Sem conteúdo | Erro | Taxa de erro | p50 (ms) | p95 (ms) | Status |
|---|--:|--:|--:|--:|--:|--:|--:|--:|---|
| arp-itens-fornecedor | 20 | 20 | 0 | 0 | 0 | 0,0% | 223,9 | 565,5 | 200×20 |
| contratos | 5 | 5 | 0 | 0 | 0 | 0,0% | 1015,3 | 1645,9 | 200×5 |
| contratos-fim-vigencia | 5 | 5 | 0 | 0 | 0 | 0,0% | 3166,4 | 5565,9 | 200×5 |
| contratos-fornecedor | 10 | 10 | 0 | 0 | 0 | 0,0% | 679,8 | 1554,5 | 200×10 |
| contratos-itens | 5 | 5 | 0 | 0 | 0 | 0,0% | 8874,4 | 18155,6 | 200×5 |
| fornecedores | 45 | 45 | 0 | 0 | 0 | 0,0% | 2185,2 | 5610,1 | 200×45 |
| fornecedores-cnpj | 32 | 32 | 0 | 0 | 0 | 0,0% | 912,8 | 2018,8 | 200×32 |
| fornecedores-filtro | 10 | 10 | 0 | 0 | 0 | 0,0% | 1215,5 | 13331,5 | 200×10 |
| resultados-fornecedor | 20 | 20 | 0 | 0 | 0 | 0,0% | 380,4 | 571,4 | 200×20 |
| swagger | 1 | 1 | 0 | 0 | 0 | 0,0% | 303,1 | 303,1 | 200×1 |
| uasg | 2 | 2 | 0 | 0 | 0 | 0,0% | 248,4 | 327,9 | 200×2 |
| **total** | 155 | 155 | 0 | 0 | 0 | 0,0% | 976,7 | 5817 | |

| Endpoint | Registros | SC | Sem UF | % SC (com UF) | Recorte | Campos | 100% preenchidos | Nunca preenchidos |
|---|--:|--:|--:|--:|---|--:|--:|---|
| contratos | 90 | — | — | — | sem-uf | 38 | 27 | `totalDespesasAcessorias` |
| contratos-fim-vigencia | 108 | — | — | — | sem-uf | 38 | 29 | `totalDespesasAcessorias` |
| contratos-fornecedor | 10 | — | — | — | sem-uf | 38 | 32 | `codigoSubcategoria`, `nomeSubcategoria`, `totalDespesasAcessorias` |
| contratos-itens | 135 | — | — | — | sem-uf | 35 | 28 | — |
| fornecedores | 22500 | 963 | 8 (0,0%) | 4,3% | campo (`ufSigla`) | 27 | 3 | `socios[].dataHoraDesvinculacao` |
| fornecedores-cnpj | 29 | 23 | 0 (0,0%) | 79,3% | campo (`ufSigla`) | 27 | 14 | `cpf`, `socios[].dataHoraDesvinculacao` |
| fornecedores-filtro | 5000 | 237 | 0 (0,0%) | 4,7% | campo (`ufSigla`) | 27 | 12 | `cpf`, `socios[].dataHoraDesvinculacao` |
| uasg | 779 | 779 | 0 (0,0%) | 100,0% | campo (`siglaUf`); filtro na origem: 100,0% de SC | 22 | 15 | — |

## transparencia-sc · 20261123-215022 · execução 1

- Situação: **concluida** · 1 segmento(s) · commit 4e192f4
- Início 23/11/2026 21:50 · duração 0,6 min · 21 tentativas
- Ritmo: limite declarado nenhum (base 60/min), configurado 36/min, observado 36/min

| Endpoint | Req. | OK | Vazio | Sem conteúdo | Erro | Taxa de erro | p50 (ms) | p95 (ms) | Status |
|---|--:|--:|--:|--:|--:|--:|--:|--:|---|
| api-despesa | 5 | 5 | 0 | 0 | 0 | 0,0% | 200,2 | 548,3 | 200×5 |
| api-despesa-macrocontexto | 5 | 5 | 0 | 0 | 0 | 0,0% | 69,7 | 72,1 | 200×5 |
| api-processo-carga | 1 | 1 | 0 | 0 | 0 | 0,0% | 333,1 | 333,1 | 200×1 |
| api-subareainteresse | 1 | 1 | 0 | 0 | 0 | 0,0% | 131,4 | 131,4 | 200×1 |
| dados-abertos | 2 | 2 | 0 | 0 | 0 | 0,0% | 236,4 | 289,6 | 200×2 |
| despesa-mensal | 5 | 5 | 0 | 0 | 0 | 0,0% | 354,7 | 371,4 | 200×5 |
| dicionario-despesa | 1 | 1 | 0 | 0 | 0 | 0,0% | 191,4 | 191,4 | 200×1 |
| pagina-inicial | 1 | 1 | 0 | 0 | 0 | 0,0% | 214,8 | 214,8 | 200×1 |
| **total** | 21 | 21 | 0 | 0 | 0 | 0,0% | 191,4 | 548,2 | |

| Endpoint | Registros | SC | Sem UF | % SC (com UF) | Recorte | Campos | 100% preenchidos | Nunca preenchidos |
|---|--:|--:|--:|--:|---|--:|--:|---|
| api-despesa | 21 | 21 | — | 100,0% | fonte | 8 | 8 | — |
| api-despesa-macrocontexto | 5 | — | — | — | nao-se-aplica | 39 | 39 | — |
| api-processo-carga | 1 | — | — | — | nao-se-aplica | 10 | 10 | — |
| api-subareainteresse | 192 | — | — | — | nao-se-aplica | 15 | 8 | `arquivo2`, `arquivo3`, `arquivo4`, `descricao`, `tipoarquivo2`, `tipoarquivo3`, `tipoarquivo4` |
| despesa-mensal | 205284 | 205284 | — | 100,0% | fonte | 60 | 57 | — |

Respostas em HTML ou texto, sem registros para perfilar: dados-abertos, pagina-inicial.

## transparencia-sc · 20261124-220843 · execução 2

- Situação: **concluida** · 1 segmento(s) · commit f7bedc7*
- Início 24/11/2026 22:08 · duração 0,6 min · 21 tentativas
- Ritmo: limite declarado nenhum (base 60/min), configurado 36/min, observado 36/min

| Endpoint | Req. | OK | Vazio | Sem conteúdo | Erro | Taxa de erro | p50 (ms) | p95 (ms) | Status |
|---|--:|--:|--:|--:|--:|--:|--:|--:|---|
| api-despesa | 5 | 5 | 0 | 0 | 0 | 0,0% | 183,7 | 506,3 | 200×5 |
| api-despesa-macrocontexto | 5 | 5 | 0 | 0 | 0 | 0,0% | 72,2 | 175,3 | 200×5 |
| api-processo-carga | 1 | 1 | 0 | 0 | 0 | 0,0% | 243,1 | 243,1 | 200×1 |
| api-subareainteresse | 1 | 1 | 0 | 0 | 0 | 0,0% | 145,2 | 145,2 | 200×1 |
| dados-abertos | 2 | 2 | 0 | 0 | 0 | 0,0% | 258,6 | 307,4 | 200×2 |
| despesa-mensal | 5 | 5 | 0 | 0 | 0 | 0,0% | 319,9 | 360,3 | 200×5 |
| dicionario-despesa | 1 | 1 | 0 | 0 | 0 | 0,0% | 228,3 | 228,3 | 200×1 |
| pagina-inicial | 1 | 1 | 0 | 0 | 0 | 0,0% | 190,1 | 190,1 | 200×1 |
| **total** | 21 | 21 | 0 | 0 | 0 | 0,0% | 192,2 | 441,4 | |

| Endpoint | Registros | SC | Sem UF | % SC (com UF) | Recorte | Campos | 100% preenchidos | Nunca preenchidos |
|---|--:|--:|--:|--:|---|--:|--:|---|
| api-despesa | 21 | 21 | — | 100,0% | fonte | 8 | 8 | — |
| api-despesa-macrocontexto | 5 | — | — | — | nao-se-aplica | 39 | 39 | — |
| api-processo-carga | 1 | — | — | — | nao-se-aplica | 10 | 10 | — |
| api-subareainteresse | 192 | — | — | — | nao-se-aplica | 15 | 8 | `arquivo2`, `arquivo3`, `arquivo4`, `descricao`, `tipoarquivo2`, `tipoarquivo3`, `tipoarquivo4` |
| despesa-mensal | 205284 | 205284 | — | 100,0% | fonte | 60 | 57 | — |

Respostas em HTML ou texto, sem registros para perfilar: dados-abertos, pagina-inicial.

