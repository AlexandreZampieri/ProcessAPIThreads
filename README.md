Clima com Threads em C#

Aplicação Console desenvolvida em C# para consumo de dados climáticos em tempo real utilizando a API do OpenWeather, com foco no uso de programação concorrente com threads.

** Objetivo **

Demonstrar na prática:

-Consumo de APIs REST

-Uso de HttpClient

-Execução paralela com Thread

-Sincronização de processos com Join()

** Funcionalidades **

-Consulta de clima em tempo real

-Execução simultânea de múltiplas requisições

Exibição de:

-ID da thread

-Cidade consultada

-Status da requisição

-Resposta completa em JSON

** Cidades consultadas **

-São Paulo

-Santos

-Cubatão

** Conceitos aplicados **

Programação concorrente com Thread

Requisições HTTP síncronas com .Result

Controle de execução com Join()

Integração com API externa

** Tecnologias utilizadas **

-C#

-.NET

-System.Net.Http

-Threads (System.Threading)

** Configuração **

-Crie uma conta no OpenWeather

-Gere sua API Key

No código, substitua:

static string apiKey = "SUA_API_KEY";

** Como executar? **

Abra o projeto no Visual Studio

Compile e execute

Observe a execução paralela das threads no console

** Observações! **

O uso de .Result foi adotado por limitações do uso direto de Thread com async/await

Em aplicações reais, o ideal é utilizar Task e programação assíncrona

Cada thread cria sua própria instância de HttpClient para evitar conflitos

** Finalidade **

Projeto desenvolvido para fins de estudo e prática de conceitos fundamentais de desenvolvimento backend com C#, podendo ser evoluído para aplicações mais robustas e utilizadas em ambiente profissional.
