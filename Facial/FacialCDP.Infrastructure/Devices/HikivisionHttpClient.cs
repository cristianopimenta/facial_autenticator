using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http.Headers;
using System.Text;

namespace FacialCDP.Infrastructure.Devices
{
    public sealed class HikvisionHttpClient
    {
        public HttpClient Client { get; }

        public HikvisionHttpClient(string baseUrl, string user, string pass)
        {
            var handler = new HttpClientHandler
            {
                Credentials = new NetworkCredential(user, pass),
                PreAuthenticate = true
            };

            Client = new HttpClient(handler)
            {
                BaseAddress = new Uri(baseUrl),
                Timeout = TimeSpan.FromSeconds(10)
            };

            Client.DefaultRequestHeaders.Accept
                .Add(new MediaTypeWithQualityHeaderValue("application/xml"));
        }
    }
}
