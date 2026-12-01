using System.Collections.Generic;
using System.Globalization;

namespace RaicesJnatjo;

//guarda los datos de cada elemento que se cuentra en el texto
public sealed record TokenLexico(
    string Lexema,
    string Tipo,
    int Posicion,
    int Longitud,
    string Estado = "Reconocido",
    string Sugerencia = "",
    string Explicacion = "",
    string Significado = ""
);

public static class AnalizadorLexico
{
    //indica si un caracter es una palabra o variable
    private static bool EsPartePalabra(char c)
    {
        UnicodeCategory categoria = char.GetUnicodeCategory(c);
        return char.IsLetter(c) || char.IsDigit(c) || c == '_' ||
            categoria == UnicodeCategory.NonSpacingMark ||
            categoria == UnicodeCategory.SpacingCombiningMark ||
            categoria == UnicodeCategory.EnclosingMark;
    }

    //busca la comilla de cierre y si no hay devuelve la posicion de inicio para reconocer el error despues
    private static int FinCadena(string texto, int inicio)
    {
        int i = inicio + 1;
        while (i < texto.Length)
        {
            if (texto[i] == '\\')
            {
                if (i + 1 >= texto.Length || texto[i + 1] == '\n') break;
                i += 2;
            }
            else if (texto[i] == '"') return i + 1;
            else i++;
        }
        return inicio;
    }

    //separa las palabras, numeros y simbolos
    public static List<TokenLexico> Tokenizar(string texto)
    {
        List<TokenLexico> resultado = new List<TokenLexico>();
        int i = 0;
        while (i < texto.Length)
        {
            char c = texto[i];
            if (char.IsWhiteSpace(c))
            {
                i++;
                continue;
            }

            int inicio = i;
            string tipo;
            //comprueba si hay una cadena completa entre comillas
            int fin = c == '"' ? FinCadena(texto, i) : i;
            if (fin > i)
            {
                tipo = "CADENA";
                i = fin;
            }
            else if (char.IsLetter(c) || c == '_')
            {
                tipo = "PALABRA";
                i++;
                while (i < texto.Length)
                {
                    if (EsPartePalabra(texto[i])) i++;
                    else if ((texto[i] == '\'' || texto[i] == '’' || texto[i] == 'ʼ') &&
                             i + 1 < texto.Length && char.IsLetter(texto[i + 1])) i += 2;
                    else break;
                }
            }
            else if (char.IsDigit(c))
            {
                tipo = "NÚMERO";
                while (i < texto.Length && char.IsDigit(texto[i])) i++;
                
                if (i + 1 < texto.Length && (texto[i] == '.' || texto[i] == ',') && char.IsDigit(texto[i + 1]))
                {
                    i++;
                    while (i < texto.Length && char.IsDigit(texto[i])) i++;
                }
            }
            else
            {
                if ("+-*/=".IndexOf(c) >= 0) tipo = "OPERADOR";
                else if (".,;:!?…«»()[]{}\"'".IndexOf(c) >= 0) tipo = "SIGNO";
                else tipo = "DESCONOCIDO";
                i++;
            }

            string lexema = texto.Substring(inicio, i - inicio);
            bool desconocido = tipo == "DESCONOCIDO";
            resultado.Add(new TokenLexico(lexema, tipo, inicio, i - inicio,
                desconocido ? "Error léxico" : "Reconocido", "",
                desconocido ? "Símbolo no contemplado en los patrones del analizador." : ""));
        }
        return resultado;
    }
}
