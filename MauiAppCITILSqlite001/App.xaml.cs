using Microsoft.Extensions.DependencyInjection;

namespace MauiAppCITILSqlite001
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            // iniciar la app con la pagina de categorias
            // usando pila de navegacion
            return new Window(new NavigationPage(new CategoriasPage()));
        }
    }
}