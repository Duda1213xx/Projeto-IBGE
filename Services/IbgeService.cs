using System.Globalization;
using System.Net.Http.Headers;
using System.Text.Json;
using IBGEDataInsights.Models;

namespace IBGEDataInsights.Services;

public class IbgeService
{
    private const string BaseLocalidades = "https://servicodados.ibge.gov.br/api/v1/localidades";
    private const string BaseNomes = "https://servicodados.ibge.gov.br/api/v3/nomes/2022/localidade";
    private readonly HttpClient _httpClient;

    public IbgeService(HttpClient httpClient)
    {
        _httpClient = httpClient;
        _httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("IBGEDataInsights/1.0");
        _httpClient.DefaultRequestHeaders.Accept.Add(
            new MediaTypeWithQualityHeaderValue("application/json"));
    }

    public async Task<List<Localidade>> ObterEstadosAsync(CancellationToken cancellationToken = default)
    {
        var url = $"{BaseLocalidades}/estados?orderBy=nome";
        using var json = await ObterJsonAsync(url, cancellationToken);
        var estados = new List<Localidade>();

        foreach (var item in json.RootElement.EnumerateArray())
        {
            estados.Add(new Localidade
            {
                Id = LerInt(item, "id"),
                Nome = LerString(item, "nome"),
                Sigla = item.TryGetProperty("sigla", out var sigla) ? sigla.GetString() ?? "" : "",
                Tipo = "Estado"
            });
        }

        return estados;
    }

    public async Task<List<Localidade>> ObterMunicipiosAsync(int idEstado, CancellationToken cancellationToken = default)
    {
        var url = $"{BaseLocalidades}/estados/{idEstado}/municipios?orderBy=nome";
        using var json = await ObterJsonAsync(url, cancellationToken);
        var municipios = new List<Localidade>();

        foreach (var item in json.RootElement.EnumerateArray())
        {
            municipios.Add(new Localidade
            {
                Id = LerInt(item, "id"),
                Nome = LerString(item, "nome"),
                Tipo = "Município"
            });
        }

        return municipios;
    }

    public async Task<ResultadoNomes> ObterNomesAsync(int idLocalidade, CancellationToken cancellationToken = default)
    {
        var resultado = new ResultadoNomes();

        // A API v3 do Censo 2022 separa os rankings de prenomes e sobrenomes.
        resultado.Masculinos = await ObterRankingAsync(
            $"{BaseNomes}/{idLocalidade}/ranking/nome?sexo=M", cancellationToken);

        resultado.Femininos = await ObterRankingAsync(
            $"{BaseNomes}/{idLocalidade}/ranking/nome?sexo=F", cancellationToken);

        resultado.Sobrenomes = await ObterRankingAsync(
            $"{BaseNomes}/{idLocalidade}/ranking/sobrenome", cancellationToken);

        return resultado;
    }

    private async Task<List<ItemRanking>> ObterRankingAsync(string url, CancellationToken cancellationToken)
    {
        using var json = await ObterJsonAsync(url, cancellationToken);
        var array = EncontrarArrayDeItens(json.RootElement);
        var itens = new List<ItemRanking>();

        if (array.ValueKind != JsonValueKind.Array)
            return itens;

        var posicao = 1;
        foreach (var item in array.EnumerateArray())
        {
            var nome = LerString(item, "nome");
            if (string.IsNullOrWhiteSpace(nome))
                nome = LerString(item, "sobrenome");

            if (string.IsNullOrWhiteSpace(nome))
                continue;

            var frequencia = LerLong(item, "frequencia");
            var rank = LerInt(item, "rank");
            itens.Add(new ItemRanking
            {
                Nome = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(nome.ToLowerInvariant()),
                Frequencia = frequencia,
                Posicao = rank > 0 ? rank : posicao
            });
            posicao++;
        }

        return itens;
    }

    private async Task<JsonDocument> ObterJsonAsync(string url, CancellationToken cancellationToken)
    {
        using var resposta = await _httpClient.GetAsync(url, cancellationToken);
        if (!resposta.IsSuccessStatusCode)
        {
            throw new HttpRequestException(
                $"O IBGE retornou {(int)resposta.StatusCode} ({resposta.ReasonPhrase}).");
        }

        await using var stream = await resposta.Content.ReadAsStreamAsync(cancellationToken);
        return await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);
    }

    private static JsonElement EncontrarArrayDeItens(JsonElement elemento)
    {
        if (elemento.ValueKind == JsonValueKind.Array)
            return elemento;

        if (elemento.ValueKind == JsonValueKind.Object)
        {
            foreach (var chave in new[] { "items", "data", "resultados", "results" })
            {
                if (elemento.TryGetProperty(chave, out var valor))
                {
                    if (valor.ValueKind == JsonValueKind.Array)
                        return valor;

                    if (valor.ValueKind == JsonValueKind.Object)
                    {
                        var interno = EncontrarArrayDeItens(valor);
                        if (interno.ValueKind == JsonValueKind.Array)
                            return interno;
                    }
                }
            }
        }

        return default;
    }

    private static string LerString(JsonElement item, string propriedade)
    {
        return item.ValueKind == JsonValueKind.Object &&
               item.TryGetProperty(propriedade, out var valor)
            ? valor.ToString()
            : string.Empty;
    }

    private static int LerInt(JsonElement item, string propriedade)
    {
        return int.TryParse(LerString(item, propriedade), out var valor) ? valor : 0;
    }

    private static long LerLong(JsonElement item, string propriedade)
    {
        return long.TryParse(LerString(item, propriedade), out var valor) ? valor : 0;
    }
}
