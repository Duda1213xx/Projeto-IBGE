namespace IBGEDataInsights.Models;

public class ItemRanking
{
    public string Nome { get; set; } = string.Empty;
    public long Frequencia { get; set; }
    public int Posicao { get; set; }

    public string FrequenciaFormatada => Frequencia.ToString("N0");
    public string Linha => $"{Posicao}º  {Nome}  •  {FrequenciaFormatada}";
}
