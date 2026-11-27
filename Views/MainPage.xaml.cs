using IBGEDataInsights.Models;
using IBGEDataInsights.Services;

namespace IBGEDataInsights.Views;

public partial class MainPage : ContentPage
{
    private readonly IbgeService _ibgeService;
    private List<Localidade> _estados = [];
    private bool _alterandoSelecao;

    public MainPage(IbgeService ibgeService)
    {
        InitializeComponent();
        _ibgeService = ibgeService;
        TipoPicker.SelectedIndex = 0;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (_estados.Count > 0)
            return;

        await CarregarEstadosAsync();
    }

    private async Task CarregarEstadosAsync()
    {
        try
        {
            LoadingPanel.IsVisible = true;
            _estados = await _ibgeService.ObterEstadosAsync();
            EstadoPicker.ItemsSource = _estados;
            EstadoPicker.Title = "Selecione um estado";
            StatusLabel.Text = $"{_estados.Count} estados carregados pela API do IBGE.";
        }
        catch (Exception ex)
        {
            await DisplayAlert("Erro ao carregar estados",
                $"Não foi possível consultar a API de localidades.\n\n{ex.Message}", "OK");
            StatusLabel.Text = "Não foi possível carregar os estados. Verifique sua conexão.";
        }
        finally
        {
            LoadingPanel.IsVisible = false;
        }
    }

    private void OnTipoChanged(object? sender, EventArgs e)
    {
        if (TipoPicker.SelectedIndex < 0)
            return;

        bool municipio = TipoPicker.SelectedIndex == 1;
        MunicipioLabel.IsVisible = municipio;
        MunicipioPicker.IsVisible = municipio;
        EstadoPicker.Title = municipio ? "Primeiro, selecione um estado" : "Selecione um estado";
        ResultadosPanel.IsVisible = false;
        StatusLabel.Text = municipio
            ? "Escolha um estado para carregar seus municípios."
            : "Selecione um estado para consultar os nomes.";

        if (!municipio && EstadoPicker.SelectedItem is Localidade estado)
            _ = ConsultarLocalidadeAsync(estado);
    }

    private async void OnEstadoChanged(object? sender, EventArgs e)
    {
        if (_alterandoSelecao || EstadoPicker.SelectedItem is not Localidade estado)
            return;

        ResultadosPanel.IsVisible = false;

        if (TipoPicker.SelectedIndex == 1)
        {
            try
            {
                LoadingPanel.IsVisible = true;
                StatusLabel.Text = "Carregando municípios...";
                var municipios = await _ibgeService.ObterMunicipiosAsync(estado.Id);
                MunicipioPicker.ItemsSource = municipios;
                MunicipioPicker.SelectedItem = null;
                StatusLabel.Text = $"{municipios.Count} municípios encontrados em {estado.Nome}.";
            }
            catch (Exception ex)
            {
                await DisplayAlert("Erro", $"Não foi possível carregar os municípios.\n{ex.Message}", "OK");
            }
            finally
            {
                LoadingPanel.IsVisible = false;
            }
        }
        else
        {
            await ConsultarLocalidadeAsync(estado);
        }
    }

    private async void OnMunicipioChanged(object? sender, EventArgs e)
    {
        if (MunicipioPicker.SelectedItem is Localidade municipio)
            await ConsultarLocalidadeAsync(municipio);
    }

    private async Task ConsultarLocalidadeAsync(Localidade localidade)
    {
        try
        {
            LoadingPanel.IsVisible = true;
            ResultadosPanel.IsVisible = false;
            StatusLabel.Text = "Buscando nomes e sobrenomes no Censo 2022...";

            var resultado = await _ibgeService.ObterNomesAsync(localidade.Id);

            MasculinosList.ItemsSource = resultado.Masculinos;
            FemininosList.ItemsSource = resultado.Femininos;
            SobrenomesList.ItemsSource = resultado.Sobrenomes;
            LocalidadeTitulo.Text = localidade.NomeExibicao;
            ResultadosPanel.IsVisible = true;

            var total = resultado.Masculinos.Count + resultado.Femininos.Count + resultado.Sobrenomes.Count;
            StatusLabel.Text = total > 0
                ? "Resultados carregados. A frequência é apresentada ao lado de cada item."
                : "A API respondeu, mas não retornou itens para esta localidade.";
        }
        catch (Exception ex)
        {
            ResultadosPanel.IsVisible = false;
            StatusLabel.Text = "Não foi possível concluir a consulta.";
            await DisplayAlert("Erro na consulta",
                $"Ocorreu um problema ao consultar os dados do IBGE.\n\n{ex.Message}", "OK");
        }
        finally
        {
            LoadingPanel.IsVisible = false;
        }
    }
}
