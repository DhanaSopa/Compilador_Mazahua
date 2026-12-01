using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Drawing;
namespace RaicesJnatjo;

public sealed class VentanaPrincipal : Form
{
    static Color C(int rgb)
    {
        return Color.FromArgb(255, (rgb / 65536) % 256, (rgb / 256) % 256, rgb % 256);
    }
    static readonly Color Texto = C(0xE2E8F0), PanelLateral = C(0x171D30), Acento = C(0x8278D9), Fondo = C(0x111827), Papel = C(0x242B42), Linea = C(0x343D56), Suave = C(0xABB7CB), Borde = C(0x414B65);
    static readonly Color Encabezado = C(0x171D30), SeleccionAzul = C(0x39466B), BotonNormal = C(0x242B42), FondoEditor = C(0x1E1E35);
    static readonly Color Reservada = C(0xC792EA), Variable = C(0x82AAFF), Cadena = C(0xECC48D), Numero = C(0xF78C6C), Operador = C(0x89DDFF), Error = C(0xF28B8B), Correcto = C(0x86EFAC), Aviso = C(0xF5CF82);
    static readonly string FuenteUI = ElegirFuente();
    readonly RichTextBox editor = new(), resultados = new();
    readonly System.Windows.Forms.Timer resaltado = new() { Interval = 180 };
    bool coloreando;
    string? textoCompilado;
    readonly DataGridView tabla = new();
    readonly Label estado = new();
    readonly ContextMenuStrip listaCaracteres = new();
    readonly Button botonCaracteres;
    List<TokenLexico> tokens = new();
    bool consulta;
    const string Ejemplo = "pezhe tjöö = 10;\npezhe_rre muxa = 2.5;\nsjoru ndeje = onu(\"ndeje\");\nsjaka(ndeje);\nsjaka(tjöö + 2);";

