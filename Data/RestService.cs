using System.Text;
using Newtonsoft.Json;
using karina_serbanicaLab7.Models;

namespace karina_serbanicaLab7.Data
{
    public class RestService : IRestService
    {
        HttpClient client;
        
        // Modificam URL-ul de baza sa fie generic (fara "shoplists" in el)
        // ATENTIE: Verifica daca portul tau este 7054 sau 5xxx in launchSettings.json din WebAPI
        string BaseUrl = "https://10.0.2.2:7054/api/";

        public List<ShopList> Items { get; private set; }

        public RestService()
        {
            var httpClientHandler = new HttpClientHandler();
            httpClientHandler.ServerCertificateCustomValidationCallback =
                (message, cert, chain, errors) => { return true; };
            
            client = new HttpClient(httpClientHandler);
        }

        // ------------------ METODE PENTRU SHOP LISTS (LISTE) ------------------

        public async Task<List<ShopList>> RefreshDataAsync()
        {
            Items = new List<ShopList>();
            // Construim URL-ul specific pentru shoplists
            Uri uri = new Uri(BaseUrl + "shoplists");
            try
            {
                HttpResponseMessage response = await client.GetAsync(uri);
                if (response.IsSuccessStatusCode)
                {
                    string content = await response.Content.ReadAsStringAsync();
                    Items = JsonConvert.DeserializeObject<List<ShopList>>(content);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(@"\tERROR {0}", ex.Message);
            }
            return Items;
        }

        public async Task SaveShopListAsync(ShopList item, bool isNewItem = true)
        {
            Uri uri = new Uri(BaseUrl + "shoplists");
            try
            {
                string json = JsonConvert.SerializeObject(item);
                StringContent content = new StringContent(json, Encoding.UTF8, "application/json");

                HttpResponseMessage response = null;
                if (isNewItem)
                {
                    response = await client.PostAsync(uri, content);
                }
                else
                {
                    response = await client.PutAsync(uri, content);
                }

                if (response.IsSuccessStatusCode)
                {
                    Console.WriteLine(@"\tShopList successfully saved.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(@"\tERROR {0}", ex.Message);
            }
        }

        public async Task DeleteShopListAsync(int id)
        {
            // Adaugam ID-ul la final
            Uri uri = new Uri(BaseUrl + $"shoplists/{id}");
            try
            {
                HttpResponseMessage response = await client.DeleteAsync(uri);
                if (response.IsSuccessStatusCode)
                {
                    Console.WriteLine(@"\tShopList successfully deleted.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(@"\tERROR {0}", ex.Message);
            }
        }

        // ------------------ METODE PENTRU SHOP (MAGAZINE) ------------------

        public async Task<List<Shop>> GetShopsAsync()
        {
            List<Shop> shops = new List<Shop>();
            // Construim URL-ul specific pentru shops
            Uri uri = new Uri(BaseUrl + "shops");

            try
            {
                // Am corectat _client in client
                HttpResponseMessage response = await client.GetAsync(uri);
                if (response.IsSuccessStatusCode)
                {
                    string content = await response.Content.ReadAsStringAsync();
                    shops = JsonConvert.DeserializeObject<List<Shop>>(content);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(@"\tERROR {0}", ex.Message);
            }
            return shops;
        }

        public async Task SaveShopAsync(Shop item, bool isNewItem = false)
        {
            Uri uri = new Uri(BaseUrl + "shops");

            try
            {
                string json = JsonConvert.SerializeObject(item);
                StringContent content = new StringContent(json, Encoding.UTF8, "application/json");

                HttpResponseMessage response = null;
                if (isNewItem)
                {
                    response = await client.PostAsync(uri, content);
                }
                else
                {
                    // Pentru PUT adesea trebuie si ID-ul in URL, dar depinde de Controller. 
                    // Deocamdata lasam asa, daca nu merge, adaugam ID-ul.
                    response = await client.PutAsync(uri, content);
                }

                if (response.IsSuccessStatusCode)
                {
                    Console.WriteLine(@"\tShop successfully saved.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(@"\tERROR {0}", ex.Message);
            }
        }

        public async Task DeleteShopAsync(Shop item)
        {
            // Adaugam ID-ul pentru stergere
            Uri uri = new Uri(BaseUrl + $"shops/{item.ID}");

            try
            {
                HttpResponseMessage response = await client.DeleteAsync(uri);
                if (response.IsSuccessStatusCode)
                {
                    Console.WriteLine(@"\tShop successfully deleted.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(@"\tERROR {0}", ex.Message);
            }
        }
    }
}