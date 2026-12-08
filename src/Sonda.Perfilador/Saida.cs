using System.Globalization;
using System.Text;

namespace Sonda.Perfilador;

/// <summary>
/// Grava os agregados em CSV (UTF-8 com BOM, separador ';', vírgula decimal: abre direto no
/// Excel em pt-BR) e um resumo.md. Nenhum valor de registro é gravado, só nomes de campos e contagens.
/// Execuções que não são "principal" (ex.: evidencia-429) aparecem em execucoes.csv e
/// limite-429.csv, mas ficam fora de endpoints, recorte-sc, campos e dos números das rodadas.
/// </summary>
public static class Saida
{
    // Com InvariantGlobalization não há cultura pt-BR: só a vírgula decimal, sem separador de milhar.
    private static readonly NumberFormatInfo Br = new() { NumberDecimalSeparator = ",", NumberGroupSeparator = "" };
    private static readonly UTF8Encoding Utf8Bom = new(true);

    public static void Gravar(string pasta, List<PerfilExecucao> execucoes, RegrasPerfil regras, List<Defasagem.Linha> defasagem)
    {
        var principais = execucoes.Where(e => e.Papel.Principal).ToList();
        GravarExecucoes(Path.Combine(pasta, "execucoes.csv"), execucoes);
        GravarEndpoints(Path.Combine(pasta, "endpoints.csv"), principais);
        Gravar429(Path.Combine(pasta, "limite-429.csv"), execucoes);
        GravarRecorte(Path.Combine(pasta, "recorte-sc.csv"), principais);
        GravarCampos(Path.Combine(pasta, "campos.csv"), principais);
        GravarComparacao(Path.Combine(pasta, "comparacao.csv"), principais);
        GravarResumo(Path.Combine(pasta, "resumo.md"), execucoes, regras, defasagem);
    }

    // ---------- CSV ----------

    private static void GravarExecucoes(string caminho, List<PerfilExecucao> execucoes)
    {
        var csv = new Csv("fonte", "execucao", "rodada", "papel", "nota", "situacao", "segmentos", "commit", "commit_sujo",
            "inicio", "fim", "duracao_min", "tentativas", "requisicoes", "limite_declarado_min", "ritmo_configurado_min",
            "ritmo_observado_min", "headers_limite", "respostas_429");
        foreach (var e in execucoes)
        {
            var ultimo = e.Segmentos[^1];
            csv.Linha(e.Fonte, e.Id, e.Rodada, e.Papel.Papel, e.Papel.Nota, ultimo.Situacao, e.Segmentos.Count, Commits(e, false),
                e.Segmentos.Any(s => s.CommitSujo) ? "sim" : "não",
                e.Segmentos[0].Inicio.ToString("yyyy-MM-dd HH:mm:ss"), ultimo.Fim?.ToString("yyyy-MM-dd HH:mm:ss"),
                Num(Duracao(e)), e.Tentativas.Count, e.Endpoints.Values.Sum(m => m.Requisicoes),
                Num(e.LimitePorMinuto), Num(e.RitmoConfigurado), Num(e.RitmoObservado),
                string.Join(" ", e.HeadersLimite), e.Eventos429.Count);
        }
        csv.Salvar(caminho);
    }

    private static void GravarEndpoints(string caminho, List<PerfilExecucao> execucoes)
    {
        var csv = new Csv("fonte", "execucao", "rodada", "endpoint", "requisicoes", "tentativas", "retentativas", "status",
            "ok", "vazio", "sem_conteudo", "erro_4xx", "erro_5xx", "falha_rede", "limite_429", "taxa_erro_pct", "taxa_vazio_pct",
            "latencia_p50_ms", "latencia_p95_ms", "latencia_max_ms", "ttfb_p50_ms", "ttfb_p95_ms", "bytes", "erros");
        foreach (var e in execucoes)
        foreach (var m in e.Endpoints.Values.OrderBy(x => x.Endpoint))
        {
            csv.Linha(e.Fonte, e.Id, e.Rodada, m.Endpoint, m.Requisicoes, m.Tentativas, m.Retentativas, Status(m),
                m.PorDesfecho[Desfecho.Ok], m.PorDesfecho[Desfecho.Vazio], m.PorDesfecho[Desfecho.SemConteudo],
                m.PorDesfecho[Desfecho.Erro4xx], m.PorDesfecho[Desfecho.Erro5xx], m.PorDesfecho[Desfecho.FalhaRede],
                m.PorDesfecho[Desfecho.Limite429], Pct(m.TaxaErro), Pct(m.TaxaVazio),
                Num(PerfilRequisicoes.Percentil(m.Latencias, 0.5)), Num(PerfilRequisicoes.Percentil(m.Latencias, 0.95)),
                Num(m.Latencias.Count == 0 ? null : m.Latencias.Max()),
                Num(PerfilRequisicoes.Percentil(m.Ttfbs, 0.5)), Num(PerfilRequisicoes.Percentil(m.Ttfbs, 0.95)),
                m.Bytes, string.Join(" | ", m.Erros));
        }
        csv.Salvar(caminho);
    }

