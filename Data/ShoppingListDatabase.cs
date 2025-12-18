using karina_serbanicaLab7.Models;

namespace karina_serbanicaLab7.Data
{
    public class ShoppingListDatabase
    {
        IRestService restService;

        public ShoppingListDatabase(IRestService service)
        {
            restService = service;
        }
        
        
        public Task<List<ShopList>> GetShopListsAsync()
        {
            return restService.RefreshDataAsync();
        }

        public Task SaveShopListAsync(ShopList item, bool isNewItem = true)
        {
            return restService.SaveShopListAsync(item, isNewItem);
        }

        public Task DeleteShopListAsync(ShopList item)
        {
            return restService.DeleteShopListAsync(item.ID);
        }

       
        
        
        public Task<List<Shop>> GetShopsAsync()
        {
            return restService.GetShopsAsync();
        }

        
        public Task SaveShopAsync(Shop item, bool isNewItem = false)
        {
            return restService.SaveShopAsync(item, isNewItem);
        }

        
        public Task DeleteShopAsync(Shop item)
        {
            return restService.DeleteShopAsync(item);
        }
    }
}