using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ShopList.Maui.Models;
using ShopList.Maui.Views;
using System.Collections.ObjectModel;
namespace ShopList.Maui.ViewsModels
{
    public partial class MainViewModel : ObservableObject
    {
        [ObservableProperty]
        private ObservableCollection<ShopListItem> _items; 
        public MainViewModel()
        {
            Items = new ObservableCollection<ShopListItem>();
            LoadItems();
        }

        private void LoadItems()
        {
            Items.Add(new ShopListItem { Nombre = "Leche", Cantidad = 2, Comprado = false });
            Items.Add(new ShopListItem { Nombre = "Pan", Cantidad = 1, Comprado = true });
            Items.Add(new ShopListItem { Nombre = "harina", Cantidad = 2, Comprado = false });

        }

        [RelayCommand]
        private async Task ShopNewItemFormAsync()
        {
            await Shell.Current.GoToAsync(nameof(EditShopListItemPage));
        }
    }
}
