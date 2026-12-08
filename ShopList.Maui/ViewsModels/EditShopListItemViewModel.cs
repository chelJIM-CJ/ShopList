using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ShopList.Maui.Data;
using ShopList.Maui.Models;

namespace ShopList.Maui.ViewsModels
{
    public partial class EditShopListItemViewModel : ObservableObject, IQueryAttributable
    {
        [ObservableProperty]
        private ShopListItem _item;
        protected Func<ShopListItem, Task> ParentRefreshAction { get; set; }
        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if(query.TryGetValue("Item", out var item))
            {
                Item = (ShopListItem) item;
            }
            if(query.TryGetValue("ParentRefreshAction", out var refreshAction))
            {
                ParentRefreshAction = (Func<ShopListItem, Task>)refreshAction;
            }
        }
        [RelayCommand]
        public async Task SaveAsync()
        {
            //Aqui vamos a guardar el nuevo elemento en la base de datos
            await AppSQLiteDataBase.AddItemAsync(Item);

            //Actualizamos la lista de elementos en la pagina anterior,
            //para que se vea reflejado el nuevo elemento agregado
            await ParentRefreshAction(Item); 

            //Una vez guardado el elemento, vamos a regresar a la pagina anterior
            await Shell.Current.GoToAsync("..");
        }
    }
}
