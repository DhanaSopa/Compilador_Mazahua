using System;
using System.Windows.Forms;

namespace RaicesJnatjo;

internal static class Program
{
    // Inicia la aplicación y abre la ventana principal.
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new VentanaPrincipal());
    }
}
