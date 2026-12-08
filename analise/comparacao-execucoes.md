# Comparação entre as execuções 1 e 2: latência e estabilidade

Notas de análise para o relatório. Os números vêm da seção "Comparação entre as execuções 1 e 2" do `perfis/resumo.md` e de `perfis/comparacao.csv` (× = execução 2 ÷ execução 1). O que está marcado como **hipótese** é interpretação, não resultado.

## Contexto das execuções

| Fonte | Execução 1 | Execução 2 |
|---|---|---|
| CNDT, CNPJ, Portal da Transparência, SICAF, PNCP | domingo, 22/11/2026, 22h23–23h25 | terça-feira, 24/11/2026, 22h02–23h17 |
| Transparência SC | segunda-feira, 23/11/2026, 21h50 | terça-feira, 24/11/2026, 22h08 |

- Duas medições por fonte, à noite. Não há repetição suficiente para separar variação da fonte de variação do momento.
- O código das sondas foi o mesmo nas duas rodadas, exceto a sonda do CNPJ (ver nota da rodada 2 no `resumo.md`).
- Ritmo configurado igual nas duas rodadas.

## Visão geral por fonte

| Fonte | Duração (min) | Ritmo observado (/min) | Taxa de erro | p50 (ms) | p95 (ms) |
|---|---|---|---|---|---|
| CNDT | 0 → 0 | 38,3 → 40,9 | 0% → 0% | 293 → 298 (×1,0) | 339 → 389 (×1,1) |
| CNPJ | 0,1 → 1,8 | 35,9 → 4,4 | 0% → 0% | 253 → 287 (×1,1) | 369 → 56.076 (×152,2)¹ |
| PNCP | 49,5 → 56,7 | 11,3 → 9,9 | 0,2% → 0,4% | 46 → 39 (×0,8) | 893 → 8.782 (×9,8) |
| Portal da Transparência | 0,7 → 0,7 | 227,5 → 230,7 | 0% → 0% | 101 → 102 (×1,0) | 223 → 223 (×1,0) |
| SICAF | 5,0 → 6,5 | 31,0 → 23,7 | 0% → 0% | 251 → 977 (×3,9) | 1.716 → 5.817 (×3,4) |
| Transparência SC | 0,6 → 0,6 | 36 → 36 | 0% → 0% | 191 → 192 (×1,0) | 548 → 441 (×0,8) |

¹ Efeito do download da amostra, que só existe na execução 2; não é variação da fonte.

## Por fonte

### Portal da Transparência (CEIS, CNEP, CEPIM)
- p50 e p95 praticamente iguais (ex.: `ceis` 207 → 201 ms; `cnep` 217 → 210 ms).
- Zero erros e zero retentativas nas duas. Duração igual (0,7 min).
- **Leitura:** estável.

### Transparência SC
- p50 e p95 na mesma faixa (ex.: `api-despesa` 200 → 184 ms). Zero erros nas duas.
- A última carga da despesa é a mesma nas duas (16/11 02:50): não houve carga nova entre 23/11 e 24/11 (ver defasagem).
- **Leitura:** interface estável; a atualização dos dados é que está parada.

### CNDT
- Duas páginas, ~200–400 ms nas duas, sem erro: `https://cndt-certidao.tst.jus.br/` (página inicial, 1,7 KB, só os botões "Emitir" e "Validar Certidão") e `https://www.tst.jus.br/o-que-e-cndt` (página institucional).
- **Leitura:** estável, mas é só a página da certidão (sem API de consulta em lote).
- **Ressalva:** a sondagem do CNDT não coleta dado nenhum, só o HTML dessas duas páginas. O formulário de emissão não foi acionado: não tem endereço documentado e a ficha 7 diz que a consulta é web, sem API. A fonte foi mantida para registrar com evidência que ela não tem acesso automatizável, e isso já é um resultado. Por isso a latência e a estabilidade do CNDT indicam só que as páginas estão no ar e não são comparáveis às das fontes com API ou download.

### CNPJ
- Não comparável: a execução 1 não baixou a amostra (download pelo WebDAV só entrou na execução 2).
- As páginas de listagem do repositório ficaram iguais (~250 ms).
- Na execução 2, o download levou 18 s (Empresas) e 81 s (Estabelecimentos).

### PNCP
- Endpoints leves (domínios, `orgao`, `compra-itens`, `compra-atas`, `contrato-chave`): iguais ou mais rápidos na execução 2.
- Consultas por período ficaram muito mais lentas na execução 2:

  | Endpoint | p50 exec. 1 (ms) | p50 exec. 2 (ms) | × p50 | × p95 |
  |---|--:|--:|--:|--:|
  | contratacao-chave | 43 | 3.309 | 76,4 | 17,5 |
  | contratacoes-atualizacao | 581 | 7.601 | 13,1 | 7,5 |
  | contratacoes-publicacao | 669 | 6.451 | 9,6 | 5,3 |
  | contratos | 674 | 3.934 | 5,8 | 5,7 |
  | atas | 1.907 | 10.875 | 5,7 | 3,7 |

  p95 geral da fonte: 0,9 s → 8,8 s (×9,8); o p50 geral caiu (46 → 39 ms) porque a maioria das requisições é dos endpoints leves.
- `pca-atualizacao`: HTTP 500 nas duas execuções, após 3 tentativas (~50 s cada). Falha repetida, não acaso.
- `instrumentos-cobranca`: 200 na execução 1 (8–20 s); HTTP 500 na execução 2, após 3 tentativas (~70 s); registros 300 → 0.
- Ritmo observado caiu de 11,3 para 9,9 req/min e a duração subiu de 49,5 para 56,7 min, efeito da latência (o ritmo configurado é o mesmo).
- **Hipótese:** carga do PNCP num dia útil (terça) contra domingo; a lentidão se concentra nas consultas que varrem período, não nas consultas por chave.

### SICAF (Compras.gov.br, dados abertos)
- `fornecedores`: p50 242 → 2.185 ms (×9,0); `fornecedores-cnpj` 235 → 913 ms (×3,9); `contratos-itens` 1.957 → 8.874 ms (×4,5). Os demais ficaram parecidos.
- Zero erros nas duas.
- **Mudança de esquema com o mesmo código:** `fornecedores`, `fornecedores-cnpj` e `fornecedores-filtro` passaram de 13 para 27 campos.
  - Entraram: `email`, `telefone`, `nomeFantasia`, `statusHabilitacaoGeral`, `socios[]`, `linhasFornecimento[]`.
  - Saíram ou foram renomeados: `habilitadoLicitar` (→ `statusHabilitacaoGeral`?), `naturezaJuridicaId` (→ `naturezaJuridicaCodigoRFB`?).
  - A proporção de CPF na amostra também mudou (5,6% → 28,7%), o que sugere mudança na ordem ou no conteúdo das primeiras páginas.
- `resultados-fornecedor` (12 → 0 registros) e `arp-itens-fornecedor` (2 → 0) responderam 200 sem registros na execução 2.
- **Hipótese:** a API foi alterada entre 22/11 e 24/11 (versão nova publicada), o que também explicaria a lentidão maior de `fornecedores` (resposta com sócios e linhas de fornecimento). Verificar no Swagger/changelog se houver registro.

## Pontos para o relatório
- Estabilidade de interface não é só disponibilidade: o SICAF ficou no ar e sem erros, mas mudou o esquema sem aviso entre duas coletas.
- No PNCP, a falha de `pca-atualizacao` é reproduzível; a de `instrumentos-cobranca` não.
- Limite da comparação: duas medições, horários parecidos, dias diferentes. Os achados de latência indicam variação, não tendência.