    private static void Gravar429(string caminho, List<PerfilExecucao> execucoes)
    {
        var csv = new Csv("fonte", "execucao", "rodada", "papel", "endpoint", "chave", "ordem_tentativa", "segundos_desde_inicio",
            "tentativas_ultimos_60s", "ritmo_configurado_min", "retry_after", "headers_limite");
        foreach (var e in execucoes)
        foreach (var ev in e.Eventos429)
            csv.Linha(e.Fonte, e.Id, e.Rodada, e.Papel.Papel, ev.Endpoint, ev.Chave, ev.Ordem, Num(ev.SegundosDesdeInicio),
                ev.TentativasUltimos60s, Num(e.RitmoConfigurado), ev.RetryAfter, ev.HeadersLimite);
        csv.Salvar(caminho);
    }

    private static void GravarRecorte(string caminho, List<PerfilExecucao> execucoes)
    {
        var csv = new Csv("fonte", "execucao", "rodada", "endpoint", "recorte", "campo_uf", "nota", "respostas_com_registros",
            "respostas_sem_registros", "respostas_nao_json", "arquivos_lidos", "linhas_malformadas", "registros",
            "registros_com_uf", "registros_sem_uf", "pct_sem_uf", "registros_sc", "pct_sc_sobre_com_uf",
            "registros_outra_uf", "outras_ufs", "registros_filtro_origem", "pct_sc_no_filtro_origem");
        foreach (var e in execucoes)
        foreach (var p in e.Campos.PorEndpoint.Values.OrderBy(x => x.Endpoint))
        {
            var porCampo = p.PorRegistro;
            var conferivel = p.Recorte.Recorte == "campo" && p.RegistrosFiltroOrigem > 0;
            csv.Linha(e.Fonte, e.Id, e.Rodada, p.Endpoint, p.Recorte.Recorte, p.Recorte.CampoUf, p.Recorte.Nota,
                p.RespostasComRegistros, p.RespostasSemRegistros, p.RespostasNaoJson, p.ArquivosLidos, p.LinhasMalformadas,
                p.Registros, p.ContaSc ? p.RegistrosComUf : null, porCampo ? p.RegistrosSemUf : null, Pct(p.FracaoSemUf),
                p.ContaSc ? p.RegistrosSc : null, Pct(p.FracaoSc),
                porCampo ? p.RegistrosOutraUf : null, string.Join(" ", p.OutrasUfs), p.RegistrosFiltroOrigem,
                conferivel ? Pct(Razao(p.ScFiltroOrigem, p.RegistrosFiltroOrigem)) : null);
        }
        csv.Salvar(caminho);
    }

    private static void GravarCampos(string caminho, List<PerfilExecucao> execucoes)
    {
        var csv = new Csv("fonte", "execucao", "rodada", "endpoint", "campo", "tipos", "registros", "preenchido", "marcador",
            "vazio", "nulo", "ausente", "pct_preenchido", "registros_sc", "preenchido_sc", "pct_preenchido_sc");
        foreach (var e in execucoes)
        foreach (var p in e.Campos.PorEndpoint.Values.OrderBy(x => x.Endpoint))
        foreach (var (campo, c) in p.Campos.OrderBy(x => x.Key, StringComparer.Ordinal))
        {
            var ausente = p.Registros - c.Total.Sum();
            csv.Linha(e.Fonte, e.Id, e.Rodada, p.Endpoint, campo, string.Join(" ", c.Tipos), p.Registros,
                c.Total[(int)Estado.Preenchido], c.Total[(int)Estado.Marcador], c.Total[(int)Estado.Vazio],
                c.Total[(int)Estado.Nulo], ausente, Pct(Razao(c.Total[(int)Estado.Preenchido], p.Registros)),
                p.ContaSc ? p.RegistrosSc : null, p.ContaSc ? c.Sc[(int)Estado.Preenchido] : null,
                p.ContaSc ? Pct(Razao(c.Sc[(int)Estado.Preenchido], p.RegistrosSc)) : null);
        }
        csv.Salvar(caminho);
    }

