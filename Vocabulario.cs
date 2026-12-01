using System;
using System.Collections.Generic;
using System.Text;
namespace RaicesJnatjo;
public static class Vocabulario
{
    //ajusta los caracteres especiales para comparar las palabas
    public static string Normalizar(string s)
    {
        return s.Normalize(NormalizationForm.FormC).Replace('’', '\'').Replace('ʼ', '\'');
    }

    //creacion del diccionario
    public static readonly Dictionary<string,string> Entradas = new(StringComparer.OrdinalIgnoreCase)
    {
        ["ndeje"]="Agua", ["nrreje"]="Agua", ["tjöö"]="Maíz", ["trjöö"]="Maíz", ["chjöö"]="Maíz",
        ["ndechjö"]="Maíz", ["nrrechjö"]="Maíz", ["lenge"]="Planta o flor", ["lulu"]="Fruta", ["luxi"]="Fruta silvestre",
        ["lota"]="Ruda", ["lele"]="Bebé", ["lala"]="Pato", ["tizi"]="Pato", ["ajense"]="Cielo; arriba",
        ["ájná"]="Guajolote", ["alo"]="Sábana", ["anilio"]="Anillo", ["anzo"]="Garrocha", ["ansa"]="Cepillar",
        ["angeze"]="Él", ["angezebi"]="Ellos dos", ["angezeji"]="Todos ellos", ["amboo"]="Adentro", ["alili"]="Expresión de dolor",
        ["ale"]="Expresión de admiración", ["ndemii"]="Semilla", ["ndemoxú"]="Jitomate", ["ndedye"]="Comal", ["ndechjú"]="Borrego",
        ["muxa"]="Elote", ["muza"]="Zapote", ["muu"]="Chilacayote", ["muru"]="Huevo (entre otros sentidos)", ["nidye"]="Dedo",
        ["nitsjmi"]="Templo", ["nonixi"]="Lunes", ["nixi"]="Ni", ["nojo"]="Canción; grande", ["tsike"]="Pequeño; poquito",
        ["tsikjua"]="Conejito", ["tsita"]="Abuelito", ["tsitizi"]="Patito", ["tsirixu"]="Mujercita", ["xiskuama"]="Hoja de papel; libreta",
        ["xixkala"]="Cascabel", ["xizho"]="Pestaña", ["xiza"]="Encino; hoja de árbol", ["xiyi"]="Todavía", ["tjomechi"]="Pan",
        ["tjenzhe"]="Tamal", ["tizhi"]="Ocote", ["tjïi"]="Patio; fuera", ["tjeñe"]="Ríe", ["ndojo"]="Piedra",
        ["ndajma"]="Aire", ["ndixu"]="Mujer; esposa", ["ngoxti"]="Puerta", ["ngosibi"]="Cocina", ["múbú"]="Corazón",
        ["sii"]="Beber (en expresión registrada)", ["ra"]="Partícula de futuro (en expresiones)", ["nu"]="Artículo (en expresiones)", 
        ["t'eje"]="Bosque (en expresión registrada)"
    };

    //palabras reservadas
    public static readonly Dictionary<string, (string Tipo, string Significado, string Explicacion)> Lenguaje = new(StringComparer.OrdinalIgnoreCase)
    {
        ["sjaka"] = ("PALABRA RESERVADA", "Mostrar información en pantalla (print).", "Adaptación de sjaka: muestra. Jiménez Berriozábal (2018), p. 67."),
        ["onu"] = ("PALABRA RESERVADA", "Solicitar datos al usuario (input).", "Adaptación de onu: pregunta. Jiménez Berriozábal (2018), p. 56."),
        ["pezhe"] = ("PALABRA RESERVADA", "Declarar una variable de tipo entero (int).", "Adaptación de pezhe: cifra, cuenta. Jiménez Berriozábal (2018), p. 15."),
        ["pezhe_rre"] = ("PALABRA RESERVADA", "Declarar una variable de tipo flotante (float).", "Término propuesto para el proyecto: pezhe (cifra, p. 15) y rre (mitad, p. 13). No es una traducción técnica literal."),
        ["sjoru"] = ("PALABRA RESERVADA", "Declarar una cadena de caracteres (string).", "Adaptación de sjoru: lección, lectura, texto. Jiménez Berriozábal (2018), p. 67."),

        ["+"] = ("OPERADOR ARITMÉTICO", "Suma", "Sirve para sumar valores."),
        ["-"] = ("OPERADOR ARITMÉTICO", "Resta", "Sirve para restar valores."),
        ["*"] = ("OPERADOR ARITMÉTICO", "Multiplicación", "Sirve para multiplicar valores."),
        ["/"] = ("OPERADOR ARITMÉTICO", "División", "Sirve para dividir valores."),
        ["="] = ("OPERADOR", "Asignación", "Sirve para asignar un valor a una variable."),

        ["\""] = ("SÍMBOLO ESPECIAL", "Comillas dobles", "Delimitan cadenas de caracteres o mensajes."),
        ["("] = ("SÍMBOLO ESPECIAL", "Paréntesis de apertura", "Marca el inicio de una expresión, agrupación o llamada."),
        [")"] = ("SÍMBOLO ESPECIAL", "Paréntesis de cierre", "Marca el final de una expresión, agrupación o llamada."),
        [";"] = ("SÍMBOLO ESPECIAL", "Fin de instrucción", "Indica que una instrucción ha terminado."),
        [","] = ("SÍMBOLO ESPECIAL", "Separador", "Se usa para separar elementos o argumentos."),
    };

