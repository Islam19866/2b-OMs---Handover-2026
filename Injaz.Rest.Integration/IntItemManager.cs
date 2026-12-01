using Injaz.Rest.Integration.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Injaz.Rest.Integration
{
    public class IntItemManager
    {
        static HttpClient client = new HttpClient();
        public static async Task<List<ProductERP>> GetProducts(string path)
        {
            try
            {
                HttpResponseMessage response = await client.GetAsync(path);
                if (response.IsSuccessStatusCode)
                {
                    List<ProductERP> productERPList = await response.Content.ReadAsAsync<List<ProductERP>>();
                    return productERPList;
                }
                return null;
            }
            catch (Exception ex)
            {

                throw;
            }
        }

    }
}
