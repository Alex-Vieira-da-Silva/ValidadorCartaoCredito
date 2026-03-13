using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace ValidadorCartaoCredito.src.model
{
    public class ValidarCartao
    {
        // Estrutura para armazenar os padrões das bandeiras dos cartões
        private static readonly List<(string Brand, Regex Pattern)> CardBrands = new()
        {
            ("Visa", new Regex("^4")),
            ("MasterCard", new Regex("^5[1-5]|^(222[1-9]|22[3-9][0-9]|2[3-6][0-9]{2}|27[01][0-9]|2720)")),
            ("American Express", new Regex("^3[47]")),
            ("Diners Club", new Regex("^3(?:0[0-5]|[68])")),
            ("Discover", new Regex("^(6011|65|64[4-9])")),
            ("JCB", new Regex("^(?:2131|1800|35\\d{3})")),
            ("EnRoute", new Regex("^(2014|2149)")),
            ("Voyager", new Regex("^8699")),
            ("Hipercard", new Regex("^606282|^3841(?:[0|4|6]{1})0")),
            ("Aura", new Regex("^50[0-9]{14,17}"))
        };

        // Função principal para validar o número do cartão e determinar sua bandeira
        public static string ValidateCreditCard(string cardNumber)
        {
            string cardNumberStr = cardNumber.Trim();

            // Validar estrutura básica
            if (!IsValidCardNumber(cardNumberStr))
            {
                return "Erro: O número do cartão deve ter entre 13 e 19 dígitos e conter apenas números.";
            }

            // Validar usando o algoritmo de Luhn
            if (!IsValidLuhn(cardNumberStr))
            {
                return "Erro: O número do cartão falhou na verificação de Luhn.";
            }

            // Determinar a bandeira do cartão
            string brand = GetCardBrand(cardNumberStr);
            return brand != null ? $"Bandeira do cartão: {brand}" : "Erro: Bandeira do cartão não reconhecida.";
        }

        // Função para verificar a validade básica do número do cartão
        private static bool IsValidCardNumber(string cardNumber)
        {
            return Regex.IsMatch(cardNumber, "^[0-9]{13,19}$");
        }

        // Função para determinar a bandeira do cartão com base nos padrões
        private static string GetCardBrand(string cardNumber)
        {
            foreach (var (brand, pattern) in CardBrands)
            {
                if (pattern.IsMatch(cardNumber))
                {
                    return brand;
                }
            }
            return null;
        }

        // Função para validar um número de cartão usando o algoritmo de Luhn
        private static bool IsValidLuhn(string cardNumber)
        {
            int sum = 0;
            bool shouldDouble = false;

            for (int i = cardNumber.Length - 1; i >= 0; i--)
            {
                int digit = int.Parse(cardNumber[i].ToString());

                if (shouldDouble)
                {
                    digit *= 2;
                    if (digit > 9)
                    {
                        digit -= 9;
                    }
                }

                sum += digit;
                shouldDouble = !shouldDouble;
            }

            return sum % 10 == 0;
        }
    }
}