    //busca el significado de una palabra o simbolo
    public static bool EsEntradaLenguaje(string lexema, out string tipo, out string significado, out string explicacion)
    {
        var clave = Normalizar(lexema);
        if (Lenguaje.TryGetValue(clave, out var dato))
        {
            tipo = dato.Tipo;
            significado = dato.Significado;
            explicacion = dato.Explicacion;
            return true;
        }

        if (clave.Length >= 2 && clave.StartsWith('"') && clave.EndsWith('"'))
        {
            tipo = "CADENA";
            significado = "Cadena de caracteres (mensaje).";
            explicacion = "Texto delimitado por comillas dobles; puede usarse para mostrar mensajes o almacenar texto.";
            return true;
        }

        tipo = significado = explicacion = string.Empty;
        return false;
    }

    //comprueba si una palabra sirve para declarar una variablw
    public static bool EsTipo(string s)
    {
        s = Normalizar(s).ToLowerInvariant();
        return s == "pezhe" || s == "pezhe_rre" || s == "sjoru";
    }

    //devuelve la equivalencia de una instrucion en ingles o español
    public static string EquivalenciaAnterior(string s)
    {
        s = Normalizar(s).ToLowerInvariant();
        if (s == "print" || s == "imprimir") return "sjaka";
        if (s == "input" || s == "entrada") return "onu";
        if (s == "int" || s == "entero") return "pezhe";
        if (s == "float" || s == "flotante" || s == "decimal") return "pezhe_rre";
        if (s == "string" || s == "cadena" || s == "texto") return "sjoru";
        return "";
    }

    //busca la palabra más parecida
    public static string Sugerir(string s)
    {
        s = Normalizar(s).ToLowerInvariant();
        string anterior = EquivalenciaAnterior(s);
        if (anterior != "") return anterior;

        string mejor = "";
        int menorDistancia = 3;
        foreach (string palabra in Entradas.Keys)
            CompararSugerencia(s, palabra, ref mejor, ref menorDistancia);
        foreach (string palabra in Lenguaje.Keys)
        {
            if (char.IsLetter(palabra[0]))
                CompararSugerencia(s, palabra, ref mejor, ref menorDistancia);
        }
        return mejor;
    }

    //guarda la mejor coincidencia 
    private static void CompararSugerencia(string texto, string palabra, ref string mejor, ref int menorDistancia)
    {
        int distancia = Distancia(texto, palabra.ToLowerInvariant());
        if (distancia <= 2 && (distancia < menorDistancia ||
            (distancia == menorDistancia && string.Compare(palabra, mejor) < 0)))
        {
            mejor = palabra;
            menorDistancia = distancia;
        }
    }

    //calcula cuantas letras hay que agregar o cambiar para q las palabras se parezcan 
    private static int Distancia(string a, string b)
    {
        int[,] d = new int[a.Length + 1, b.Length + 1];
        for (int i = 0; i <= a.Length; i++) d[i, 0] = i;
        for (int j = 0; j <= b.Length; j++) d[0, j] = j;
        for (int i = 1; i <= a.Length; i++)
        {
            for (int j = 1; j <= b.Length; j++)
            {
                int cambio = a[i - 1] == b[j - 1] ? 0 : 1;
                int borrar = d[i - 1, j] + 1;
                int agregar = d[i, j - 1] + 1;
                int sustituir = d[i - 1, j - 1] + cambio;
                d[i, j] = Math.Min(Math.Min(borrar, agregar), sustituir);
            }
        }
        return d[a.Length, b.Length];
    }
}
