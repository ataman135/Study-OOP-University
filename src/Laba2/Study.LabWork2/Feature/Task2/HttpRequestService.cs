using System;
using System.Collections.Generic;
using System.Text;
using Study.LabWork2.Abstractions.Feature.Task2;

namespace Study.LabWork2.Feature.Task2
{
    public sealed class HttpRequestService : IRequestService
    {
        private readonly HttpClient _httpClient;

        public HttpRequestService()
        {
            _httpClient = new HttpClient();
        }

        public string FetchData(string url)
        {
            try
            {
                var response = _httpClient.GetAsync(url).GetAwaiter().GetResult();

                if (!response.IsSuccessStatusCode)
                {
                    throw new HttpRequestException($"HTTP Error: {response.StatusCode} for url {url}");
                }

                var content = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();
                return content;
            }
            catch (Exception ex)
            {
                throw new Exception($"Unable to get a response from {url}: {ex.Message}", ex);
            }
        }

        public async Task<string> FetchDataAsync(string url, CancellationToken cancellationToken = default)
        {
            try
            {
                var response = await _httpClient.GetAsync(url, cancellationToken);

                if (!response.IsSuccessStatusCode)
                {
                    throw new HttpRequestException($"HTTP Error: {response.StatusCode} for url {url}");
                }

                var content = await response.Content.ReadAsStringAsync(cancellationToken);
                return content;
            }
            catch (Exception ex)
            {
                throw new Exception($"Unable to get a response from {url}: {ex.Message}", ex);
            }
        }
    }
}
