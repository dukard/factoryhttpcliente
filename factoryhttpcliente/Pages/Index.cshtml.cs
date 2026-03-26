using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Net.Http;

namespace factoryhttpcliente.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ILogger<IndexModel> _logger;
        private readonly IHttpClientFactory _httpClientFactory;

        public IndexModel(ILogger<IndexModel> logger, IHttpClientFactory httpClientFactory)
        {
            _logger = logger;
            _httpClientFactory = httpClientFactory;
        }

        public async Task OnGet()
        {
            var httpcliente = _httpClientFactory.CreateClient();

            //string url1 = "http://localhost:3353/api/main/Sender?token=7679995258292b2ef385bd7538af39535257f67f92b1d3e11ad882e9ec461cc3";
            string url1 = "https://api.development.push.apple.com:443";

            using (var respuesta = await httpcliente.GetAsync(url1, HttpCompletionOption.ResponseHeadersRead))
            {
                respuesta.EnsureSuccessStatusCode();
                var stream = await respuesta.Content.ReadAsStringAsync();
                int i=2;
            }

        }
    }
}
