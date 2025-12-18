using karina_serbanicaLab7.Models;

namespace karina_serbanicaLab7.Data
{
    public interface IRestService
    {
        Task<List<ShopList>> RefreshDataAsync();
        Task SaveShopListAsync(ShopList item, bool isNewItem);
        Task DeleteShopListAsync(int id);

        
        Task<List<Shop>> GetShopsAsync();
        Task SaveShopAsync(Shop item, bool isNewItem);
        Task DeleteShopAsync(Shop item);
    }
}