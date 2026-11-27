namespace IBGEDataInsights.Models;

public class Localidade
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty;
    public string Sigla { get; set; } = string.Empty;

    public string NomeExibicao =>
        Tipo == "Estado" && !string.IsNullOrWhiteSpace(Sigla)
            ? $"{Nome} ({Sigla})"
            : Nome;

    public override string ToString() => NomeExibicao;
}