    // ---------- comparação entre execuções ----------
    // Só fatos: os números das duas rodadas lado a lado, sem limiar nem rótulo de estável/instável.

    /// <summary>Pares (execução 1, execução 2) por fonte, entre as execuções principais.</summary>
    private static List<(PerfilExecucao A, PerfilExecucao B)> Pares(List<PerfilExecucao> principais) =>
        principais.GroupBy(e => e.Fonte).OrderBy(g => g.Key)
            .Select(g => (A: g.FirstOrDefault(e => e.Rodada == 1), B: g.FirstOrDefault(e => e.Rodada == 2)))
            .Where(p => p.A is not null && p.B is not null)
            .Select(p => (p.A!, p.B!)).ToList();

    private static void GravarComparacao(string caminho, List<PerfilExecucao> principais)
    {
        var csv = new Csv("fonte", "endpoint", "execucao_1", "execucao_2", "inicio_1", "inicio_2", "status_1", "status_2",
            "requisicoes_1", "requisicoes_2", "erros_1", "erros_2", "retentativas_1", "retentativas_2",
            "latencia_p50_ms_1", "latencia_p50_ms_2", "razao_p50", "latencia_p95_ms_1", "latencia_p95_ms_2", "razao_p95",
            "campos_1", "campos_2", "registros_1", "registros_2");
        foreach (var (a, b) in Pares(principais))
        foreach (var ep in a.Endpoints.Keys.Union(b.Endpoints.Keys).Order(StringComparer.Ordinal))
        {
            var ma = a.Endpoints.GetValueOrDefault(ep);
            var mb = b.Endpoints.GetValueOrDefault(ep);
            var ca = a.Campos.PorEndpoint.GetValueOrDefault(ep);
            var cb = b.Campos.PorEndpoint.GetValueOrDefault(ep);
            double? p50a = P(ma, 0.5), p50b = P(mb, 0.5), p95a = P(ma, 0.95), p95b = P(mb, 0.95);
            csv.Linha(a.Fonte, ep, a.Id, b.Id, Inicio(a), Inicio(b), ma is null ? null : Status(ma), mb is null ? null : Status(mb),
                ma?.Requisicoes, mb?.Requisicoes, ma?.Falhas, mb?.Falhas, ma?.Retentativas, mb?.Retentativas,
                Num(p50a), Num(p50b), Fator(p50a, p50b), Num(p95a), Num(p95b), Fator(p95a, p95b),
                ca?.Campos.Count, cb?.Campos.Count, ca?.Registros, cb?.Registros);
        }
        csv.Salvar(caminho);
    }

