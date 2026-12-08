# Nomes IBGE — Nomes mais comuns por Estado e Município

Aplicativo **.NET MAUI (Android)** desenvolvido para o case *IBGE Data Insights*: o usuário escolhe um **estado** (e, opcionalmente, um **município**) e o app mostra, em tempo real, os **nomes femininos, masculinos e sobrenomes mais comuns** daquela localidade segundo o **Censo 2022**.

O app consome **duas APIs públicas do IBGE em cadeia**:

1. **API de Localidades** → preenche os seletores (Picker) de estado e município.
2. **API de Nomes (Censo 2022)** → recebe o `id` da localidade escolhida e devolve os rankings.

## 👥 Integrantes

| Nome completo | RA / Matrícula |
|---|---|
| _Nome Completo do Integrante 1_ | _000000_ |
| _Nome Completo do Integrante 2_ | _000000_ |
| _Nome Completo do Integrante 3_ | _000000_ |

## 🎬 Vídeo de demonstração

_Cole aqui o link do YouTube / Google Drive._

---

## ✨ Funcionalidades

- **Seleção de localidade:** ao abrir, o app busca os 27 estados e popula o Picker (ordem alfabética).
- **Município opcional:** ao escolher um estado, os municípios daquele estado são carregados num segundo Picker. A opção “— Todo o estado —” volta para o resultado estadual.
- **Consulta encadeada automática:** qualquer troca de seleção dispara a requisição à API de Nomes com o `id` correspondente (estado = 2 dígitos, município = 7 dígitos).
- **Listagem organizada:** três abas — **Mulheres**, **Homens** e **Sobrenomes** — com posição no ranking, nome formatado (“maria” → “Maria”) e frequência (“2.121.623 pessoas”).
- **Tratamento de erros:** falta de internet, timeout e respostas inválidas geram mensagens amigáveis; requisições antigas são canceladas se o usuário trocar a seleção rapidamente.

## 🏗️ Arquitetura em camadas

```
NomesIBGE/
├── Models/                      ← Camada de Modelos (mapeiam o JSON)
│   ├── Estado.cs                  {id, sigla, nome, regiao}
│   ├── Municipio.cs               {id, nome}
│   ├── NomeFrequencia.cs          {nome, frequencia} + posição/formatadores
│   └── NomesLocalidade.cs         {localidade, mulheres[], homens[], sobrenomes[]}
│
├── Services/                    ← Camada de Serviços / Integração
│   ├── IbgeHttpClient.cs          base: GET + System.Text.Json + tratamento de erros
│   ├── IbgeApiException.cs        erro com mensagem amigável
│   ├── ILocalidadesService.cs     contrato
│   ├── LocalidadesService.cs      /v1/localidades/estados e /municipios
│   ├── INomesService.cs           contrato
│   └── NomesService.cs            /v3/nomes/2022/localidade/{id}
│
├── Views/                       ← Camada de Apresentação (UI)
│   ├── MainPage.xaml              Pickers, abas (Buttons) e CollectionView
│   └── MainPage.xaml.cs           eventos da tela; chama apenas os serviços
│
└── MauiProgram.cs               ← Injeção de dependência (liga as camadas)
```

**Fluxo de dependência:** `Views` → (interfaces) `Services` → `Models`. A tela nunca faz HTTP diretamente; ela recebe `ILocalidadesService` e `INomesService` por injeção de dependência no construtor. Um único `HttpClient` (singleton, timeout de 20 s) é compartilhado pelos serviços.

### Fluxo das requisições

```
Abrir app ──► GET /v1/localidades/estados?orderBy=nome ──► Picker de Estados
                                                               │ (id = 35)
              ┌────────────────────────────────────────────────┤
              ▼                                                ▼
GET /v1/localidades/estados/35/municipios       GET /v3/nomes/2022/localidade/35
              │                                                │
              ▼                                                ▼
     Picker de Municípios ──(id = 3550308)──► GET /v3/nomes/2022/localidade/3550308
                                                               │
                                                               ▼
                                      Abas Mulheres / Homens / Sobrenomes (CollectionView)
```

## 🔗 APIs utilizadas

| Finalidade | Endpoint |
|---|---|
| Estados | `https://servicodados.ibge.gov.br/api/v1/localidades/estados` |
| Municípios de um estado | `https://servicodados.ibge.gov.br/api/v1/localidades/estados/{UF}/municipios` |
| Nomes por localidade | `https://servicodados.ibge.gov.br/api/v3/nomes/2022/localidade/{id_localidade}` |

> Usamos `/estados/{UF}/municipios` em vez de `/municipios` para não baixar os 5.570 municípios do país de uma vez — só os do estado escolhido.

Exemplo de resposta da API de Nomes (`/localidade/35`, resumida):

```json
{
  "localidade": 35,
  "mulheres":   [{ "nome": "maria", "frequencia": 2121623 }, ...],
  "homens":     [{ "nome": "jose",  "frequencia": 927507 }, ...],
  "sobrenomes": [{ "nome": "silva", "frequencia": 5928587 }, ...]
}
```

Documentação oficial: <https://servicodados.ibge.gov.br/api/docs>

---

## ▶️ Como executar

### Pré-requisitos

- [.NET SDK 10](https://dotnet.microsoft.com/download)
- Workload MAUI Android:
  ```bash
  dotnet workload install maui-android
  ```
- **Android SDK** (vem com o Android Studio) e um **emulador** criado no *Device Manager* — ou um celular com depuração USB ativada.
- **JDK 21** (ex.: [Microsoft Build of OpenJDK 21](https://learn.microsoft.com/java/openjdk/download#openjdk-21)). ⚠️ O JDK embutido nas versões recentes do Android Studio é o 25, que o .NET Android **não aceita** (erro `XA0030`).

> Alternativa: o próprio .NET pode baixar o JDK e o Android SDK:
> ```bash
> dotnet build -t:InstallAndroidDependencies -f net10.0-android -p:AcceptAndroidSDKLicenses=True
> ```

### Opção 1 — Visual Studio 2022/2026

1. Abra `NomesIBGE.csproj`.
2. Selecione o emulador Android na barra de execução.
3. Pressione **F5**.

### Opção 2 — Linha de comando

Com o emulador já aberto:

```bash
cd NomesIBGE
dotnet build -t:Run -f net10.0-android
```

Se o build não encontrar o SDK ou o JDK automaticamente, informe os caminhos:

```bash
dotnet build -t:Run -f net10.0-android \
  -p:AndroidSdkDirectory="C:\Users\<voce>\AppData\Local\Android\Sdk" \
  -p:JavaSdkDirectory="C:\Program Files\Microsoft\jdk-21.0.x-hotspot"
```

### Uso

1. Aguarde os estados carregarem e escolha um no Picker **Estado**.
2. Veja imediatamente o ranking do estado na aba **Mulheres**; toque em **Homens** ou **Sobrenomes** para alternar.
3. (Opcional) Escolha um **Município** para ver o ranking daquela cidade.

## 🛠️ Tecnologias

- .NET 10 · .NET MAUI · C#
- `HttpClient` + `System.Text.Json` (`ReadFromJsonAsync`)
- `Picker`, `CollectionView`, `Border`, `ActivityIndicator`
- Injeção de dependência nativa do MAUI (`MauiProgram.cs`)
