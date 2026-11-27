namespace IBGEDataInsights.Models;

public class ResultadoNomes
{
    public List<ItemRanking> Masculinos { get; set; } = [];
    public List<ItemRanking> Femininos { get; set; } = [];
    public List<ItemRanking> Sobrenomes { get; set; } = [];
}