    private static void ResumoComparacao(StringBuilder md, List<PerfilExecucao> principais)
    {
        var pares = Pares(principais);
        if (pares.Count == 0) return;
        md.AppendLine("## Comparação entre as execuções 1 e 2");
        md.AppendLine();
        md.AppendLine("Números das duas execuções lado a lado; *×* é a razão execução 2 ÷ execução 1. Sem limiar nem julgamento de estabilidade: a leitura fica na análise. Detalhe por endpoint em `comparacao.csv`.");
        md.AppendLine();
        md.AppendLine("| Fonte | Início 1 | Início 2 | Duração (min) | Ritmo observado (/min) | Retentativas | Taxa de erro | p50 (ms) | p95 (ms) |");
        md.AppendLine("|---|---|---|---|---|---|---|---|---|");
        foreach (var (a, b) in pares)
        {
            var la = a.Endpoints.Values.SelectMany(m => m.Latencias).ToList();
            var lb = b.Endpoints.Values.SelectMany(m => m.Latencias).ToList();
            double? p50a = PerfilRequisicoes.Percentil(la, 0.5), p50b = PerfilRequisicoes.Percentil(lb, 0.5);
            double? p95a = PerfilRequisicoes.Percentil(la, 0.95), p95b = PerfilRequisicoes.Percentil(lb, 0.95);
            md.AppendLine($"| {a.Fonte} | {Inicio(a)} | {Inicio(b)} | {Num(Duracao(a))} → {Num(Duracao(b))} | {Num(a.RitmoObservado)} → {Num(b.RitmoObservado)} | {a.Endpoints.Values.Sum(m => m.Retentativas)} → {b.Endpoints.Values.Sum(m => m.Retentativas)} | {Pct(TaxaErro(a))}% → {Pct(TaxaErro(b))}% | {Num(p50a)} → {Num(p50b)} ({Fator(p50a, p50b)}) | {Num(p95a)} → {Num(p95b)} ({Fator(p95a, p95b)}) |");
        }
        md.AppendLine();

        md.AppendLine("**O que mudou entre as execuções** (endpoints com mudança nos códigos de status, nos campos ou com registros zerados):");
        md.AppendLine();
        var algum = false;
        foreach (var (a, b) in pares)
        foreach (var ep in a.Endpoints.Keys.Union(b.Endpoints.Keys).Order(StringComparer.Ordinal))
        {
            var mudancas = new List<string>();
            var ma = a.Endpoints.GetValueOrDefault(ep);
            var mb = b.Endpoints.GetValueOrDefault(ep);
            if (ma is null || mb is null) mudancas.Add($"presente só na execução {(ma is null ? 2 : 1)}");
            else if (!ma.PorStatus.Keys.SequenceEqual(mb.PorStatus.Keys))
                mudancas.Add($"status {Status(ma)} → {Status(mb)}");

            var ca = a.Campos.PorEndpoint.GetValueOrDefault(ep);
            var cb = b.Campos.PorEndpoint.GetValueOrDefault(ep);
            long ra = ca?.Registros ?? 0, rb = cb?.Registros ?? 0;
            if ((ra > 0) != (rb > 0)) mudancas.Add($"registros {ra} → {rb}");
            else if (ra > 0 && rb > 0)
            {
                var novos = cb!.Campos.Keys.Except(ca!.Campos.Keys).Order(StringComparer.Ordinal).ToList();
                var saiu = ca.Campos.Keys.Except(cb.Campos.Keys).Order(StringComparer.Ordinal).ToList();
                if (novos.Count + saiu.Count > 0)
                    mudancas.Add($"campos {ca.Campos.Count} → {cb.Campos.Count}"
                        + (novos.Count > 0 ? $"; entraram {Lista(novos)}" : "")
                        + (saiu.Count > 0 ? $"; saíram {Lista(saiu)}" : ""));
            }
            if (mudancas.Count == 0) continue;
            md.AppendLine($"- `{a.Fonte}/{ep}`: {string.Join("; ", mudancas)}.");
            algum = true;
        }
        if (!algum) md.AppendLine("- Nenhuma.");
        md.AppendLine();
    }

    private static double? P(MetricasEndpoint? m, double q) => m is null ? null : PerfilRequisicoes.Percentil(m.Latencias, q);
    private static string? Fator(double? a, double? b) => a is > 0 && b is not null ? "×" + (b.Value / a.Value).ToString("0.0", Br) : null;
    private static double? TaxaErro(PerfilExecucao e) => Razao(e.Endpoints.Values.Sum(m => m.Falhas), e.Endpoints.Values.Sum(m => m.Requisicoes));
    private static readonly string[] DiasSemana = ["dom", "seg", "ter", "qua", "qui", "sex", "sáb"];
    private static string Inicio(PerfilExecucao e) =>
        $"{DiasSemana[(int)e.Segmentos[0].Inicio.DayOfWeek]} {e.Segmentos[0].Inicio:dd/MM HH:mm}";
    private static string Lista(List<string> xs) =>
        string.Join(", ", xs.Take(10).Select(x => $"`{x}`")) + (xs.Count > 10 ? $" (+{xs.Count - 10})" : "");

    // ---------- resumo.md ----------

