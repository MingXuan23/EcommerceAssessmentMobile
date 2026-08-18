using EcommerceAssessment.Dto;
using EcommerceAssessment.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;


namespace EcommerceAssessment.Services
{
    public class ApiService : IApiService
    {
        private readonly HttpClient _httpClient;

        private int _totalPages = 0;
        private int _totalProducts = 0;

        public ApiService(HttpClient httpClient)
        {
            this._httpClient = httpClient;
            this._httpClient.BaseAddress = new Uri(ENV.ENDPOINT);

            string username = ENV.USERNAME;
            string password = ENV.PASSWORD;
            string base64Credentials = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{username}:{password}"));

            this._httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", base64Credentials);
        }

        private async Task<ProductListDto> GetProductPage(int page = 1)
        {
            try
            {
                var productUrl = $"bo/products?page={page}";

                var response = await _httpClient.GetAsync(productUrl);

                if (response.Headers.TryGetValues("X-WC-Total", out var totalValues))
                {
                    int.TryParse(totalValues.FirstOrDefault(), out _totalProducts);
                }

                if (response.Headers.TryGetValues("X-WC-TotalPages", out var totalPagesValues))
                {
                    int.TryParse(totalPagesValues.FirstOrDefault(), out _totalPages);
                }

                var payload = await response.Content.ReadAsStringAsync();
                var result = JsonSerializer.Deserialize<ProductListDto>(payload);

                return result;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public async Task<ProductListDto> GetProducts()
        {
            try
            {
                var result = await GetProductPage();
                if (_totalPages > 1)
                {
                    var tasks = Enumerable.Range(2, _totalPages - 1).Select(GetProductPage);
                    var remainingPages = await Task.WhenAll(tasks);

                    foreach (var page in remainingPages)
                    {
                        if (page.products != null)
                            result.products.AddRange(page.products);
                    }
                }

                result.products = result.products.Where(x => x.Type == "variable").ToList();
                OfflineHelper.SaveProducts(result);
                return result;
            }
            catch (Exception ex)
            {

                return OfflineHelper.GetProducts(); //get from the local 
            }

        }
    }
}
