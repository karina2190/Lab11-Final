using SQLite;
using System.Collections.Generic;
using System.Threading.Tasks;
using karina_serbanicaLab7.Models;

namespace karina_serbanicaLab7.Data
{
    public class ShoppingListDatabase
    {
        readonly SQLiteAsyncConnection _database;

        public ShoppingListDatabase(string dbPath)
        {
            _database = new SQLiteAsyncConnection(dbPath);
            _database.CreateTableAsync<ShopList>().Wait();
            _database.CreateTableAsync<Product>().Wait();
            _database.CreateTableAsync<ListProduct>().Wait();
            _database.CreateTableAsync<Shop>().Wait(); // Tabel nou
        }

        // --- ShopList Operations ---
        public Task<List<ShopList>> GetShopListsAsync() => _database.Table<ShopList>().ToListAsync();
        public Task<ShopList> GetShopListAsync(int id) => _database.Table<ShopList>().Where(i => i.ID == id).FirstOrDefaultAsync();
        public Task<int> SaveShopListAsync(ShopList slist) => slist.ID != 0 ? _database.UpdateAsync(slist) : _database.InsertAsync(slist);
        public Task<int> DeleteShopListAsync(ShopList slist) => _database.DeleteAsync(slist);

        // --- Product Operations ---
        public Task<int> SaveProductAsync(Product product) => product.ID != 0 ? _database.UpdateAsync(product) : _database.InsertAsync(product);
        public Task<int> DeleteProductAsync(Product product) => _database.DeleteAsync(product);
        public Task<List<Product>> GetProductsAsync() => _database.Table<Product>().ToListAsync();

        // --- ListProduct Operations ---
        public Task<int> SaveListProductAsync(ListProduct listp) => listp.ID != 0 ? _database.UpdateAsync(listp) : _database.InsertAsync(listp);
        public Task<List<Product>> GetListProductsAsync(int shoplistid)
        {
            return _database.QueryAsync<Product>(
                "select P.ID, P.Description from Product P inner join ListProduct LP on P.ID = LP.ProductID where LP.ShopListID = ?", shoplistid);
        }
        public Task<ListProduct> GetListProductAsync(int shopListId, int productId)
        {
            return _database.Table<ListProduct>().Where(lp => lp.ShopListID == shopListId && lp.ProductID == productId).FirstOrDefaultAsync();
        }
        public Task<int> DeleteListProductAsync(ListProduct listp) => _database.DeleteAsync(listp);

        // --- SHOP Operations (NOU) ---
        public Task<List<Shop>> GetShopsAsync()
        {
            return _database.Table<Shop>().ToListAsync();
        }

        public Task<int> SaveShopAsync(Shop shop)
        {
            if (shop.ID != 0)
                return _database.UpdateAsync(shop);
            else
                return _database.InsertAsync(shop);
        }
        
        public Task<int> DeleteShopAsync(Shop shop)
        {
            return _database.DeleteAsync(shop);
        }
    }
}