    private static void GravarResumo(string caminho, List<PerfilExecucao> execucoes, RegrasPerfil regras, List<Defasagem.Linha> defasagem)
    {
        var uf = regras.Uf;
        var principais = execucoes.Where(e => e.Papel.Principal).ToList();
        var md = new StringBuilder();
        md.AppendLine("# Perfil das execuções da sondagem");
        md.AppendLine();
        md.AppendLine($"Gerado em {DateTime.Now:yyyy-MM-dd HH:mm} a partir de `dados/`, sem acesso à rede. Detalhes completos nos CSV desta pasta.");
        md.AppendLine();
        md.AppendLine("**Como ler:**");
        md.AppendLine("- **Requisição** é a tentativa final de cada chamada; repetições por 5xx ou timeout aparecem em *retentativas*.");
        md.AppendLine("- **Vazio** é resposta sem dados sinalizada pela fonte: 204, ou o status listado em `config/perfil.json` (ex.: 404 \"Não há contrato publicado\" no PNCP). Não conta como erro.");
        md.AppendLine("- **Sem conteúdo** é resposta 2xx que não traz o que se esperava, como uma página \"casca\" montada por script. Não conta como OK nem como erro.");
        md.AppendLine("- **Taxa de erro** = (4xx não vazios + 5xx + falhas de rede + 429) ÷ requisições.");
        md.AppendLine("- **p50/p95** da latência total (até o fim do corpo) de todas as tentativas com resposta HTTP, por interpolação linear (igual ao PERCENTIL.INC). Em downloads, a latência inclui a transferência do arquivo.");
        md.AppendLine($"- **Preenchido** = valor não nulo, não vazio e diferente dos marcadores ({string.Join(", ", regras.Marcadores.Select(x => $"\"{x}\""))}). Em listas, o registro conta como preenchido se algum elemento tiver valor.");
        md.AppendLine($"- **% {uf}** é calculado sobre os registros **com UF**. *Sem UF* são registros em que o campo de UF veio nulo ou vazio, o que também é um achado de completude. Quando todos vêm sem UF, o % fica \"—\". A *nota* de cada endpoint diz a que UF o campo se refere.");
        md.AppendLine("- No recorte por **junção** (ex.: Empresas do CNPJ, sem UF própria), o registro é de SC quando a chave aparece em algum registro de SC do endpoint ligado; *sem UF* são as chaves que não aparecem nele.");
        md.AppendLine($"- **% {uf} não estima a participação de {uf} na base.** As amostras não são aleatórias: vêm das primeiras páginas, de janelas de data e de filtros escolhidos na sondagem. O % descreve a amostra coletada; serve para saber se o recorte por UF funciona, não para medir o peso de {uf} na fonte.");
        md.AppendLine("- **Sem UF de Empresas do CNPJ não é falta de preenchimento.** O arquivo de Empresas não tem UF; ela vem da junção com o de Estabelecimentos, e só uma parte de cada um foi baixada. *Sem UF* são as empresas cujo estabelecimento está em outra parte, por isso o número é alto e o de SC é baixo.");
        md.AppendLine("- **No CEIS/CNEP a UF é a do órgão sancionador**, não a da empresa sancionada. Uma sanção \"de SC\" foi aplicada por um órgão de SC; a empresa pode ser de qualquer estado, e uma empresa de SC sancionada por órgão federal ou de outro estado não entra como SC.");
        md.AppendLine("- **Defasagem** = início da execução − data mais recente que a fonte entregava (campo de atualização ou de referência de cada fonte). Campo só com data: dias inteiros. Datas posteriores à coleta ficam de fora do máximo e são contadas à parte. Detalhe por endpoint e campo em `defasagem.csv`.");
        md.AppendLine("- Execuções marcadas como **evidência de 429** em `config/perfil.json` aparecem só na seção de limite de acessos, e as marcadas como **evidência** só na lista de evidências; ambas ficam fora dos números das rodadas.");
        md.AppendLine();

        // Visão geral por rodada
        foreach (var grupo in principais.GroupBy(e => e.Rodada).OrderBy(g => g.Key ?? int.MaxValue))
        {
            md.AppendLine(grupo.Key is { } r ? $"## Execução {r}: visão geral" : "## Execuções fora de rodada: visão geral");
            md.AppendLine();
            if (regras.Rodadas.FirstOrDefault(x => x.Numero == grupo.Key)?.Nota is { } notaRodada)
            {
                md.AppendLine($"*Nota:* {notaRodada}");
                md.AppendLine();
            }
            md.AppendLine($"| Fonte | Execução | Situação | Req. | OK | Vazio | Sem conteúdo | Erro | Taxa de erro | p50 (ms) | p95 (ms) | Registros | {uf} | Sem UF |");
            md.AppendLine("|---|---|---|--:|--:|--:|--:|--:|--:|--:|--:|--:|--:|--:|");
            foreach (var e in grupo.OrderBy(x => x.Fonte))
            {
                var ms = e.Endpoints.Values;
                var req = ms.Sum(m => m.Requisicoes);
                var lat = ms.SelectMany(m => m.Latencias).ToList();
                var ps = e.Campos.PorEndpoint.Values;
                var falhas = ms.Sum(m => m.Falhas);
                md.AppendLine($"| {e.Fonte} | {e.Id} | {e.Segmentos[^1].Situacao} | {req} | {Soma(ms, Desfecho.Ok)} | {Soma(ms, Desfecho.Vazio)} | {Soma(ms, Desfecho.SemConteudo)} | {falhas} | {Pct(Razao(falhas, req))}% | {Num(PerfilRequisicoes.Percentil(lat, 0.5))} | {Num(PerfilRequisicoes.Percentil(lat, 0.95))} | {ps.Sum(p => p.Registros)} | {ps.Where(p => p.ContaSc).Sum(p => p.RegistrosSc)} | {ps.Where(p => p.PorRegistro).Sum(p => p.RegistrosSemUf)} |");
            }
            md.AppendLine();
            md.AppendLine($"*Registros*, *{uf}* e *Sem UF* somam todos os endpoints, inclusive detalhes que repetem registros das listas; por endpoint, veja as seções de cada fonte.");
            md.AppendLine();
        }

        // Defasagem de atualização
        var porExec = Defasagem.PorExecucao(defasagem).OrderBy(l => l.Fonte).ThenBy(l => l.Rodada).ToList();
        if (porExec.Count > 0)
        {
            md.AppendLine("## Defasagem de atualização");
            md.AppendLine();
            md.AppendLine("| Fonte | Execução | Rodada | Coleta | Data mais recente | Onde | Defasagem (dias) | Posteriores à coleta |");
            md.AppendLine("|---|---|--:|---|---|---|--:|--:|");
            foreach (var l in porExec)
            {
                var posteriores = defasagem.Where(x => x.Fonte == l.Fonte && x.Execucao == l.Execucao).Sum(x => x.Posteriores);
                md.AppendLine($"| {l.Fonte} | {l.Execucao} | {l.Rodada} | {l.Coleta:yyyy-MM-dd HH:mm} | {Defasagem.Formatar(l)} | `{l.Endpoint}.{l.Campo}` ({l.Nota}) | {Defasagem.Dias(l)} | {posteriores} |");
            }
            md.AppendLine();
            md.AppendLine("*Onde* é o endpoint e campo com a data mais recente da execução; os demais estão em `defasagem.csv`.");
            md.AppendLine();
        }

        ResumoComparacao(md, principais);

        // Execuções guardadas como evidência (sem 429): fora dos números, mas registradas.
        var evidencias = execucoes.Where(e => !e.Papel.Principal && e.Eventos429.Count == 0).ToList();
        if (evidencias.Count > 0)
        {
            md.AppendLine("## Execuções guardadas como evidência");
            md.AppendLine();
            foreach (var e in evidencias)
                md.AppendLine($"- `{e.Fonte}/{e.Id}` ({e.Papel.Papel}): {e.Papel.Nota ?? "sem nota"}.");
            md.AppendLine();
        }

        // Limite de acessos
        md.AppendLine("## Limite de acessos (429)");
        md.AppendLine();
        var com429 = execucoes.Where(e => e.Eventos429.Count > 0).ToList();
        if (com429.Count == 0) md.AppendLine("Nenhuma resposta 429 nas execuções perfiladas.");
        else
        {
            md.AppendLine("| Fonte | Execução | Papel | Endpoint | Tentativa | s desde o início | Tentativas nos 60 s anteriores | Ritmo configurado (/min) | Retry-After |");
            md.AppendLine("|---|---|---|---|--:|--:|--:|--:|---|");
            foreach (var e in com429)
            foreach (var ev in e.Eventos429)
                md.AppendLine($"| {e.Fonte} | {e.Id} | {e.Papel.Papel} | {ev.Endpoint} | {ev.Ordem}ª | {Num(ev.SegundosDesdeInicio)} | {ev.TentativasUltimos60s} | {Num(e.RitmoConfigurado)} | {ev.RetryAfter ?? "ausente"} |");
            md.AppendLine();
            foreach (var e in com429.Where(x => !x.Papel.Principal))
                md.AppendLine($"- `{e.Fonte}/{e.Id}` ({e.Papel.Papel}): {e.Papel.Nota ?? "sem nota"}.");
        }
        var semHeaders = execucoes.All(e => e.HeadersLimite.Count == 0);
        md.AppendLine(semHeaders
            ? "- Nenhuma fonte enviou cabeçalhos de limite (RateLimit-*, X-RateLimit-*, Retry-After)."
            : "- Cabeçalhos de limite: " + string.Join("; ", execucoes.Where(e => e.HeadersLimite.Count > 0).Select(e => $"{e.Fonte}: {string.Join(", ", e.HeadersLimite)}")));
        md.AppendLine();

        // Detalhe de cada execução principal
        foreach (var e in principais)
        {
            var ultimo = e.Segmentos[^1];
            md.AppendLine($"## {e.Fonte} · {e.Id}{(e.Rodada is { } rd ? $" · execução {rd}" : "")}");
            md.AppendLine();
            md.AppendLine($"- Situação: **{ultimo.Situacao}**{(ultimo.Detalhe is null ? "" : $" ({Linha(ultimo.Detalhe)})")} · {e.Segmentos.Count} segmento(s) · commit {Commits(e, true)}");
            md.AppendLine($"- Início {e.Segmentos[0].Inicio:dd/MM/yyyy HH:mm} · duração {Num(Duracao(e))} min · {e.Tentativas.Count} tentativas");
            md.AppendLine($"- Ritmo: limite declarado {(e.LimitePorMinuto is null ? "nenhum (base 60/min)" : Num(e.LimitePorMinuto) + "/min")}, configurado {Num(e.RitmoConfigurado)}/min, observado {Num(e.RitmoObservado)}/min");
            md.AppendLine();

            md.AppendLine("| Endpoint | Req. | OK | Vazio | Sem conteúdo | Erro | Taxa de erro | p50 (ms) | p95 (ms) | Status |");
            md.AppendLine("|---|--:|--:|--:|--:|--:|--:|--:|--:|---|");
            foreach (var m in e.Endpoints.Values.OrderBy(x => x.Endpoint))
                md.AppendLine($"| {m.Endpoint} | {m.Requisicoes} | {m.PorDesfecho[Desfecho.Ok]} | {m.PorDesfecho[Desfecho.Vazio]} | {m.PorDesfecho[Desfecho.SemConteudo]} | {m.Falhas} | {Pct(m.TaxaErro)}% | {Num(PerfilRequisicoes.Percentil(m.Latencias, 0.5))} | {Num(PerfilRequisicoes.Percentil(m.Latencias, 0.95))} | {Status(m)} |");
            var total = e.Endpoints.Values;
            var todas = total.SelectMany(m => m.Latencias).ToList();
            var req = total.Sum(m => m.Requisicoes);
            md.AppendLine($"| **total** | {req} | {Soma(total, Desfecho.Ok)} | {Soma(total, Desfecho.Vazio)} | {Soma(total, Desfecho.SemConteudo)} | {total.Sum(m => m.Falhas)} | {Pct(Razao(total.Sum(m => m.Falhas), req))}% | {Num(PerfilRequisicoes.Percentil(todas, 0.5))} | {Num(PerfilRequisicoes.Percentil(todas, 0.95))} | |");
            md.AppendLine();

            var regrasFonte = regras.DaFonte(e.Fonte);
            foreach (var s in regrasFonte.SemConteudo)
            {
                var afetados = s.Endpoints.Where(ep => e.Endpoints.TryGetValue(ep, out var m) && m.PorDesfecho[Desfecho.SemConteudo] > 0).ToList();
                if (afetados.Count > 0)
                    md.AppendLine($"**Sem conteúdo útil** em {string.Join(", ", afetados.Select(x => $"`{x}`"))}: status 200, mas {s.Nota ?? $"o corpo não contém /{s.Exige}/"}.");
            }
            if (regrasFonte.SemConteudo.Count > 0) md.AppendLine();

            var comRegistros = e.Campos.PorEndpoint.Values.Where(p => p.Registros > 0).OrderBy(p => p.Endpoint).ToList();
            if (comRegistros.Count > 0)
            {
                md.AppendLine($"| Endpoint | Registros | {uf} | Sem UF | % {uf} (com UF) | Recorte | Campos | 100% preenchidos | Nunca preenchidos |");
                md.AppendLine("|---|--:|--:|--:|--:|---|--:|--:|---|");
                foreach (var p in comRegistros)
                {
                    var cheios = p.Campos.Count(c => c.Value.Total[(int)Estado.Preenchido] == p.Registros);
                    var nunca = p.Campos.Where(c => c.Value.Total[(int)Estado.Preenchido] == 0).Select(c => c.Key).OrderBy(x => x, StringComparer.Ordinal).ToList();
                    var nuncaTxt = nunca.Count == 0 ? "—" : string.Join(", ", nunca.Take(8).Select(x => $"`{x}`")) + (nunca.Count > 8 ? $" (+{nunca.Count - 8})" : "");
                    var recorte = p.Recorte.Recorte + (p.Recorte.CampoUf is null ? "" : $" (`{p.Recorte.CampoUf}`)")
                        + (p.Recorte.Juncao is { } j ? $" (`{p.Recorte.CampoChave}` em `{j.Endpoint}.{j.Campo}`)" : "");
                    if (p.Recorte.Recorte == "campo" && p.RegistrosFiltroOrigem > 0)
                        recorte += $"; filtro na origem: {Pct(Razao(p.ScFiltroOrigem, p.RegistrosFiltroOrigem))}% de {uf}";
                    var semUf = p.PorRegistro ? $"{p.RegistrosSemUf} ({Pct(p.FracaoSemUf)}%)" : "—";
                    var pctSc = p.FracaoSc is { } f ? Pct(f) + "%" : "—";
                    md.AppendLine($"| {p.Endpoint} | {p.Registros} | {(p.ContaSc ? p.RegistrosSc : "—")} | {semUf} | {pctSc} | {recorte} | {p.Campos.Count} | {cheios} | {nuncaTxt} |");
                }
                md.AppendLine();
            }
            var semDados = e.Campos.PorEndpoint.Values.Where(p => p.Registros == 0 && p.RespostasNaoJson > 0).Select(p => p.Endpoint).Order().ToList();
            if (semDados.Count > 0)
            {
                md.AppendLine($"Respostas em HTML ou texto, sem registros para perfilar: {string.Join(", ", semDados)}.");
                md.AppendLine();
            }
        }
        File.WriteAllText(caminho, md.ToString(), new UTF8Encoding(false));
    }

    // ---------- auxiliares ----------

    private static double? Duracao(PerfilExecucao e)
    {
        var fim = e.Segmentos[^1].Fim;
        return fim is null ? null : e.Segmentos.Sum(s => s.Fim is { } f ? (f - s.Inicio).TotalMinutes : 0);
    }

    private static string Commits(PerfilExecucao e, bool marcarSujo) => string.Join(marcarSujo ? ", " : " ",
        e.Segmentos.Select(s => s.Commit[..Math.Min(7, s.Commit.Length)] + (marcarSujo && s.CommitSujo ? "*" : "")).Distinct());

    private static int Soma(IEnumerable<MetricasEndpoint> ms, Desfecho d) => ms.Sum(m => m.PorDesfecho[d]);
    private static string Status(MetricasEndpoint m) => string.Join(" ", m.PorStatus.Select(s => $"{(s.Key == 0 ? "sem-resposta" : s.Key)}×{s.Value}"));
    private static double? Razao(double a, double b) => b == 0 ? null : a / b;
    private static string? Pct(double? x) => x is null ? null : (x.Value * 100).ToString("0.0", Br);
    private static string? Num(double? x) => x?.ToString("0.#", Br);
    private static string Linha(string s) => s.Split('\n')[0].Trim();

    private sealed class Csv(params string[] colunas)
    {
        private readonly StringBuilder _sb = new StringBuilder().AppendLine(string.Join(";", colunas));

        public void Linha(params object?[] valores) =>
            _sb.AppendLine(string.Join(";", valores.Select(v => Escapar(v switch
            {
                null => "",
                IFormattable f => f.ToString(null, Br),
                _ => v.ToString() ?? "",
            }))));

        private static string Escapar(string s) =>
            s.IndexOfAny([';', '"', '\n', '\r']) >= 0 ? "\"" + s.Replace("\"", "\"\"") + "\"" : s;

        public void Salvar(string caminho) => File.WriteAllText(caminho, _sb.ToString(), Utf8Bom);
    }
}
