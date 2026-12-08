using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ShopList.Maui.Data;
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
            //Items = new ObservableCollection<ShopListItem>();
            LoadItems();
        }

        private async Task LoadItems()
        {
            //Items.Add(new ShopListItem { Nombre = "Leche", Cantidad = 2, Comprado = false });
            //Items.Add(new ShopListItem { Nombre = "Pan", Cantidad = 1, Comprado = true });
            //Items.Add(new ShopListItem { Nombre = "harina", Cantidad = 2, Comprado = false });

            var allItems = await AppSQLiteDataBase.GetAllAsync();
            Items = new ObservableCollection<ShopListItem>(allItems);

        }
        [RelayCommand]
        private async Task ShowItemDetailFormAsync(ShopListItem item)
        {
            await Shell.Current.GoToAsync(nameof(ItemDatailPage), new Dictionary<string, object>
            {
                {"Item" , item }
            });
        }

        [RelayCommand]
        private async Task ShopNewItemFormAsync()
        {
            await Shell.Current.GoToAsync(nameof(EditShopListItemPage), new Dictionary<string, object>
            {
                {"Item" , new ShopListItem() } ,
                {"ParentRefreshAction",RefeshAddedAsync }
            });
        }
        public async Task RefeshAddedAsync(ShopListItem addedItem)
        {
            if(addedItem is not  null)
            {
                Items.Add(addedItem);
            }
        }
    }
}