    static string ElegirFuente()
    {
        foreach (FontFamily fuente in FontFamily.Families)
            if (fuente.Name.Equals("Montserrat", StringComparison.OrdinalIgnoreCase)) return "Montserrat";
        return "Segoe UI";
    }
    public VentanaPrincipal()
    {
        Text = "Raíces Jñatjo";
        Size = new Size(1280, 900); MinimumSize = new Size(1020, 760);
        WindowState = FormWindowState.Maximized;
        StartPosition = FormStartPosition.CenterScreen; BackColor = Fondo;
        Font = new Font(FuenteUI, 10); ForeColor = Texto;
        AutoScaleMode = AutoScaleMode.Dpi;

        var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 2, BackColor = Fondo, Margin = Padding.Empty, Padding = Padding.Empty };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 306));
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        Controls.Add(root);

        var cabecera = new TableLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, BackColor = Encabezado, Margin = Padding.Empty, Padding = new Padding(24, 12, 24, 0), ColumnCount = 1, RowCount = 2 };
        cabecera.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        cabecera.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        cabecera.RowStyles.Add(new RowStyle(SizeType.Absolute, 4));
        cabecera.Controls.Add(new Label { Text = "Raíces Jñatjo", AutoSize = true, Dock = DockStyle.Fill, Margin = new Padding(0, 0, 0, 4), ForeColor = Texto, Font = new Font(FuenteUI, 23, FontStyle.Bold), MinimumSize = new Size(0, 50), Padding = new Padding(0, 3, 0, 5), TextAlign = ContentAlignment.MiddleLeft }, 0, 0);
        cabecera.Controls.Add(new Panel { Dock = DockStyle.Fill, BackColor = Acento, Margin = Padding.Empty }, 0, 1);
        root.Controls.Add(cabecera, 0, 0); root.SetColumnSpan(cabecera, 2);

        var lateral = new TableLayoutPanel { Dock = DockStyle.Fill, BackColor = PanelLateral, Margin = Padding.Empty, Padding = new Padding(16, 16, 16, 16), ColumnCount = 1, RowCount = 1 };
        lateral.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        lateral.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.Controls.Add(lateral, 0, 1);

        var menu = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoScroll = true, BackColor = PanelLateral, Margin = Padding.Empty };
        lateral.Controls.Add(menu, 0, 0);
        menu.Controls.Add(new Label { Text = "Herramientas", ForeColor = Texto, AutoSize = true, Margin = new Padding(0, 2, 0, 12), Font = new Font(FuenteUI, 15, FontStyle.Bold), TextAlign = ContentAlignment.MiddleLeft });
        Agregar(menu, "Compilar", Analizar, true);
        Agregar(menu, "Consultar diccionario", Consultar);
        botonCaracteres = Agregar(menu, "Caracteres especiales", MostrarCaracteres);
        PrepararCaracteres();
        Agregar(menu, "Cargar ejemplo", CargarEjemplo);
        Agregar(menu, "Aplicar sugerencia", Aplicar);
        Agregar(menu, "Limpiar texto", LimpiarTexto);

        var contenido = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4, Padding = new Padding(18, 16, 18, 12), Margin = Padding.Empty, BackColor = Fondo };
        contenido.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        contenido.RowStyles.Add(new RowStyle(SizeType.Percent, 40));
        contenido.RowStyles.Add(new RowStyle(SizeType.Percent, 32));
        contenido.RowStyles.Add(new RowStyle(SizeType.Percent, 28));
        contenido.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
        root.Controls.Add(contenido, 1, 1);

        Estilo(editor); editor.BackColor = FondoEditor; editor.Font = new Font("Consolas", 12); editor.WordWrap = false; editor.ScrollBars = RichTextBoxScrollBars.Both; editor.AcceptsTab = true; editor.AccessibleName = "Espacio de escritura";
        contenido.Controls.Add(Tarjeta("Espacio de escritura", "Introduce palabras en mazahua o tokens del mini lenguaje.", editor), 0, 0);

        //hace q la tabla permita copiar las celdas
        tabla.Dock = DockStyle.Fill; tabla.BackgroundColor = Papel; tabla.BorderStyle = BorderStyle.None;
        tabla.ReadOnly = true; tabla.EditMode = DataGridViewEditMode.EditProgrammatically;
        tabla.AllowUserToAddRows = false; tabla.AllowUserToDeleteRows = false;
        tabla.AllowUserToResizeColumns = false; tabla.AllowUserToResizeRows = false; tabla.AllowUserToOrderColumns = false;
        tabla.RowHeadersVisible = false; tabla.SelectionMode = DataGridViewSelectionMode.CellSelect; tabla.MultiSelect = false;
        tabla.ClipboardCopyMode = DataGridViewClipboardCopyMode.EnableWithoutHeaderText;
        tabla.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; tabla.EnableHeadersVisualStyles = false;
        tabla.ColumnHeadersHeight = 37; tabla.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        tabla.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle { BackColor = Encabezado, ForeColor = Texto, SelectionBackColor = Encabezado, SelectionForeColor = Texto, Font = new Font(FuenteUI, 9.5f, FontStyle.Bold), Padding = new Padding(4, 0, 4, 0) };
        tabla.DefaultCellStyle = new DataGridViewCellStyle { BackColor = Papel, ForeColor = Texto, SelectionBackColor = SeleccionAzul, SelectionForeColor = Texto, Font = new Font(FuenteUI, 9.5f), Padding = new Padding(4, 0, 4, 0) };
        tabla.AlternatingRowsDefaultCellStyle.BackColor = C(0x20263B);
        tabla.GridColor = Linea; tabla.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal; tabla.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None; tabla.RowTemplate.Height = 30;
        string[] columnas = { "Token", "Categoría", "Significado", "Estado" };
        float[] pesos = { 105, 125, 190, 105 };
        for (int i = 0; i < columnas.Length; i++)
        {
            tabla.Columns.Add(new DataGridViewTextBoxColumn { Name = columnas[i], HeaderText = columnas[i], ReadOnly = true, SortMode = DataGridViewColumnSortMode.NotSortable, Resizable = DataGridViewTriState.False, FillWeight = pesos[i], MinimumWidth = 90 });
        }
        tabla.AccessibleName = "Registro de tokens";
        
        tabla.CellFormatting += ColorearEstado;
        contenido.Controls.Add(Tarjeta("Registro de tokens", "Resultados del análisis · Solo lectura", tabla), 0, 1);

        Estilo(resultados); resultados.BackColor = FondoEditor; resultados.ReadOnly = true;
        resultados.ScrollBars = RichTextBoxScrollBars.Vertical; resultados.WordWrap = true;
        resultados.Font = new Font("Consolas", 11); resultados.AccessibleName = "Resultados de compilación";
        contenido.Controls.Add(Tarjeta("Resultados de compilación", "Diagnóstico automático del análisis léxico.", resultados), 0, 2);

        estado.Dock = DockStyle.Fill; estado.TextAlign = ContentAlignment.MiddleLeft; estado.ForeColor = Texto; estado.BackColor = Encabezado; estado.Padding = new Padding(10, 0, 0, 0); estado.Margin = Padding.Empty; estado.Font = new Font(FuenteUI, 9);
        contenido.Controls.Add(estado, 0, 3);
        estado.Text = $"Vocabulario disponible: {Vocabulario.Entradas.Count} entradas mazahuas y {Vocabulario.Lenguaje.Count} tokens del mini lenguaje.";
        resultados.Text = "Escribe código y pulsa Compilar para revisar los tokens.";
        editor.TextChanged += TextoModificado;
        resaltado.Tick += ActualizarResaltado;
        FormClosed += CerrarVentana;
    }

    //coloca el ejemplo de codigo y lo analiza
    void CargarEjemplo()
    {
        editor.Text = Ejemplo;
        Analizar();
    }

    //actualiza resultados
    void LimpiarTexto()
    {
        editor.Clear();
        Analizar();
    }

    //colorea las palabritas de acuerdo al resultado del analisis
    void ColorearEstado(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.ColumnIndex != 3 || e.Value is not string s) return;
        e.CellStyle.ForeColor = Texto;
        if (s == "Error léxico") e.CellStyle.ForeColor = Error;
        else if (s == "No registrado") e.CellStyle.ForeColor = Aviso;
        else if (s == "Registrado") e.CellStyle.ForeColor = Correcto;
        else if (s == "Reconocido") e.CellStyle.ForeColor = Variable;
    }

    //avisa que el texto cambio y programa el resaltado de colores
    void TextoModificado(object? sender, EventArgs e)
    {
        if (coloreando) return;
        textoCompilado = null;
        estado.Text = "Texto modificado. Pulsa Compilar para actualizar el resultado.";
        resultados.Clear();
        EscribirResultado("Hay cambios pendientes de compilar.", Suave);
        resaltado.Stop();
        resaltado.Start();
    }

    //actualiza los colores 
    void ActualizarResaltado(object? sender, EventArgs e)
    {
        resaltado.Stop();
        ResaltarCodigo();
    }
    void CerrarVentana(object? sender, FormClosedEventArgs e)
    {
        resaltado.Dispose();
        listaCaracteres.Dispose();
    }

    //crea un panel con el titulo, descripcion y contenido
    static TableLayoutPanel Tarjeta(string titulo, string subtitulo, Control cuerpo)
    {
        var tarjeta = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4, BackColor = Papel, Padding = new Padding(14, 0, 14, 10), Margin = new Padding(0, 0, 0, 10) };
        tarjeta.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        tarjeta.RowStyles.Add(new RowStyle(SizeType.Absolute, 4));
        tarjeta.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tarjeta.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tarjeta.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        tarjeta.Controls.Add(new Panel { Dock = DockStyle.Fill, BackColor = Acento, Margin = Padding.Empty }, 0, 0);
        tarjeta.Controls.Add(new Label { Text = titulo, AutoSize = true, Dock = DockStyle.Fill, Font = new Font(FuenteUI, 14, FontStyle.Bold), MinimumSize = new Size(0, 32), Padding = new Padding(0, 2, 0, 2), TextAlign = ContentAlignment.MiddleLeft, ForeColor = Texto, Margin = new Padding(0, 5, 0, 3) }, 0, 1);
        tarjeta.Controls.Add(new Label { Text = subtitulo, AutoSize = true, Dock = DockStyle.Fill, Font = new Font(FuenteUI, 9), ForeColor = Suave, TextAlign = ContentAlignment.MiddleLeft, Margin = new Padding(0, 0, 0, 3) }, 0, 2);
        cuerpo.Margin = new Padding(0, 6, 0, 0);
        tarjeta.Controls.Add(cuerpo, 0, 3);
        return tarjeta;
    }

    static void Estilo(RichTextBox r)
    {
        r.Dock = DockStyle.Fill; r.BackColor = Papel; r.ForeColor = Texto; r.Font = new Font(FuenteUI, 12); r.BorderStyle = BorderStyle.FixedSingle; r.DetectUrls = false;
    }

    //crea un botón y le asigna su accion
    static Button Agregar(FlowLayoutPanel p, string t, Action a, bool principal = false)
    {
        var b = new Button
        {
            Text = t,
            Width = 264,
            Height = 48,
            FlatStyle = FlatStyle.Flat,
            BackColor = principal ? Acento : BotonNormal,
            ForeColor = principal ? Color.White : Texto,
            Font = new Font(FuenteUI, 10.5f, principal ? FontStyle.Bold : FontStyle.Regular),
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(14, 0, 0, 0),
            Margin = new Padding(0, 0, 0, 10),
            Cursor = Cursors.Hand,
            UseVisualStyleBackColor = false
        };
        b.FlatAppearance.BorderSize = 1;
        b.FlatAppearance.BorderColor = principal ? C(0x998FEB) : Borde;
        b.FlatAppearance.MouseOverBackColor = principal ? C(0x756AC5) : SeleccionAzul;
        b.FlatAppearance.MouseDownBackColor = principal ? C(0x6259AC) : C(0x303A55);
        //al pulsar el botón se ejecuta la accion recibida
        b.Click += (sender, e) => a();
        p.Controls.Add(b);
        return b;
    }

    //añade la opcion de las vocales especiales al menu
    void PrepararCaracteres()
    {
        listaCaracteres.BackColor = Papel;
        listaCaracteres.ForeColor = Texto;
        listaCaracteres.Font = new Font(FuenteUI, 12);
        listaCaracteres.ShowImageMargin = false;

        string[] minusculas = { "á", "é", "í", "ó", "ú", "ä", "ë", "ï", "ö", "ü", "ã", "ẽ", "ĩ", "õ", "ũ" };
        foreach (string caracter in minusculas)
            listaCaracteres.Items.Add(CrearOpcionCaracter(caracter));

        listaCaracteres.Items.Add(new ToolStripSeparator());
        var mayusculas = new ToolStripMenuItem("Mayúsculas");
        mayusculas.ForeColor = Texto;
        mayusculas.BackColor = Papel;
        mayusculas.DropDown.BackColor = Papel;
        mayusculas.DropDown.ForeColor = Texto;
        foreach (string caracter in minusculas)
            mayusculas.DropDownItems.Add(CrearOpcionCaracter(caracter.ToUpperInvariant()));
        listaCaracteres.Items.Add(mayusculas);
        listaCaracteres.Items.Add(CrearOpcionCaracter("’"));
    }
    ToolStripMenuItem CrearOpcionCaracter(string caracter)
    {
        var opcion = new ToolStripMenuItem(caracter);
        opcion.Tag = caracter;
        opcion.ForeColor = Texto;
        opcion.BackColor = Papel;
        opcion.Click += InsertarCaracter;
        return opcion;
    }
    void MostrarCaracteres()
    {
        listaCaracteres.Show(botonCaracteres, new Point(botonCaracteres.Width, 0));
    }
    void InsertarCaracter(object? sender, EventArgs e)
    {
        if (sender is ToolStripMenuItem opcion && opcion.Tag is string caracter)
        {
            editor.SelectedText = caracter;
            editor.Focus();
            editor.ScrollToCaret();
        }
    }

    //analiza el texto, llena la tabla y muestra el diagnostico
    void Analizar()
    {
        consulta = false;
        tokens = ObtenerTokens();
        textoCompilado = editor.Text;
        ResaltarCodigo();
        Llenar();
        MostrarResultados();
        int registrados = 0, noRegistrados = 0, reconocidos = 0, errores = 0;
        foreach (TokenLexico t in tokens)
        {
            if (t.Estado == "Registrado") registrados++;
            else if (t.Estado == "No registrado") noRegistrados++;
            else if (t.Estado == "Reconocido") reconocidos++;
            else if (t.Estado == "Error léxico") errores++;
        }
        estado.Text = $"Tokens: {tokens.Count}   |   Registrados: {registrados}   |   No registrados: {noRegistrados}  " +
            $" |   Reconocidos: {reconocidos}   |   Errores léxicos: {errores}";
    }

    //separa los tokens y detecta los nombres de variables
    List<TokenLexico> ObtenerTokens()
    {
        var originales = AnalizadorLexico.Tokenizar(editor.Text);
        var variables = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        for (int i = 0; i + 1 < originales.Count; i++)
        {
            var siguiente = originales[i + 1];
            if (Vocabulario.EsTipo(originales[i].Lexema) && siguiente.Tipo == "PALABRA" &&
                !Vocabulario.EsEntradaLenguaje(siguiente.Lexema, out _, out _, out _))
                variables.Add(Vocabulario.Normalizar(siguiente.Lexema));
        }
        List<TokenLexico> clasificados = new List<TokenLexico>();
        foreach (TokenLexico t in originales)
            clasificados.Add(ClasificarToken(t, variables));
        return clasificados;
    }
    void ResaltarCodigo()
    {
        if (coloreando) return;
        coloreando = true;
        int inicio = editor.SelectionStart;
        int longitud = editor.SelectionLength;
        try
        {
            editor.SelectAll();
            editor.SelectionColor = Texto;
            foreach (TokenLexico t in ObtenerTokens())
            {
                Color color = Texto;
                if (t.Estado == "Error léxico") color = Error;
                else if (t.Estado == "No registrado") color = Aviso;
                else if (t.Tipo == "PALABRA RESERVADA") color = Reservada;
                else if (t.Tipo == "IDENTIFICADOR") color = Variable;
                else if (t.Tipo == "CADENA") color = Cadena;
                else if (t.Tipo == "NÚMERO") color = Numero;
                else if (t.Tipo == "OPERADOR" || t.Tipo == "OPERADOR ARITMÉTICO") color = Operador;
                editor.Select(t.Posicion, t.Longitud);
                editor.SelectionColor = color;
            }
        }
        finally
        {
            editor.Select(inicio, longitud);
            if (longitud == 0) editor.SelectionColor = Texto;
            if (editor.Focused) editor.ScrollToCaret();
            coloreando = false;
        }
    }

    //identifica el tipo y significado de cada token 
    TokenLexico ClasificarToken(TokenLexico t, HashSet<string> variables)
    {
        if (t.Estado == "Error léxico") return t;
        if (t.Lexema == "\"") return t with { Estado = "Error léxico", Explicacion = 
            "Comilla doble sin una cadena completa; revisa que el texto esté delimitado por dos comillas." };

        if (Vocabulario.EsEntradaLenguaje(t.Lexema, out var tipoEspecial, out var significadoEspecial, out var explicacionEspecial))
        {
            return t with
            {
                Tipo = tipoEspecial,
                Estado = "Registrado",
                Significado = significadoEspecial,
                Explicacion = explicacionEspecial,
                Sugerencia = ""
            };
        }

        if (t.Tipo == "NÚMERO")
        {
            return t with { Estado = "Registrado", Significado = "Número literal.", Explicacion = "Valor numérico reconocido por el analizador." };
        }

        if (t.Tipo == "PALABRA")
        {
            var k = Vocabulario.Normalizar(t.Lexema);
            if (variables.Contains(k))
                return t with { Tipo = "IDENTIFICADOR", Estado = "Reconocido", Significado = "Nombre de variable.", 
                    Explicacion = "Identificador declarado en el texto analizado." };
            if (Vocabulario.Entradas.TryGetValue(k, out var significado))
            {
                return t with { Estado = "Registrado", Significado = significado, Explicacion = "Coincide con el vocabulario local mazahua." };
            }
            return t with { Estado = "No registrado", Sugerencia = Vocabulario.Sugerir(k), 
                Explicacion = "No aparece en el vocabulario local ni entre las palabras reservadas disponibles." };
        }

        if (t.Tipo == "SIGNO" || t.Tipo == "OPERADOR")
        {
            return t with { Estado = "Reconocido", Explicacion = string.IsNullOrWhiteSpace(t.Explicacion) ? 
                "Símbolo reconocido por el analizador." : t.Explicacion };
        }

        return t with { Estado = "Reconocido", Explicacion = string.IsNullOrWhiteSpace(t.Explicacion) ? 
            "Token reconocido por el analizador." : t.Explicacion };
    }

    //muestra el vocabulario y las palabras reservadas ordenadas alfabeticamente
    void Consultar()
    {
        consulta = true;
        tokens = new List<TokenLexico>();
        List<string> palabras = new List<string>(Vocabulario.Entradas.Keys);
        palabras.Sort();
        foreach (string palabra in palabras)
            tokens.Add(new TokenLexico(palabra, "PALABRA", -1, palabra.Length,
                "Registrado", "", "Entrada del vocabulario local mazahua.", Vocabulario.Entradas[palabra]));
        palabras = new List<string>(Vocabulario.Lenguaje.Keys);
        palabras.Sort();
        foreach (string palabra in palabras)
        {
            var dato = Vocabulario.Lenguaje[palabra];
            tokens.Add(new TokenLexico(palabra, dato.Tipo, -1, palabra.Length,
                "Registrado", "", dato.Explicacion, dato.Significado));
        }
        Llenar();
        resultados.Clear();
        EscribirResultado("Modo diccionario. Pulsa Compilar para revisar el código.", Suave);
        estado.Text = $"Catálogo: {tokens.Count} entradas. Selecciona una para consultar su significado.";
    }
    void Llenar()
    {
        tabla.Rows.Clear();
        foreach (var t in tokens)
            tabla.Rows.Add(t.Lexema, t.Tipo, t.Significado, t.Estado);

    }

    //devuelve el token correspondiente a la celda seleccionada
    TokenLexico? Seleccion()
    {
        if (tabla.CurrentRow == null) return null;
        int i = tabla.CurrentRow.Index;
        if (i >= 0 && i < tokens.Count) return tokens[i];
        return null;
    }

    //agrega un mensaje de color al panel de resultados
    void EscribirResultado(string texto, Color color)
    {
        resultados.SelectionStart = resultados.TextLength;
        resultados.SelectionLength = 0; resultados.SelectionColor = color;
        resultados.AppendText(texto + "\n");
    }

    static string SinDiacriticos(string s)
    {
        string resultado = "";
        foreach (char c in s.Normalize(System.Text.NormalizationForm.FormD))
        {
            if (char.GetUnicodeCategory(c) != System.Globalization.UnicodeCategory.NonSpacingMark)
                resultado += c;
        }
        return resultado;
    }

    static bool TieneLetraExtra(string larga, string corta)
    {
        if (larga.Length != corta.Length + 1) return false;
        for (int i = 0; i < larga.Length; i++)
            if (larga.Remove(i, 1).Equals(corta, StringComparison.OrdinalIgnoreCase)) return true;
        return false;
    }

    //comprueba si las palabras esten igual de largas y q tengan solo 1 letra diferente
    static bool UnaLetraDistinta(string a, string b)
    {
        if (a.Length != b.Length) return false;
        int diferencias = 0;
        for (int i = 0; i < a.Length; i++)
            if (char.ToLowerInvariant(a[i]) != char.ToLowerInvariant(b[i])) diferencias++;
        return diferencias == 1;
    }

    //se muestra la compilacion o explica los errores y sus soluciones
    void MostrarResultados()
    {
        resultados.Clear();
        List<TokenLexico> problemas = new List<TokenLexico>();
        foreach (TokenLexico t in tokens)
            if (t.Estado == "Error léxico" || t.Estado == "No registrado") problemas.Add(t);
        if (tokens.Count == 0)
            EscribirResultado("SIN CÓDIGO · Escribe texto para comenzar.", Suave);
        else if (problemas.Count == 0)
        {
            EscribirResultado("COMPILACIÓN LÉXICA CORRECTA", Correcto);
            EscribirResultado($"Todos los {tokens.Count} tokens fueron reconocidos. No se encontraron errores léxicos.", Texto);
        }
        else
        {
            EscribirResultado($"REVISIÓN LÉXICA · {problemas.Count} elemento(s) por revisar", Aviso);
            foreach (var t in problemas)
            {
                int linea = editor.GetLineFromCharIndex(t.Posicion) + 1;
                bool error = t.Estado == "Error léxico";
                EscribirResultado($"\n{(error ? "ERROR LÉXICO" : "PALABRA NO REGISTRADA")} · Línea {linea}: «{t.Lexema}»", error ? Error : Aviso);
                string motivo = t.Explicacion;
                if (!error && t.Sugerencia.Length > 0 &&
                    string.Equals(SinDiacriticos(t.Lexema), SinDiacriticos(t.Sugerencia), StringComparison.OrdinalIgnoreCase))
                    motivo = "La forma registrada difiere en sus diacríticos; revisa los acentos o signos de la palabra.";
                else if (!error && t.Sugerencia.Length > 0)
                {
                    var actual = Vocabulario.Normalizar(t.Lexema);
                    var sugerida = Vocabulario.Normalizar(t.Sugerencia);
                    if (TieneLetraExtra(actual, sugerida))
                        motivo = "Posible carácter adicional respecto a la forma registrada.";
                    else if (TieneLetraExtra(sugerida, actual))
                        motivo = "Posible carácter faltante respecto a la forma registrada.";
                    else if (UnaLetraDistinta(actual, sugerida))
                        motivo = "Posible letra distinta respecto a la forma registrada.";
                    else if (Vocabulario.EquivalenciaAnterior(actual) != "")
                        motivo = "La instrucción pertenece a la versión anterior; usa la palabra reservada en mazahua.";
                }
                EscribirResultado("Motivo: " + motivo, Texto);
                if (t.Sugerencia.Length > 0)
                {
                    string significado = Vocabulario.Lenguaje.TryGetValue(t.Sugerencia, out var dato) ? dato.Significado : Vocabulario.Entradas.GetValueOrDefault(t.Sugerencia, "");
                    EscribirResultado($"¿Quisiste decir «{t.Sugerencia}»? {significado}", Variable);
                }
                else if (!error) EscribirResultado("Sin coincidencia cercana. Puede tratarse de una variante o palabra ausente del diccionario.", Suave);
                else EscribirResultado("Revisa el símbolo o delimitador y vuelve a compilar.", Suave);
            }
        }
        resultados.Select(0, 0); resultados.ScrollToCaret();
    }

    //reemplaza el token por su sugerencia y vuelve a analizar el texto
    void Aplicar()
    {
        var t = Seleccion();
        if (consulta || textoCompilado != editor.Text || t == null || t.Sugerencia.Length == 0 || t.Posicion < 0 || t.Posicion + t.Longitud > editor.TextLength || editor.Text.Substring(t.Posicion, t.Longitud) != t.Lexema)
        {
            MessageBox.Show("Compila el texto y selecciona en el registro un token con una sugerencia disponible.", "Aplicar sugerencia", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        editor.Select(t.Posicion, t.Longitud);
        editor.SelectedText = t.Sugerencia;
        Analizar();
    }
}
