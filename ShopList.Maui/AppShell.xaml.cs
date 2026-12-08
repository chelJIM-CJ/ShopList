using ShopList.Maui.Views;

namespace ShopList.Maui
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            // Agregar las rutas de navegacion las paginas de la aplicacion
            Routing.RegisterRoute(nameof(EditShopListItemPage), typeof(EditShopListItemPage));
            Routing.RegisterRoute(nameof(ItemDatailPage), typeof(ItemDatailPage));


        }
    }
}
