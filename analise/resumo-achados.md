# Resumo dos achados da sondagem (Etapa 3)

Seis fontes sondadas (9 fichas da E2), em duas rodadas: 909 requisições na execução 1 e 915 na execução 2. Detalhes em `perfis/resumo.md`, `analise/comparacao-execucoes.md` e `analise/divergencias.md`.

## Execuções e código

| Rodada | Data e horário | Commit do código |
|---|---|---|
| Execução 1 | domingo, 22/11/2026, 22h23–23h25 (Transparência SC: segunda-feira, 23/11/2026, 21h50) | `6151cb7`; PNCP em `6fddfe4` (limite de 20/min após o 429); Transparência SC em `4e192f4` (API interna) |
| Execução 2 | terça-feira, 24/11/2026, 22h02–23h17 | `f7bedc7` com alterações pendentes, commitadas em `e7ff0cc` logo após a rodada (só a sonda do CNPJ e o perfilador mudaram) |
| Perfis | 08/12/2026, gerados sem acesso à rede a partir de `dados/` | `7c7800c` (perfilador) |

Os dados brutos (`dados/`) ficam só na máquina local, fora do git (LGPD).

**Amostra** (primeiras páginas, janelas de data e arquivos escolhidos, não aleatória; % sobre o total que a fonte informa, execução 2):
- **PNCP:** 10–39% de cada janela de datas (ex.: contratações de SC em ago/2026, 2.273 de 7.893); `atas`, 0,3%.
- **SICAF:** cadastro de fornecedores, 22.500 de 1.141.637 (2,0%); unidades (`uasg`) de SC, 100%.
- **Portal da Transparência:** a API não informa o total; CEIS/CNEP nacionais limitados a 300 registros; CEPIM de SC e CEIS de 2026, completos.
- **CNPJ:** um arquivo de cada tipo (`Empresas1` é 1 de 10 partes, ~5,6% do tamanho).
- **Transparência SC:** 5 meses de despesa de 190 (2011–2026), cada um completo.

## 1. Operacionalização

| Fonte | Acesso real | Achado principal |
|---|---|---|
| Portal da Transparência (CEIS, CNEP, CEPIM) | API REST com chave | Estável: 0 erros nas duas rodadas, p50 ~100 ms, a 240 req/min (limite declarado: 400/min) |
| PNCP | API REST aberta | 429 a ~36 req/min sem limite documentado, o que obrigou a rodar a 12/min (50–57 min por rodada). p95 de 0,9 s para 8,8 s entre as rodadas. `pca-atualizacao` deu 500 nas duas rodadas; `instrumentos-cobranca`, só na 2ª |
| SICAF (Compras.gov.br) | API REST aberta | 0 erros, mas o esquema de `fornecedores` passou de 13 para 27 campos entre 22/11 e 24/11, sem aviso. p50 de 251 para 977 ms |
| Dados Abertos de CNPJ | Arquivos no Repositório de arquivos da Receita Federal | As listagens voltam 200 sem a lista de arquivos. O download só funcionou pelo endereço WebDAV, que não está documentado. A amostra teve 4,49 mi empresas e 4,75 mi estabelecimentos (18 s e 81 s) |
| Transparência SC | API interna do portal | As páginas de consulta são rotas de SPA (404 em acesso direto). Os dados vieram de uma API interna não documentada, com `x-ratelimit-limit: 300`. Foram 205.284 registros de despesa |
| CNDT | Só consulta web | Não há acesso automatizável: a certidão é emitida uma a uma. Só as páginas foram sondadas |

## 2. Qualidade dos dados

- **Consistência:** 0 violações em todas as regras verificadas (61 verificações em `perfis/qualidade.csv`):
  - modalidade e vigência no PNCP;
  - datas e tipo de CPF/CNPJ no CEIS/CNEP;
  - vigência e exclusão no SICAF;
  - pago ≤ liquidado ≤ empenhado em SC;
  - situação cadastral no CNPJ.
- **Completude:**
  - CNEP: `orgaoSancionador.siglaUf` vazio em 43% (exec. 1) e 47% (exec. 2) da listagem; `dataFimSancao` preenchida em só 6,7% e 6,3%.
  - PNCP: os campos de subcontratação nunca vêm preenchidos; `compra-item-resultados` veio sem UF do fornecedor em 76,9% dos registros.
- **Defasagem** (coleta − data mais recente entregue):
  - PNCP: ~0 dias;
  - CEIS: 3 dias (exec. 1) e 0 (exec. 2);
  - Transparência SC: 7,8 e 8,8 dias, contra atualização "diária";
  - CNPJ: 45 dias (dump mensal).
- **Recorte por SC:**
  - funciona por campo no PNCP (filtro na origem), no SICAF e nos Estabelecimentos do CNPJ;
  - Empresas do CNPJ só entram por junção com Estabelecimentos;
  - no CEIS/CNEP, a UF é a do órgão sancionador, não a da empresa;
  - o CEPIM não tem UF.
  
  As amostras não são aleatórias, então o % de SC descreve a amostra e não a base.
- **Estabilidade:** duas rodadas não bastam para separar variação da fonte de variação do momento. As diferenças de latência indicam variação, não tendência.

## 3. Pontos futuros

- Repetir as rodadas em dias e horários variados para medir estabilidade com base estatística.
- Monitorar o esquema do SICAF e as falhas do PNCP (`pca-atualizacao`) antes de depender deles numa coleta contínua.
- CNPJ: processar o dump completo para a junção Empresas × Estabelecimentos e acompanhar a dependência do endereço WebDAV.
- Transparência SC: a API interna pode mudar sem aviso; vale buscar um canal oficial ou um acordo com o órgão.
- CEIS/CNEP: para saber a UF da empresa sancionada, é preciso cruzar o CNPJ do sancionado com a base de CNPJ.
- CNDT: fora da coleta automatizada; só entra como verificação pontual, por empresa.
