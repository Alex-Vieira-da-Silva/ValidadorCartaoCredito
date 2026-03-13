# Validador de Cartão de Crédito

Este é um projeto simples em C# que valida números de cartões de crédito utilizando o algoritmo de Luhn e identifica a bandeira do cartão com base em padrões predefinidos.

## Funcionalidades

- **Validação de Estrutura**: Verifica se o número do cartão contém apenas dígitos e possui entre 13 e 19 caracteres.
- **Algoritmo de Luhn**: Implementa o algoritmo de Luhn para validar o número do cartão.
- **Identificação de Bandeira**: Identifica a bandeira do cartão (Visa, MasterCard, American Express, etc.) com base em expressões regulares.

## Como Usar

1. Certifique-se de ter o .NET SDK instalado.
2. Clone este repositório ou copie os arquivos para o seu ambiente local.
3. Execute o projeto com o comando:
   ```bash
   dotnet run
   ```
4. Insira o número do cartão de crédito quando solicitado. O programa irá validar o número e exibir a bandeira do cartão ou uma mensagem de erro.

## Exemplo de Uso

```plaintext
Digite o número do cartão de crédito para validação:
5177429861754015
Bandeira do cartão: MasterCard
```

## Estrutura do Projeto

- **`Program.cs`**: Contém toda a lógica do programa, incluindo a validação e identificação de bandeiras.

## Requisitos

- .NET 6.0 ou superior

## Contribuição

Contribuições são bem-vindas! Sinta-se à vontade para abrir issues ou enviar pull requests.

## Licença

Este projeto está licenciado sob a [MIT License](LICENSE).