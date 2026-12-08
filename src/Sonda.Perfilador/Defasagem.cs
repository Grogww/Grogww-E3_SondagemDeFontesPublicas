using System.Globalization;
using System.IO.Compression;
using System.Text;

namespace Sonda.Perfilador;

/// <summary>
/// Defasagem de atualização: quanto o dado mais recente que a fonte entregava estava atrás da coleta.
/// Defasagem = início da execução − maior data do campo de atualização (ou de referência) dos registros.
/// Campo com só data (sem hora): defasagem em dias inteiros entre as datas. Datas posteriores ao
/// início da execução são contadas à parte e ficam fora do máximo.
/// Nenhum valor de registro é gravado, só a maior data de cada campo.
/// </summary>
public static class Defasagem
{
    private static readonly NumberFormatInfo Br = new() { NumberDecimalSeparator = ",", NumberGroupSeparator = "" };

    public sealed class Linha(string fonte, string execucao, int? rodada, string endpoint, string campo, string nota, DateTimeOffset coleta)
    {
        public string Fonte = fonte, Execucao = execucao, Endpoint = endpoint, Campo = campo, Nota = nota;
        public int? Rodada = rodada;
        public DateTime Coleta = coleta.DateTime; // hora local da coleta (-03:00), como as datas das fontes
        public long Datas, NaoDatas, Posteriores;
        public DateTime? MaisRecente;
        public bool ComHora;

        public void Somar(string? valor)
        {
            if (valor is null) return;
            if (!TentarData(valor, out var d, out var comHora)) { NaoDatas++; return; }
            Datas++;
            if (comHora ? d > Coleta : d.Date > Coleta.Date) { Posteriores++; return; }
            if (MaisRecente is null || d > MaisRecente) { MaisRecente = d; ComHora = comHora; }
        }

        /// <summary>Dias entre a data mais recente e a coleta; inteiro quando a data não tem hora.</summary>
        public double? Dias => MaisRecente is not { } m ? null
            : ComHora ? (Coleta - m).TotalDays : (Coleta.Date - m.Date).Days;
    }

    public static List<Linha> Calcular(string pastaDados, List<PerfilExecucao> execucoes)
    {
        var linhas = new List<Linha>();
        foreach (var e in execucoes.Where(x => x.Papel.Principal))
        {
            var pasta = Path.Combine(pastaDados, e.Fonte, e.Id);
            var bruto = Path.Combine(pasta, "bruto");
            var coleta = e.Segmentos[0].Inicio;
            Linha Nova(string ep, string campo, string nota)
            {
                var l = new Linha(e.Fonte, e.Id, e.Rodada, ep, campo, nota, coleta);
                linhas.Add(l);
                return l;
            }
            void DoBruto(string ep, string campo, string nota)
            {
                if (!File.Exists(Path.Combine(bruto, ep + ".jsonl"))) return;
                var l = Nova(ep, campo, nota);
                foreach (var r in Qualidade.Registros(bruto, ep)) l.Somar(Qualidade.Texto(r, campo));
            }

            switch (e.Fonte)
            {
                case "pncp":
                    // Endpoints de contratações, contratos e atas; tabelas de domínio e órgãos ficam de fora.
                    // Nos endpoints "-atualizacao" a janela consultada limita a data máxima: valem os demais.
                    foreach (var ep in EndpointsBruto(bruto).Where(x => !x.StartsWith("dominio-") && !x.StartsWith("orgao") && x != "swagger"))
                    {
                        DoBruto(ep, "dataAtualizacaoGlobal", "última atualização do registro ou de seus filhos");
                        DoBruto(ep, "dataAtualizacao", "última atualização do registro");
                    }
                    break;

                case "portal-transparencia":
                    foreach (var ep in EndpointsBruto(bruto).Where(x => x.StartsWith("ceis") || x.StartsWith("cnep") || x.StartsWith("cepim")))
                        DoBruto(ep, "dataReferencia", "data de referência da carga do cadastro");
                    break;

                case "transparencia-sc":
                    DoBruto("api-processo-carga", "status.DESPESA.dataexecucao", "execução da última carga da despesa");
                    break;

                case "cnpj":
                    {
                        // Estabelecimentos (sem cabeçalho): data_situacao_cadastral é a coluna 7 e
                        // data_inicio_atividade a 11 (cnpj-metadados.pdf, p. 2), em AAAAMMDD.
                        var arquivos = Directory.Exists(Path.Combine(pasta, "arquivos"))
                            ? Directory.EnumerateFiles(Path.Combine(pasta, "arquivos"), "Estabelecimentos*.zip", SearchOption.AllDirectories).Order().ToList()
                            : [];
                        if (arquivos.Count == 0) break;
                        var sit = Nova("estabelecimentos", "data_situacao_cadastral", "evento cadastral mais recente no dump amostrado");
                        var ini = Nova("estabelecimentos", "data_inicio_atividade", "abertura mais recente no dump amostrado");
                        foreach (var arquivo in arquivos)
                        {
                            using var zip = ZipFile.OpenRead(arquivo);
                            foreach (var entrada in zip.Entries.Where(x => x.Name.Length > 0))
                            {
                                using var leitor = new StreamReader(entrada.Open(), Encoding.Latin1);
                                foreach (var linha in PerfilCampos.LinhasCsv(leitor, ';'))
                                {
                                    if (linha.Count == 1 && linha[0].Length == 0) continue;
                                    sit.Somar(Coluna(linha, 6));
                                    ini.Somar(Coluna(linha, 10));
                                }
                            }
                        }
                    }
                    break;
            }
        }
        return linhas;
    }

