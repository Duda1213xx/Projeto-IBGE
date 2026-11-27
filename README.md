# IBGE Data Insights

Aplicativo Android desenvolvido em C# com .NET MAUI para consultar localidades brasileiras e exibir rankings de nomes e sobrenomes do Censo Demográfico 2022 do IBGE.

## Autores

- Maria Eduarda Teixeira
- Paulo Gabriel Xavier

> Observação: os commits iniciais foram enviados pela conta `janio901`, criada para contornar um problema de configuração do Git em um dos computadores da dupla.

## Funcionalidades

- Carrega estados pela API de Localidades do IBGE.
- Permite consultar um estado ou selecionar um município dentro dele.
- Usa o identificador da localidade selecionada para consultar a API de Nomes.
- Exibe listas separadas de nomes masculinos, femininos e sobrenomes.
- Apresenta a frequência informada pela API.
- Exibe estados de carregamento e mensagens de erro.

## Arquitetura em camadas

```text
IBGEDataInsights/
├── Models/
│   ├── Localidade.cs
│   ├── ItemRanking.cs
│   └── ResultadoNomes.cs
├── Services/
│   └── IbgeService.cs
├── Views/
│   └── MainPage.xaml
├── Platforms/Android/
├── MainPage.xaml
├── MainPage.xaml.cs
├── MauiProgram.cs
└── App.xaml
```

- **Models:** classes que representam os dados recebidos.
- **Services:** comunicação HTTP, leitura do JSON e integração com as APIs.
- **Views/UI:** seletores e listas apresentados ao usuário.

## APIs utilizadas

### Localidades

- Estados: `https://servicodados.ibge.gov.br/api/v1/localidades/estados`
- Municípios por estado: `https://servicodados.ibge.gov.br/api/v1/localidades/estados/{id}/municipios`

### Nomes — Censo 2022

- Nomes masculinos: `https://servicodados.ibge.gov.br/api/v3/nomes/2022/localidade/{id}/ranking/nome?sexo=M`
- Nomes femininos: `https://servicodados.ibge.gov.br/api/v3/nomes/2022/localidade/{id}/ranking/nome?sexo=F`
- Sobrenomes: `https://servicodados.ibge.gov.br/api/v3/nomes/2022/localidade/{id}/ranking/sobrenome`

A API v3 separa os rankings por tipo (`nome` e `sobrenome`). A aplicação consulta os três rankings usando o ID obtido na API de Localidades.

## Requisitos

- Visual Studio 2022 17.12 ou superior, com a carga de trabalho **Desenvolvimento da interface do usuário de aplicativos multiplataforma .NET ( .NET MAUI )**.
- .NET 10 SDK e workload MAUI.
- Android SDK e um emulador Android configurado.

## Como executar

1. Extraia o ZIP.
2. Abra `IBGEDataInsights.csproj` no Visual Studio.
3. Aguarde a restauração dos componentes.
4. Selecione um emulador Android.
5. Pressione `F5`.

Pelo terminal, com o workload MAUI instalado:

```bash
dotnet workload install maui
dotnet restore
dotnet build -f net10.0-android
```

## Observações importantes

- O aplicativo depende de conexão com a internet para consultar o IBGE.
- A API é externa e pode ficar indisponível ou alterar seu formato de resposta.
- A aplicação foi preparada para interpretar respostas JSON com listas em `items`, `data`, `resultados` ou `results`. Antes da entrega, execute no emulador e confirme se os três rankings estão sendo retornados corretamente pela API.
- Não há banco de dados local: as informações são consultadas dinamicamente nas APIs públicas, conforme a proposta da atividade.

## Fonte

IBGE — Instituto Brasileiro de Geografia e Estatística. Dados públicos do Censo Demográfico 2022 e API de Localidades.
