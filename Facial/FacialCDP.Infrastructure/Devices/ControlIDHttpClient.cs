using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http.Headers;
using System.Text;

namespace FacialCDP.Infrastructure.Devices
{
    public sealed class ControlIdHttpClient
    {
        public HttpClient Client { get; }

        public ControlIdHttpClient(string baseUrl, string user, string pass, int timeout, ILogger<ControlIdHttpClient> logger)
        {
            var handler = new HttpClientHandler
            {
                Credentials = new NetworkCredential(user, pass),
                PreAuthenticate = true
            };

            Client = new HttpClient(handler)
            {
                BaseAddress = new Uri(baseUrl),
                Timeout = TimeSpan.FromSeconds(timeout)
            };

            Client.DefaultRequestHeaders.Accept
                .Add(new MediaTypeWithQualityHeaderValue("application/json"));
        }      
    }
}