    public static void Gravar(string caminho, List<Linha> linhas)
    {
        var sb = new StringBuilder().AppendLine("fonte;execucao;rodada;endpoint;campo;nota;coleta;valores_data;valores_nao_data;posteriores_coleta;mais_recente;granularidade;defasagem_dias");
        foreach (var l in linhas)
            sb.AppendLine(string.Join(";", new[]
            {
                l.Fonte, l.Execucao, l.Rodada?.ToString() ?? "", l.Endpoint, l.Campo, l.Nota,
                l.Coleta.ToString("yyyy-MM-dd HH:mm:ss"), l.Datas.ToString(), l.NaoDatas.ToString(), l.Posteriores.ToString(),
                Formatar(l), l.MaisRecente is null ? "" : l.ComHora ? "data e hora" : "data", Dias(l) ?? "",
            }.Select(s => s.IndexOfAny([';', '"']) >= 0 ? "\"" + s.Replace("\"", "\"\"") + "\"" : s)));
        File.WriteAllText(caminho, sb.ToString(), new UTF8Encoding(true));
    }

    /// <summary>Por fonte e execução, a linha com a data mais recente (a menor defasagem).</summary>
    public static IEnumerable<Linha> PorExecucao(List<Linha> linhas) =>
        linhas.Where(l => l.MaisRecente is not null)
            .GroupBy(l => (l.Fonte, l.Execucao))
            .Select(g => g.OrderBy(l => l.Dias).ThenBy(l => l.Endpoint).First());

    internal static string Formatar(Linha l) =>
        l.MaisRecente is not { } m ? "" : l.ComHora ? m.ToString("yyyy-MM-dd HH:mm") : m.ToString("yyyy-MM-dd");

    internal static string? Dias(Linha l) => l.Dias?.ToString(l.ComHora ? "0.0" : "0", Br);

    private static IEnumerable<string> EndpointsBruto(string bruto) =>
        Directory.Exists(bruto) ? Directory.EnumerateFiles(bruto, "*.jsonl").Select(Path.GetFileNameWithoutExtension).Order()! : [];

    private static string? Coluna(List<string> linha, int i) =>
        i < linha.Count && linha[i].Trim() is { Length: > 0 } s ? s : null;

    /// <summary>ISO com hora, ISO só data, dd/MM/yyyy ou AAAAMMDD (CNPJ). "0" e "00000000" não são datas.</summary>
    private static bool TentarData(string s, out DateTime d, out bool comHora)
    {
        s = s.Trim();
        string[] comH = ["yyyy-MM-dd'T'HH:mm:ss", "yyyy-MM-dd'T'HH:mm:ss.FFFFFFF", "yyyy-MM-dd HH:mm:ss", "dd/MM/yyyy HH:mm:ss"];
        string[] semH = ["yyyy-MM-dd", "dd/MM/yyyy", "yyyyMMdd"];
        comHora = DateTime.TryParseExact(s, comH, CultureInfo.InvariantCulture, DateTimeStyles.None, out d);
        return comHora || DateTime.TryParseExact(s, semH, CultureInfo.InvariantCulture, DateTimeStyles.None, out d);
    }
}
