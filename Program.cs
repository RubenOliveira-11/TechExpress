using System;
using System.Windows.Forms;
using TechExpress.Formularios;

namespace TechExpress
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new FormPrincipal());
        }
    }
}